using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using WpfApp1.DB.Models;

namespace WpfApp1.DB.DAL.DAO
{
    class ServicesDAO
    {
        private static string _connection = @"Server=localhost\MSSQLSERVER01;Database=Globus Technology;Integrated Security=true;TrustServerCertificate=true;";

        public static List<Services> GetServices()
        {
            var list = new List<Services>();
            using (SqlConnection sqlConnection = new SqlConnection(_connection))
            {
                sqlConnection.Open();
                string query = "SELECT * FROM Services";

                using (SqlCommand sqlCommand = new SqlCommand(query, sqlConnection))
                {
                    using (SqlDataReader reader = sqlCommand.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var service = new Services()
                            {
                                Id = reader.GetInt32(0),
                                ServiceName = reader.GetString(1),
                                DevelopmentArea = reader.GetInt32(2),
                                Duration = reader.GetInt32(3),
                                StartDate = reader.GetDateTime(4),
                                Price = reader.GetInt32(5),
                                TypeOfTeam = reader.GetInt32(6),
                                TeamCapacity = reader.GetInt32(7),
                                AvailableSlots = reader.GetInt32(8),
                                Image = reader.GetString(9),
                            };

                            list.Add(service);
                        }
                    }
                }
            }
            return list;
        }
    }
}