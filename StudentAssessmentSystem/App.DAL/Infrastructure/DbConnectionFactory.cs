using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace App.DAL.Infrastructure
{
    public static class DbConnectionFactory
    {
        public static SqlConnection Create()
        {
            string cs = ConfigurationManager.ConnectionStrings["AssessmentDb"].ConnectionString;
            return new SqlConnection(cs);
        }
    }
}
