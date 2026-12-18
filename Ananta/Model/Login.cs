using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;

namespace Ananta.Model
{
    public class LoginModel
    {
        public string UserName { get; set; }
        public string Passwaod { get; set; }
    }
    public class Login
    {
        public static bool loginCheck(LoginModel data,bool Reloginstatus)
        {
            string connectionString = MDIParentDashboard.SQLConnection; ///ConfigurationManager.ConnectionStrings["MyConn"].ToString();

            // Step 2: Connect to the database
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Step 3: Execute the stored procedure
                using (SqlCommand command = new SqlCommand("Login", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // If your stored procedure has parameters, you can add them here
                    command.Parameters.AddWithValue("@UserName", data.UserName);
                    command.Parameters.AddWithValue("@Password", data.Passwaod);
                    command.Parameters.AddWithValue("@ID", 0);

                    // Step 4: Retrieve data (if any)
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (Reloginstatus)
                            {
                                MDIParentDashboard.UserID = reader.GetInt32(0);
                                MDIParentDashboard.Name_U = (reader.GetString(1));
                                MDIParentDashboard.UserName = data.UserName;
                                MDIParentDashboard.MachineNo = reader.GetString(21);
                                MDIParentDashboard.HospitalCode = reader.GetString(22);
                                MDIParentDashboard.HospitalName = reader.GetString(23);
                                MDIParentDashboard.APGAmount = reader.GetDecimal(24);
                                MDIParentDashboard.HRVAmount = reader.GetDecimal(25);
                            }
                            else
                            {
                                if (MDIParentDashboard.UserID!= reader.GetInt32(0))
                                {
                                    return false;
                                }
                            }
                            return true;

                        }
                    }
                }
            }   
            return false;
        }
    }
}
