using Ananta.Models;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using RBSCore;
using RBSCore.Classes;
using RBSCore.Extensions;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;


namespace Anantaa.Utils
{
    public static class ImportUtility
    {
        public static DataTable GetItemDataTableFromExcel(Stream ms, bool hasHeader = true)
        {
            try
            {
                using (var pck = new OfficeOpenXml.ExcelPackage())
                {
                    pck.Load(ms);
                    var ws = pck.Workbook.Worksheets.First();
                    DataTable tbl = new DataTable();

                    foreach (var firstRowCell in ws.Cells[1, 1, 1, ws.Dimension.End.Column])
                    {
                        string colName = firstRowCell.Text;
                        tbl.Columns.Add(hasHeader ? firstRowCell.Text : string.Format("Column {0}", colName));
                    }

                    var startRow = hasHeader ? 2 : 1;
                    for (int rowNum = startRow; rowNum <= ws.Dimension.End.Row; rowNum++)
                    {
                        var wsRow = ws.Cells[rowNum, 1, rowNum, ws.Dimension.End.Column];
                        DataRow row = tbl.Rows.Add();
                        foreach (var cell in wsRow)
                        {
                            if (cell.Start.Column <= tbl.Columns.Count)
                            {
                                row[cell.Start.Column - 1] = cell.Value;

                                if (cell.Value != null && (cell.Start.Column == 10 || cell.Start.Column == 13))//Hack for Arr. & Dep. Time
                                {
                                    Double.TryParse(cell.Value.ToString(), out double val);
                                    if (val < 1 && cell.Text != null)
                                        row[cell.Start.Column - 1] = cell.Text;
                                }
                            }
                        }
                    }
                    return tbl;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static string[] GetItemcolumn(Stream ms)
        {
            try
            {
                using (var pck = new OfficeOpenXml.ExcelPackage())
                {
                    pck.Load(ms);
                    var ws = pck.Workbook.Worksheets.First();
                    DataTable tbl = new DataTable();
                    int i = 0;
                    string[] colmn = new string[ws.Dimension.End.Column];
                    foreach (var firstRowCell in ws.Cells[1, 1, 1, ws.Dimension.End.Column])
                    {
                        string colName = firstRowCell.Text;
                        colmn[i] = colName;
                        i++;
                    }
                    return colmn;
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public static int ToIntegerFromExcelValue(object value)
        {

            if (value != DBNull.Value)
            {
                return Convert.ToInt32(value.ToString().Trim());
            }
            return -1;
        }
        public static decimal ToDecimalFromExcelValue(object value)
        {
            try
            {
                if (value != DBNull.Value)
                {
                    return Convert.ToDecimal(value.ToString().Trim());
                }
            }
            catch (Exception)
            {
                //Utility.HandleException(ex, "GuestList Upload ToDecimalFromExcelValue", out string errormsg);
            }
            return 0;
        }
        public static DateTime ParseDateFromExcelValue(object value)
        {
            try
            {
                if (value == DBNull.Value)
                    return DateTime.MinValue;

                string dt = value.ToString().Trim().Replace(" -", "-").Replace(" /", "-").ToUpper();
                string[] formats = new string[] { "dd-M-yy",
"dd-M-yyyy",

"dd-MM-yyyy", "dd-MM-yy",
"dd-MM-yyyy hh:mm:ss","dd-MM-yyyy HH:mm:ss",
"dd-MM-yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss tt",
"dd-MM-yyyy HH:mm:ss tt","d-M-yyyy HH:mm:ss tt",
"dd-MM-yyyy hh:mm tt","dd-MM-yyyy HH:mm tt","dd-MM-yyyy HH:mm","dd-MM-yyyy hh:mm",

"dd/MM/yyyy","d/M/yyyy","dd/MM/yy","d/M/yy","d/MM/yyyy","dd/M/yyyy",

"dd.MM.yyyy", "dd.MM.yy", "dd.M.yyyy", "dd.M.yy", "d.M.yy",
"dd/MM/yy hh:mm:ss tt","d/MM/yyyy hh:mm:ss tt", "d/M/yy", "dd/M/yy","d/M/yyyy", "dd/M/yyyy",
"dd/MM/yyyy hh:mm:ss tt","dd/MM/yyyy hh:mm:ss",

"MM-dd-yyyy hh:mm:ss tt", "MM-dd-yyyy HH:mm:ss tt",
"MM-dd-yyyy h:mm:ss tt","dd-MMM-yy hh:mm:ss tt","dd-MMM-yy HH:mm:ss tt",

"M-dd-yy", "M-dd-yyyy", "M-dd-yy hh:mm:ss tt", "M-dd-yy HH:mm:ss tt",

"M/dd/yy", "M/dd/yyyy", "M/dd/yy hh:mm:ss tt", "M/dd/yy HH:mm:ss tt","M/dd/yyyy hh:mm:ss tt",

"M/d/yyyy hh:mm:ss tt"};

                //Check if the value returned from Excel is a double
                Double.TryParse(value.ToString(), out double dbl);
                DateTime conv = DateTime.FromOADate(dbl);
                if (dbl == 0)
                    conv = DateTime.MinValue;

                if (conv.Equals(DateTime.MinValue))
                {
                    if (!String.IsNullOrWhiteSpace(dt))
                        return DateTime.ParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal);
                    else
                        return DateTime.MinValue;
                }
                else
                    return conv;
            }
            catch (Exception ex)
            {

                string errorDate = Convert.ToString(value);
                // Utility.HandleException1(ex, "GuestList Upload", errorDate);
                throw ex;
            }
        }
        public static DateTime ParseTimeFromExcelValue(object value)
        {
            try
            {
                if (value == DBNull.Value)
                    return DateTime.MinValue;

                string dt = value.ToString();
                dt = dt.Replace(".", ":"); // COnvert 14.05 to 14:05 format

                string[] formats = new string[] { "dd/MM/yy hh:mm:ss tt",
                                              "dd/MM/yy h:mm:ss tt",
                                              "dd/MM/yyyy hh:mm:ss tt",
                                              "MM/dd/yy hh:mm:ss tt", "MM/dd/yyyy hh:mm:ss tt",
                                              "MM/dd/yy h:mm:ss tt", "MM/dd/yyyy h:mm:ss tt",
                "dd/MM/yyyy hh:mm:ss","dd/MM/yy hh:mm:ss","dd-MM-yyyy hh:mm",
                "dd/MM/yyyy h:mm:ss","dd-MM-yyyy hh:mm:ss","dd-MM-yy hh:mm:ss",
                "dd-MM-yyyy h:mm:ss","dd-MM-yyyy HH:mm:ss",
            "hh:mm", "hh:mm tt","hh:mm:ss tt", "h:mm:ss tt", "h:mm tt", "hh:mm tt", "hh:mmtt"};

                if (!String.IsNullOrWhiteSpace(dt))
                {
                    DateTime.TryParseExact(dt, formats, CultureInfo.InvariantCulture, DateTimeStyles.AssumeLocal, out DateTime finalDate);
                    if (finalDate.Equals(DateTime.MinValue))//Check if we couldn't parse the time format specifically, has the user entered it in a string format
                    {
                        var time = TimeSpan.Parse(dt);
                        //finalDate = DateTime.Today.Add;
                    }
                    return finalDate;
                }

                return DateTime.MinValue;
            }
            catch (Exception ex)
            {
                string errormsg = value.ToString();
                //Utility.HandleException(ex, "Date time Problem", out errormsg);
                throw ex;
            }
        }
        public static string ToStringFromExcelValue(object value)
        {
            try
            {
                if (value != DBNull.Value)
                {
                    return value.ToString().Trim();
                }
                return String.Empty;
            }
            catch (Exception ex)
            {
                string errormsg = value.ToString();
                //Utility.HandleException(ex, "FileUpload", out errormsg);

                throw ex;
            }
        }
        
    }
}
