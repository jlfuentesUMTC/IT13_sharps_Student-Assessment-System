using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Academic;

namespace App.DAL.Repositories
{
    // Read and save configuration data.
    public class ConfigurationRepository : IConfigurationRepository
    {
        // Get grade scale.
        public List<GradeScaleRecord> GetGradeScale()
        {
            DataTable table = Db.Query("SELECT ScaleId,Letter,MinPercent,MaxPercent FROM GradingScales ORDER BY MinPercent DESC");
            var result = new List<GradeScaleRecord>();
            // Process each row.
            foreach (DataRow row in table.Rows)
                result.Add(new GradeScaleRecord
                {
                    ScaleId = Convert.ToInt32(row["ScaleId"]),
                    Letter = Convert.ToString(row["Letter"]),
                    MinPercent = Convert.ToDouble(row["MinPercent"]),
                    MaxPercent = Convert.ToDouble(row["MaxPercent"])
                });
            return result;
        }

        // Get settings.
        public AssessmentRuleSettings GetSettings()
        {
            DataTable table = Db.Query("SELECT SettingKey,SettingValue FROM SystemSettings");
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            // Process each row.
            foreach (DataRow row in table.Rows)
                values[Convert.ToString(row["SettingKey"])] = Convert.ToString(row["SettingValue"]);
            return new AssessmentRuleSettings
            {
                PassingScore = ReadDouble(values, "PassingScore", 75),
                GroupFraction = ReadDouble(values, "UpperLowerFraction", 0.27),
                MinResponses = Convert.ToInt32(ReadDouble(values, "MinResponses", 30)),
                EasyAbove = ReadDouble(values, "EasyCutoff", 0.75),
                DifficultBelow = ReadDouble(values, "DifficultCutoff", 0.25),
                VeryGoodFrom = ReadDouble(values, "VeryGoodD", 0.40),
                GoodFrom = ReadDouble(values, "GoodD", 0.30),
                MarginalFrom = ReadDouble(values, "MarginalD", 0.20)
            };
        }

        // Save grade scale.
        public void SaveGradeScale(IList<GradeScaleRecord> ranges)
        {
            // Use a database connection.
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                // Use a database transaction.
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Run the operation and handle any error.
                    try
                    {
                        Execute(connection, transaction, "DELETE FROM GradingScales");
                        // Process each range.
                        foreach (GradeScaleRecord range in ranges)
                        {
                            // Prepare the database command.
                            using (SqlCommand command = new SqlCommand(
                                "INSERT INTO GradingScales (Letter,MinPercent,MaxPercent) VALUES (@letter,@min,@max)", connection, transaction))
                            {
                                command.Parameters.AddWithValue("@letter", range.Letter);
                                command.Parameters.AddWithValue("@min", range.MinPercent);
                                command.Parameters.AddWithValue("@max", range.MaxPercent);
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                    // Handle the error.
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Save settings.
        public void SaveSettings(AssessmentRuleSettings settings)
        {
            var values = new Dictionary<string, string>
            {
            { "PassingScore", Format(settings.PassingScore) },
            { "UpperLowerFraction", Format(settings.GroupFraction) },
            { "MinResponses", settings.MinResponses.ToString(CultureInfo.InvariantCulture) },
            { "EasyCutoff", Format(settings.EasyAbove) },
            { "DifficultCutoff", Format(settings.DifficultBelow) },
            { "VeryGoodD", Format(settings.VeryGoodFrom) },
            { "GoodD", Format(settings.GoodFrom) },
            { "MarginalD", Format(settings.MarginalFrom) }
            };
            // Use a database connection.
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                // Use a database transaction.
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    // Run the operation and handle any error.
                    try
                    {
                        // Process each value.
                        foreach (KeyValuePair<string, string> value in values)
                        {
                            // Prepare the database command.
                            using (SqlCommand command = new SqlCommand(
                                "MERGE SystemSettings AS target USING (SELECT @key AS SettingKey,@value AS SettingValue) AS source " +
                                "ON target.SettingKey=source.SettingKey WHEN MATCHED THEN UPDATE SET SettingValue=source.SettingValue " +
                                "WHEN NOT MATCHED THEN INSERT (SettingKey,SettingValue) VALUES (source.SettingKey,source.SettingValue);",
                                connection, transaction))
                            {
                                command.Parameters.AddWithValue("@key", value.Key);
                                command.Parameters.AddWithValue("@value", value.Value);
                                command.ExecuteNonQuery();
                            }
                        }
                        transaction.Commit();
                    }
                    // Handle the error.
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        // Run the database command.
        private static void Execute(SqlConnection connection, SqlTransaction transaction, string sql)
        {
            // Prepare the database command.
            using (SqlCommand command = new SqlCommand(sql, connection, transaction))
                command.ExecuteNonQuery();
        }

        // Read double.
        private static double ReadDouble(IDictionary<string, string> values, string key, double fallback)
        {
            string text;
            double parsed;
            return values.TryGetValue(key, out text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed)
                ? parsed : fallback;
        }

        // Build the formatted value.
        private static string Format(double value)
        {
            return value.ToString("0.####", CultureInfo.InvariantCulture);
        }
    }
}
