using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using App.DAL.Infrastructure;
using App.DAL.Interfaces;
using App.Models.Academic;

namespace App.DAL.Repositories
{
    public class AcademicRepository : IAcademicRepository
    {
        public List<AcademicTerm> GetTerms()
        {
            DataTable table = Db.Query("SELECT TermId,Name,AcademicYear,StartDate,EndDate,IsCurrent FROM AcademicTerms ORDER BY StartDate DESC");
            var list = new List<AcademicTerm>();
            foreach (DataRow row in table.Rows) list.Add(new AcademicTerm
            {
                TermId = Convert.ToInt32(row["TermId"]), Name = Convert.ToString(row["Name"]),
                AcademicYear = Convert.ToString(row["AcademicYear"]), StartDate = Convert.ToDateTime(row["StartDate"]),
                EndDate = Convert.ToDateTime(row["EndDate"]), IsCurrent = Convert.ToBoolean(row["IsCurrent"])
            });
            return list;
        }

        public int SaveTerm(AcademicTerm term)
        {
            if (term.TermId == 0)
            {
                DataTable table = Db.Query("INSERT INTO AcademicTerms (Name,AcademicYear,StartDate,EndDate,IsCurrent) OUTPUT INSERTED.TermId VALUES (@name,@year,@start,@end,0)", Parameters(term));
                return Convert.ToInt32(table.Rows[0][0]);
            }
            var values = new List<SqlParameter>(Parameters(term)) { new SqlParameter("@id", term.TermId) };
            Db.Execute("UPDATE AcademicTerms SET Name=@name,AcademicYear=@year,StartDate=@start,EndDate=@end WHERE TermId=@id", values.ToArray());
            return term.TermId;
        }

        public void SetCurrentTerm(int termId)
        {
            using (SqlConnection connection = DbConnectionFactory.Create())
            {
                connection.Open();
                using (SqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        new SqlCommand("UPDATE AcademicTerms SET IsCurrent=0", connection, transaction).ExecuteNonQuery();
                        using (var command = new SqlCommand("UPDATE AcademicTerms SET IsCurrent=1 WHERE TermId=@id", connection, transaction))
                        { command.Parameters.AddWithValue("@id", termId); if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Term not found."); }
                        transaction.Commit();
                    }
                    catch { transaction.Rollback(); throw; }
                }
            }
        }

        private static SqlParameter[] Parameters(AcademicTerm term)
        {
            return new[] { new SqlParameter("@name", term.Name), new SqlParameter("@year", term.AcademicYear),
                new SqlParameter("@start", term.StartDate.Date), new SqlParameter("@end", term.EndDate.Date) };
        }
    }
}
