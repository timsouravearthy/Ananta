using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.OleDb;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;
using System.Configuration;
using System.Xml.Linq;
using Anantaa.Utils.logs;
using static Ananta.Model.ExcelReader;

namespace Ananta.Model
{
    public class PatientModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string DOB { get; set; }
        public string Gender { get; set; }

    }
    public class TodayAndTotalCount
    {
        public decimal TodayPayment { get; set; }
        public int TodayPatient { get; set; }
        public int TodayTest { get; set; }
        public decimal TotalPayment { get; set; }
        public int TotalPatient { get; set; }
        public int TotalTest { get; set; }

    }
    public class Patient
    {
       public static string connectionString = ConfigurationManager.ConnectionStrings["AccessDBConn"].ToString();
        public static bool Save(PatientModel data)
        {
            
            string insertQuery = "INSERT INTO PatientDB (ChartNO, FirstName,LastName,BirthDay,Sex,RegDate,LatestDate) VALUES (@ChartNO, @FirstName,@LastName,@BirthDay,@Sex,@RegDate,@LatestDate)";

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                using (OleDbCommand command = new OleDbCommand(insertQuery, connection))
                {
                    // Replace "IDValue" and "NameValue" with actual values you want to insert
                    command.Parameters.AddWithValue("@ChartNO", data.Id);
                    command.Parameters.AddWithValue("@FirstName", "Noname");
                    command.Parameters.AddWithValue("@LastName", data.Name);
                    command.Parameters.AddWithValue("@BirthDay", Convert.ToDateTime(data.DOB).ToString("dd-MM-yyy HH:mm:ss"));
                    command.Parameters.AddWithValue("@Sex", data.Gender);
                    command.Parameters.AddWithValue("@RegDate", Convert.ToDateTime(System.DateTime.Now).ToString("dd-MM-yyy HH:mm:ss"));
                    command.Parameters.AddWithValue("@LatestDate", Convert.ToDateTime(System.DateTime.Now).ToString("dd-MM-yyy HH:mm:ss"));

                    try
                    {
                        connection.Open();
                        int rowsAffected = command.ExecuteNonQuery();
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
        public static bool Updae(string ID)
        {
            
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {

                string date = Convert.ToDateTime(System.DateTime.Now).ToString("dd-MM-yyy HH:mm:ss");
                string query = "update PatientDB set LatestDate='"+ date + "' where ChartNO='"+ ID + "'";

                // Create a command object
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    connection.Open();
                    int rowsAffected = command.ExecuteNonQuery();
                    connection.Close();
                    // Check if any rows were affected
                    if (rowsAffected > 0)
                    {
                        connection.Close();
                        return true;
                    }
                    else
                    {
                       // Console.WriteLine("No rows were updated.");
                    }
                }
            }
            return false;
        }
        public static bool CheckID(PatientModel data)
        {
            
            // SQL Query to fetch a single record
            string query = "SELECT ChartNO,LastName FROM PatientDB WHERE ChartNO='" + data.Id+"';"; // Change this query as per your requirement

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        OleDbDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            reader.Read();
                            string id = reader.GetString(0); 
                            string name = reader.GetString(1);
                            connection.Close();
                            return true;
                            Console.WriteLine($"ID: {id}, Name: {name}");
                        }
                        else
                        {
                            Console.WriteLine("No records found.");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("Error: " + ex.Message);
                    }
                    return false;

                }
            }
        }
        public static DataTable PatientList(string search)
        {

            string connectionString = MDIParentDashboard.SQLConnection; ;
            DataTable dataTable = new DataTable();
            // Create a connection to the database
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                string query;
                if (search==null || search == "")
                {
                    query = "SELECT ChartNO as ID, LastName as Name,BirthDay as [Date of Birth],Sex as Gender FROM PatientDB order by LatestDate desc";
                }
                else
                {
                    query = "SELECT ChartNO as ID, LastName as Name,BirthDay as [Date of Birth],Sex as Gender FROM PatientDB where ChartNO like '%"+search+ "%' or LastName like '%"+search+"%' order by LatestDate desc";
                }
                OleDbDataAdapter adapter = new OleDbDataAdapter(query, connection);
                adapter.Fill(dataTable);
                connection.Close();
                return dataTable;
            }
            return dataTable;

        }
        
        public static int totalPatient()
        {
            // SQL Query to fetch a single record
            string query = "SELECT count(ChartNO) FROM PatientDB"; // Change this query as per your requirement

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    try
                    {
                        connection.Open();
                        OleDbDataReader reader = command.ExecuteReader();
                        if (reader.HasRows)
                        {
                            reader.Read();
                            var count = reader.GetInt32(0);
                            return count;
                        }
                        else
                        {
                            Console.WriteLine("No records found.");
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
        //public static int GetAutoIDNo()
        //{
        //    string connectionSql = MDIParentDashboard.SQLConnection;
        //   // string query = "SELECT (COUNT(ChartNO) + 1) FROM Patient WHERE ChartNO LIKE '%/' + RIGHT(CAST(YEAR(GETDATE()) AS VARCHAR), 2) + '-' + CAST((CAST(RIGHT(CAST(YEAR(GETDATE()) AS VARCHAR), 2) AS INT) + 1) AS VARCHAR) + '%'";
        //    string query = "SELECT top 1 (ID) FROM Patient order by ID desc";

        //    using (SqlConnection connection = new SqlConnection(connectionSql))
        //    {
        //        // Open the connection
        //        connection.Open();
        //        using (SqlCommand command = new SqlCommand(query, connection))
        //        {
        //            int count = (int)command.ExecuteScalar();

        //            connection.Close();
        //            return count;
        //        }
        //    }
        //    return 0;
        //}
        public static int GetAutoIDNo()
        {
            // Check if SQLConnection is initialized
            if (string.IsNullOrEmpty(MDIParentDashboard.SQLConnection))
            {
                throw new InvalidOperationException("SQLConnection is not initialized.");
            }

            string connectionSql = MDIParentDashboard.SQLConnection;
            string query = "SELECT top 1 (ID+1) FROM Patient ORDER BY ID DESC";

            using (SqlConnection connection = new SqlConnection(connectionSql))
            {
                // Open the connection
                connection.Open();
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    object result = command.ExecuteScalar();
                    if (result != null && int.TryParse(result.ToString(), out int count))
                    {
                        connection.Close();
                        return count;
                    }
                    else
                    {
                        // Handle scenario where no ID is returned (e.g., empty table)
                        connection.Close();
                        return 1; // Assuming ID starts from 1
                    }
                }
            }
        }

        /* public static int TotalPatient()
         {
             string connectionSql = MDIParentDashboard.SQLConnection;
             //string query = "SELECT COUNT(PatientDB) FROM PatientDB WHERE YEAR(RegDate) = YEAR(Date())";
             string query = "SELECT COUNT(*) FROM Patient where CreatedBy='"+ MDIParentDashboard.UserID + "' and convert(date,CreatedOn) =convert(date,GETDATE())";

             using (SqlConnection connection = new SqlConnection(connectionSql))
             {
                 // Open the connection
                 connection.Open();
                 using (SqlCommand command = new SqlCommand(query, connection))
                 {
                     int count = (int)command.ExecuteScalar();
                     connection.Close();
                     return count;
                 }
             }
             return 0;
         }*/
        public static bool SqlSave(ExcelPatient data)
        {
         string connectionSql = MDIParentDashboard.SQLConnection;

        string insertQuery = "INSERT INTO Patient (ChartNO, FirstName,LastName,BirthDay,Sex,RegDate,LatestDate,TestType,Active,CreatedOn,PaymentID,CreatedBy,ExcelPath,ReportPath,TestCode) VALUES (@ChartNO, @FirstName,@LastName,@BirthDay,@Sex,@RegDate,@LatestDate,@TestType,@Active,@CreatedOn,@PaymentID,@CreatedBy,@ExcelPath,@ReportPath,@TestCode);SELECT SCOPE_IDENTITY();";

            using (SqlConnection connection = new SqlConnection(connectionSql))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    
                    command.Parameters.AddWithValue("@ChartNO", data.ChartNo??" ");
                    command.Parameters.AddWithValue("@FirstName", "");
                    command.Parameters.AddWithValue("@LastName", data.Name);
                    command.Parameters.AddWithValue("@BirthDay", data.DOB);
                    command.Parameters.AddWithValue("@Sex", data.Gender);
                    command.Parameters.AddWithValue("@RegDate", System.DateTime.Now);
                    command.Parameters.AddWithValue("@LatestDate", System.DateTime.Now);
                    command.Parameters.AddWithValue("@TestType", data.TestType);
                    command.Parameters.AddWithValue("@Active", true);
                    command.Parameters.AddWithValue("@CreatedOn", System.DateTime.Now);
                    command.Parameters.AddWithValue("@PaymentID", data.PaymentID);
                    command.Parameters.AddWithValue("@CreatedBy", SystemUser.ID());
                    command.Parameters.AddWithValue("@ExcelPath", data.ExcelPath);
                    command.Parameters.AddWithValue("@ReportPath", data.ReportPath);
                    string uniqueCode = GenuniqueCode();
                    command.Parameters.AddWithValue("@TestCode", uniqueCode);

                    try
                    {
                        connection.Open();
                        int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                        MDIParentDashboard.NewPatientID = rowsAffected;
                        connection.Close();
                        TestCode(uniqueCode);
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
        public static string GenuniqueCode()
        {
            DateTime now = DateTime.Now;

            string formattedDateTime = now.ToString("yyyyMMddHHmmssffff");

            string guid = Guid.NewGuid().ToString("N");
            string uniqueCode = formattedDateTime + guid;
            return uniqueCode;
        }
        public static bool TestCode(string uniqueCode)
        {
            string connectionSql = MDIParentDashboard.SQLConnection;
            using (SqlConnection connection = new SqlConnection(connectionSql))
            {
                connection.Open();
                using (SqlCommand command = new SqlCommand("[dbo].[PatientTestCodeGent]", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;

                    command.Parameters.Add(new SqlParameter("@Code", uniqueCode));

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        connection.Close();                        
                        return true;                       
                    }
                }
            }
            return false;
        }
        public static bool UpdateReport(int ID, string Path)
        {
            string connectionSql = MDIParentDashboard.SQLConnection;
            string insertQuery = "UPDATE Patient SET ReportPath=@ReportPath WHERE ID=@ID";
            using (SqlConnection connection = new SqlConnection(connectionSql))
            {
                using (SqlCommand command = new SqlCommand(insertQuery, connection))
                {
                    command.Parameters.AddWithValue("@ID", ID);
                    command.Parameters.AddWithValue("@ReportPath", Path);
                    try
                    {
                        connection.Open();
                        int rowsAffected = Convert.ToInt32(command.ExecuteScalar());
                        MDIParentDashboard.RePaymentID = 0;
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
        public static string PatientID()
        {
            int year= DateTime.Now.Year % 100;
            int year1= year+1;
            int count = Patient.GetAutoIDNo();
            //string ID = year.ToString() + "-" + year1.ToString() + "-" + SystemUser.GetHospitalName().Substring(0, 2).ToUpper() + "-" + SystemUser.GetMachineNo().Substring(0, 2).ToUpper() + "-000" + count;
            string ID =  SystemUser.GetHospitalName().Substring(0, 2).ToUpper() +"-"+ SystemUser.GetMachineNo().Substring(SystemUser.GetMachineNo().Length - 2, 2).ToUpper() + "-000" + count +"-"+ year.ToString() + "" + year1.ToString();
            return ID;
        }
    }
}
