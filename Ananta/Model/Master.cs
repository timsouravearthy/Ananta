using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace Ananta.Model
{
    public class CountryModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
    public class StateModel
    {
        public int Id { get; set; }
        public int? CountryId { get; set; }
        public string Name { get; set; }
    }
    public class DistModel
    {
        public int Id { get; set; }
        public int? StateId { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
    }
    public class Master
    {
        public static string connectionString = MDIParentDashboard.SQLConnection;
        public static List<CountryModel> CountryList()
        {
            List<CountryModel> list= new List<CountryModel>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("GetCountry", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable); connection.Close();
                        foreach (DataRow row in dataTable.Rows)
                        {
                            CountryModel countryModel = new CountryModel();
                            countryModel.Id = Convert.ToInt32(row["ID"].ToString());
                            countryModel.Name = row["Name"].ToString();

                            list.Add(countryModel);
                        }
                    }
                }
            }
            return list;
        }
        public static List<StateModel> StateList(int? CountryID)
        {
            List<StateModel> list = new List<StateModel>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("GetState", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", CountryID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable); connection.Close();
                        foreach (DataRow row in dataTable.Rows)
                        {
                            StateModel countryModel = new StateModel();
                            countryModel.Id = Convert.ToInt32(row["ID"].ToString());
                            countryModel.Name = row["Name"].ToString();

                            list.Add(countryModel);
                        }
                    }
                }
            }
            return list;
        }
        public static List<DistModel> DistList(int? StateID)
        {
            List<DistModel> list = new List<DistModel>();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("GetDistrict", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", StateID);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable); connection.Close();
                        foreach (DataRow row in dataTable.Rows)
                        {
                            DistModel countryModel = new DistModel();
                            countryModel.Id = Convert.ToInt32(row["ID"].ToString());
                            countryModel.Name = row["Name"].ToString();
                            list.Add(countryModel);
                        }
                    }
                }
            }
            return list;
        }
    }
}
