using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ananta.Model
{
    public class PaymentModel
    {
        public int Id { get; set; }
        public string UHId { get; set; }
        public string PaymentNo { get; set; }
        public string PatientNo { get; set; }
        public string Name { get; set; }
        public string Mobile { get; set; }
        public decimal? amount { get; set; }
        public string paytype {  get; set; }
        public string Address {  get; set; }
        public int DistID {  get; set; }

        public string Country { get; set; }
        public string State { get; set; }
        public string Dist { get; set; }

    }
    public class Payment
    {
        public static string connectionString = MDIParentDashboard.SQLConnection;

        public static bool Save(PaymentModel data)
        {

            string insertQuery = "INSERT INTO Payment (PaymentNo, Name,MobileNo,DistrictID,Address,Amount,Status,Respose,PayType,Active,CreatedOn,CreatedBy,PatientNo,UHID) VALUES (@PaymentNo, @Name,@MobileNo,@DistrictID,@Address,@Amount,@Status,@Respose,@PayType,@Active,@CreatedOn,@CreatedBy,@PatientNo,@UHID);SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@PaymentNo", GetPaymentNo());
                    command.Parameters.AddWithValue("@PatientNo", data.PatientNo);
                    command.Parameters.AddWithValue("@Name", data.Name);
                    command.Parameters.AddWithValue("@MobileNo", data.Mobile);
                    command.Parameters.AddWithValue("@DistrictID", data.DistID);
                    command.Parameters.AddWithValue("@Address", data.Address);
                    command.Parameters.AddWithValue("@Amount", data.amount);
                    command.Parameters.AddWithValue("@Status", true);
                    command.Parameters.AddWithValue("@Respose", "");
                    command.Parameters.AddWithValue("@PayType", data.paytype??"");
                    command.Parameters.AddWithValue("@Active", true);
                    command.Parameters.AddWithValue("@CreatedOn", System.DateTime.Now);
                    command.Parameters.AddWithValue("@CreatedBy", SystemUser.ID());
                    command.Parameters.AddWithValue("@UHID", data.UHId);

                    try
                    {
                        connection.Open();
                        int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                        MDIParentDashboard.PatientID = data.PaymentNo;
                        MDIParentDashboard.PaymentID = rowsAffected;
                        MDIParentDashboard.NewPatient = true;
                        connection.Close();
                        return true;

                    }
                    catch (Exception ex)
                    {


                    }
                }
            }
            return false;
        }
        public static string GetPaymentNo()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                // Step 3: Execute the stored procedure
                using (SqlCommand command = new SqlCommand("AutoPaymentNo", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    // Step 4: Retrieve data (if any)
                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            var no = reader.GetString(0); 
                            return no;

                        }
                    }
                }
            }
            return null;
        }
        public static DataTable PaymentList(string search)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("GetPaymentList", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@search", search);
                    command.Parameters.AddWithValue("@ID", SystemUser.ID());
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable); connection.Close();
                        return dataTable;
                    }
                }
            }
            return dataTable;

        }
        public static DataTable RegisterPaymentList(string search)
        {
            DataTable dataTable = new DataTable();

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("RegisterPaymentList", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    command.Parameters.AddWithValue("@search", search);
                    command.Parameters.AddWithValue("@ID", SystemUser.ID());
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable); connection.Close();
                        int rowCount = dataTable.Rows.Count;
                        return dataTable;
                    }
                }
            }
            return dataTable;

        }
        public static DataTable TodayList()
        {
            DataTable dataTable = new DataTable();
            string connectionSqL = MDIParentDashboard.SQLConnection;

            using (SqlConnection connection = new SqlConnection(connectionSqL))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("TodayTestList", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    int id = SystemUser.ID();
                    command.Parameters.AddWithValue("@ID", id);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(command))
                    {
                        adapter.Fill(dataTable);
                        connection.Close();
                        return dataTable;
                    }
                }
            }
            return dataTable;

        }
        public static bool RePayment(PaymentModel data,string PaymentType)
        {
            string connectionString = MDIParentDashboard.SQLConnection;
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("Select * from Payment where ID=@ID", connection))
                {
                    command.Parameters.AddWithValue("@ID", data.Id);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            data.Id = reader.GetInt32(0);
                            data.Name = reader.GetString(2);
                            data.Mobile = reader.GetString(3);
                            data.DistID = reader.GetInt32(4);
                            data.Address = reader.GetString(5);
                            data.paytype = PaymentType;
                            Save(data);
                            return true;
                        }
                    }
                }
            }
            /*string insertQuery = "INSERT INTO RePaymentTest (PaymentID, Amount,Active,CreatedBy,CreatedOn) VALUES (@PaymentID,@Amount,@Active,@CreatedBy,@CreatedOn);SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@PaymentID", data.Id);
                    command.Parameters.AddWithValue("@Amount", data.amount);
                    command.Parameters.AddWithValue("@Active", true);
                    command.Parameters.AddWithValue("@CreatedOn", System.DateTime.Now);
                    command.Parameters.AddWithValue("@CreatedBy", SystemUser.ID());
                    try
                    {
                        connection.Open();
                        int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                        MDIParentDashboard.RePaymentID = rowsAffected;
                        connection.Close();
                        return true;

                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }*/
            return false;
        }
        public static bool UpdatePaymentAmount(int ID,decimal? amount,string PaymentType)
        {
            string insertQuery = "UPDATE Payment SET Amount=@Amount,PayType=@PaymentType WHERE ID=@ID";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@ID", ID);
                    command.Parameters.AddWithValue("@Amount", amount);
                    command.Parameters.AddWithValue("@PaymentType", PaymentType);
                    try
                    {
                        connection.Open();
                        int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                        connection.Close();
                        return true;

                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }
            return false;
        }
        public static bool AddPaymentTransaction(int ID, string Transaction)
        {
            string insertQuery = "UPDATE Payment SET Respose=@PaymentType WHERE ID=@ID";
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@ID", ID);
                    command.Parameters.AddWithValue("@PaymentType", Transaction);
                    try
                    {
                        connection.Open();
                        int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                        connection.Close();
                        return true;

                    }
                    catch (Exception ex)
                    {

                        throw ex;
                    }
                }
            }
            return false;
        }
        public static Boolean CheckTransaction(string TransactionID)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (SqlCommand command = new SqlCommand("Select count(Respose) from Payment where Respose=@ID", connection))
                {
                    command.Parameters.AddWithValue("@ID", TransactionID);

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            if (reader.GetInt32(0) == 0)
                            {
                                return true;
                            }
                            return false;
                        }
                    }
                }
            }
            return false;
        }
    }

}
