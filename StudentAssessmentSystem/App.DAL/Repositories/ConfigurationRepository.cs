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
    public class ConfigurationRepository : IConfigurationRepository
    {
        public List<GradeScaleRecord> GetGradeScale()
        {
            DataTable table = Db.Query("SELECT ScaleId,Letter,MinPercent,MaxPercent FROM GradingScales ORDER BY MinPercent DESC");
            var result = new List<GradeScaleRecord>();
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

        public AssessmentRuleSettings GetSettings()
        {
            DataTable table = Db.Query("SELECT SettingKey,SettingValue FROM SystemSettings");
            var values = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (DataRow row in table.Rows) values[Convert.ToString(row["SettingKey"])] = Convert.ToString(row["SettingValue"]);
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

        public void SaveGradeScale(IList<GradeScaleRecord> ranges)
        {
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        Execute(connection, transaction, "DELETE FROM GradingScales");
                        foreach (GradeScaleRecord range in ranges)
                        {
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
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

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
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        foreach (KeyValuePair<string, string> value in values)
                        {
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
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private static void Execute(SqlConnection connection, SqlTransaction transaction, string sql)
        {
            using (SqlCommand command = new SqlCommand(sql, connection, transaction)) command.ExecuteNonQuery();
        }

        private static double ReadDouble(IDictionary<string, string> values, string key, double fallback)
        {
            string text;
            double parsed;
            return values.TryGetValue(key, out text) && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out parsed)
                ? parsed : fallback;
        }

        private static string Format(double value) { return value.ToString("0.####", CultureInfo.InvariantCulture); }
    }
}
