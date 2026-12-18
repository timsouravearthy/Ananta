using Anantaa.Utils.logs;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    public class Hostipal
    {
        public static int TotalHostipal()
        {
            string connectionString= MDIParentDashboard.SQLConnection;
            MachineModel m = new MachineModel();
            string query = "SELECT count(ID) FROM Hospital"; // Change this query as per your requirement

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        SqlDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            reader.Read();
                            var count = reader.GetInt32(0);
                            return count;
                        }
                    }
                    catch (Exception ex)
                    {
                        WriteToFile.Write("Error: " + ex.Message);
                    }
                    return 0;

                }
            }
            return 0;
        }
    }
}
