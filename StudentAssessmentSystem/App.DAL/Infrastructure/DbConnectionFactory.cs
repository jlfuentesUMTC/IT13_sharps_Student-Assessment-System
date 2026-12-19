using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;
using System.Data.SqlClient;

namespace App.DAL.Infrastructure
{
    // Define db connection factory.
    public static class DbConnectionFactory
    {
        // Create the data.
        public static SqlConnection Create()
        {
            var settings =
                ConfigurationManager.ConnectionStrings["AssessmentDb"];

            if (settings == null ||
                string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException(
                    "AssessmentDb connection string was not found.");
            }

            return new SqlConnection(settings.ConnectionString);
        }
    }
}
