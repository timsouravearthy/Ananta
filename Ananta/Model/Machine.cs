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
    public class MachineModel
    {
        public int? Id { get; set; }
        public string Name { get; set; }
        public string MachineNo { get; set; }
        public DateTime? Make { get; set; }
        public string Model { get; set; }
        public string Discription { get; set; }
        public string Hostipal { get; set; }
        public string Address { get; set; }
    }
    public class Machine
    {
        public static MachineModel GetInfo()
        {
            string connectionString = MDIParentDashboard.SQLConnection;
            MachineModel m = new MachineModel();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("GetMachine", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", MDIParentDashboard.UserID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            m.Id = reader.GetInt32(0);
                            m.Name = (reader.GetString(1));
                            m.MachineNo = reader.GetString(2);
                            m.Make=reader.GetDateTime(3);
                            m.Model = reader.GetString(4);
                            m.Discription = reader.GetString(5);
                            m.Hostipal = reader.GetString(6);
                            m.Address = reader.GetString(8);
                            return m;
                        }
                    }
                }
            }
            return m;
        }
    }
}
