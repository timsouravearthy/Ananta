using Anantaa.Utils.logs;
using System.Text.RegularExpressions;
using System.Data.OleDb;
using System.Data;
using System.Windows.Forms;
using System.Reflection;
using Syncfusion.XlsIO;

namespace Ananta.Model
{
    public class ExcelReader
    {
        public class ExcelPatient
        {
            public string ChartNo { get; set; }
            public string Name { get; set; }
            public string Gender { get; set; }
            public string TestType { get; set; }
            public DateTime DOB { get; set; }
            public int PaymentID { get; set; }
            public string ExcelPath { get; set; }
            public string ReportPath { get; set; }
        }
        public static List<ExcelPatient> GetExcelData()
        {
            List<ExcelPatient> people = new List<ExcelPatient>();
            string sourceFolderPath = AppDomain.CurrentDomain.BaseDirectory + "SHARE";
            if (Directory.Exists(sourceFolderPath))
            {
                string[] excelFiles = Directory.GetFiles(sourceFolderPath, "*.xls");
                foreach (string excelFile in excelFiles)
                {

                    string fileName = Path.GetFileName(excelFile);
                    string pattern = @"_(\w{3})\.xls$";
                    string name = fileName.Split(".")[0];
                    System.Text.RegularExpressions.Match match1 = Regex.Match(fileName, pattern);
                    string TestType = "";
                    if (match1.Success)
                    {
                        TestType = match1.Groups[1].Value;
                    }
                    using (ExcelEngine excelEngine = new ExcelEngine())
                    {
                        IApplication app = excelEngine.Excel;

                        app.DefaultVersion = ExcelVersion.Xlsx;

                        string inputFileName = excelFile;// "Sample.xlsx";
                        IWorkbook workbook = app.Workbooks.Open(inputFileName, ExcelOpenType.Automatic);

                        IWorksheet worksheet = workbook.Worksheets[0];
                        string id = worksheet["A2"].Text;
                        string pname = "";
                        string Gender = "";
                        string DOB = "";
                        if (TestType == "HRV")
                        {
                            string[] fields = id.Split('\t');
                            id = fields[0];
                            pname = fields[1];
                            Gender = fields[2];
                            DOB = fields[4];
                        }
                        else
                        {
                            var ddd = worksheet["A2"].Text;
                            string[] parts = ddd.Split('\t');
                            if (parts.Length == 1)
                            {
                                pname = worksheet["B2"].Text;
                                Gender = worksheet["C2"].Text;
                                DOB = worksheet["E2"].Text;
                            }
                            else
                            {
                                pname = parts[1];// worksheet["B2"].Text;
                                Gender = parts[2];// worksheet["C2"].Text;
                                DOB = parts[4];
                                id = parts[0];
                            }

                        }



                        ExcelPatient person = new ExcelPatient();
                        person.ExcelPath = fileName;// AppDomain.CurrentDomain.BaseDirectory + "ExcelOLD\\" + fileName;
                        person.ChartNo = id;
                        person.Name = pname;
                        person.Gender = Gender;
                        person.TestType = TestType;
                        person.PaymentID = MDIParentDashboard.PaymentID;
                        string value5 = DOB;
                        string format = "MM-dd-yyyy HH:mm";
                        DateTime result = DateTime.ParseExact(value5, format, null);
                        person.DOB = result;
                        person.ReportPath = "";
                        people.Add(person);

                    }
                }
            }
            else
            {
                WriteToFile.Write("Source folder does not exist.");
            }
            return people;
        }
        public static string GetReportPath()
        {
            string path = AppDomain.CurrentDomain.BaseDirectory + "Report";
            //string path = @"C:\AnantaReport";
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            string sourceFolderPath = @"C:\\MEDICORE\\MaxPulse_General\\Image";
            string destinationFolderPath = path;
            try
            {
                if (Directory.Exists(sourceFolderPath))
                {
                    string[] excelFiles = Directory.GetFiles(sourceFolderPath, "*.jpg");
                    foreach (string excelFile in excelFiles)
                    {
                        string fileName = Path.GetFileName(excelFile);
                        string destinationFilePath = Path.Combine(destinationFolderPath, fileName);
                        File.Move(excelFile, destinationFilePath);
                        return path + "\\" + fileName;
                    }

                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            return "";
        }
    }
}
