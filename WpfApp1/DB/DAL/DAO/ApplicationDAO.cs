using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using WpfApp1.DB.Models;

namespace WpfApp1.DB.DAL.DAO
{
    class ApplicationDAO
    {
        private string _connection = @"Server=localhost\MSSQLSERVER01;Database=Globus Technology;Integrated Security=true;TrustServerCertificate=true;";

        public List<Applications> GetApplications()
        {
            var list = new List<Applications>();
            using (SqlConnection sqlConnection = new SqlConnection(_connection))
            {
                sqlConnection.Open();
                string query = "SELECT * FROM Applications";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var application = new Applications()
                            {
                                IdApplication = reader.GetInt32(0),
                                IdService = reader.GetInt32(1),
                                IdUser = reader.GetInt32(2),
                                ApplicationDate = reader.GetDateTime(3),
                                ApplicationStatus = reader.GetString(4),
                                NumberOfRequiredSpecialists = reader.GetInt32(5),
                                Cost = reader.GetInt32(6),
                                Description = reader.GetString(7),
                            };

                            list.Add(application);
                        }
                    }
                }
            }
            return list;
        }
    }
}