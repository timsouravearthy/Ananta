using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    
    public class TestHistory
    {
        public static string connectionString = MDIParentDashboard.SQLConnection;
        public static DataTable TestList(string search,DateTime Start,DateTime End)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("TestReportList", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@search", search);
                    command.Parameters.AddWithValue("@ID", SystemUser.ID());
                    command.Parameters.AddWithValue("@SDate", Start);
                    command.Parameters.AddWithValue("@EDate", End);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable); connection.Close();
                        return dataTable;
                    }
                }
            }
            return dataTable;

        }
        public static TodayAndTotalCount GetTotalAndTodayCount()
        {
            TodayAndTotalCount data=new TodayAndTotalCount();
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("[dbo].[GetTotalAndTodayCount]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@ID", SystemUser.ID());
                    // Step 4: Retrieve data (if any)
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {                           
                            data.TodayPayment = reader.GetDecimal(0);
                            data.TodayPatient = reader.GetInt32(1);
                            data.TodayTest = reader.GetInt32(2);
                            data.TotalPayment = reader.GetDecimal(3);
                            data.TotalPatient = reader.GetInt32(4);
                            data.TotalTest = reader.GetInt32(5);
                            connection.Close();
                            return data;
                        }
                    }
                }
            }
            data.TodayPayment = 0;
            data.TodayPatient = 0;
            data.TodayTest = 0;
            data.TotalPayment = 0;
            data.TotalPatient = 0;
            data.TotalTest = 0;
            return data;
        }
    }
}
