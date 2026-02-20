using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace WpfApp1.DB.DAL
{
    class Utils
    {
        private static string _connection = @"Server=localhost\MSSQLSERVER01;Database=Globus Technology;Integrated Security=true;TrustServerCertificate=true;";

        public static string CheckLogin(string login, string password)
        {
            using (SqlConnection connection = new SqlConnection(_connection))
            {
                connection.Open();

                string sql = "SELECT TOP 1 Role FROM Users WHERE Login = @Login AND Password = @Password";

                using (SqlCommand sqlCommand = new SqlCommand(sql, connection))
                {
                    sqlCommand.Parameters.AddWithValue("@Login", login);
                    sqlCommand.Parameters.AddWithValue("@Password", password);

                    object result = sqlCommand.ExecuteScalar();
                    return result?.ToString(); 
                }
            }
        }
    }
}
