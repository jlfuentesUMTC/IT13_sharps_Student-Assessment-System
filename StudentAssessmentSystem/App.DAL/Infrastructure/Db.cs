using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace App.DAL.Infrastructure
{
    public static class Db
    {
        public static DataTable Query(
            string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);

                var table = new DataTable();

                using (var adapter = new SqlDataAdapter(cmd))
                {
                    adapter.Fill(table);
                }

                return table;
            }
        }

        public static int Execute(
            string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection conn = DbConnectionFactory.Create())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddRange(parameters);

                conn.Open();

                return cmd.ExecuteNonQuery();
            }
        }
    }
}