using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    public class AccountModel
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string Gender { get; set; }
        public string DOB { get; set; }
        public string EmpCode { get; set; }
        public string Designation { get; set; }
    }
    public class Account
    {
        public static AccountModel GetAccount()
        {
            string connectionString = MDIParentDashboard.SQLConnection;
            AccountModel m = new AccountModel();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("GetAccount", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", MDIParentDashboard.UserID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            m.Id = reader.GetInt32(0);
                            m.Name = (reader.GetString(1));
                            m.UserName = reader.GetString(2);
                            m.Password = reader.GetString(3);
                            m.Gender = reader.GetString(10);
                            m.DOB = reader.GetString(20);
                            m.Designation = reader.GetString(13);
                            m.EmpCode = reader.GetString(12);
                            return m;
                        }
                    }
                }
            }
            return m;
        }
    }
}
