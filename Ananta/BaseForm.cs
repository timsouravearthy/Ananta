using Ananta.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Ananta
{
    public class ExceptionLog
    {

        public static void Save(Exception ex)
        {
            string connectionString = MDIParentDashboard.SQLConnection;
            string insertQuery = "INSERT INTO ExceptionLog (Exception,CreatedDateTime,LoggedBy) VALUES (@Exception,@CreatedDateTime,@LoggedBy)";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    string message = $"Inner Exception Message From Desktop. \n Exception occurred at {DateTime.Now}:\n{ex.ToString()}\n\n";
                    // Replace "IDValue" and "NameValue" with actual values you want to insert
                    command.Parameters.AddWithValue("@Exception", message);
                    command.Parameters.AddWithValue("@CreatedDateTime", System.DateTime.Now);
                    command.Parameters.AddWithValue("@LoggedBy", SystemUser.UserName());

                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    connection.Close();

                }
            }
        }

    }
}
