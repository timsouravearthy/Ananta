
using Anantaa.Utils.logs;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Threading;

namespace Anantaa.Utils
{
    public class UtilsControl
    {
        #region Access File Configuration

        private const string AccessDirectory = @"C:\Access";
        private const string AccessFilePath = @"C:\Access\Access.txt";
        private const string AccessMutexName =
            @"Global\Anantaa_AccessFile_Lock";

        #endregion

        #region Access File Lock


        private static T ExecuteWithAccessLock<T>(Func<T> action)
        {
            var security = new MutexSecurity();

            security.AddAccessRule(
                new MutexAccessRule(
                    new SecurityIdentifier(
                        WellKnownSidType.AuthenticatedUserSid,
                        null
                    ),
                    MutexRights.FullControl,
                    AccessControlType.Allow
                )
            );

            bool createdNew;

            using (Mutex mutex = MutexAcl.Create(
                false,
                AccessMutexName,
                out createdNew,
                security))
            {
                bool lockAcquired = false;

                try
                {
                    try
                    {
                        lockAcquired = mutex.WaitOne(
                            TimeSpan.FromSeconds(30)
                        );
                    }
                    catch (AbandonedMutexException)
                    {
                        lockAcquired = true;
                    }

                    if (!lockAcquired)
                    {
                        throw new TimeoutException(
                            "Unable to acquire Access.txt file lock."
                        );
                    }

                    Directory.CreateDirectory(AccessDirectory);

                    if (!File.Exists(AccessFilePath))
                    {
                        File.WriteAllLines(

                            AccessFilePath,
                            new[]
                            {
                                "Application-Access=false",
                                "Application-Status=false"
                            }
                        );
                    }

                    return action();
                }
                finally
                {
                    if (lockAcquired)
                    {
                        mutex.ReleaseMutex();
                    }
                }
            }
        }



        #endregion

        #region AccessToOpen

        public static bool AccessToOpen
        {
            get
            {
                return ExecuteWithAccessLock(() =>
                {
                    string[] lines = File.ReadAllLines(AccessFilePath);

                    return lines.Any(line =>
                        line.Trim().Equals(
                            "Application-Access=true",
                            StringComparison.OrdinalIgnoreCase));
                });
            }
        }

        #endregion

        #region ReAccessToOpen

        public static bool ReAccessToOpen(bool status)
        {
            ExecuteWithAccessLock(() =>
            {
                string[] lines = File.ReadAllLines(AccessFilePath);

                bool applicationStatus = lines.Any(line =>
                    line.Trim().Equals(
                        "Application-Status=true",
                        StringComparison.OrdinalIgnoreCase));

                string[] updatedLines =
                {
                    "Application-Access=" +
                    status.ToString().ToLowerInvariant(),

                    "Application-Status=" +
                    applicationStatus.ToString().ToLowerInvariant()
                };

                File.WriteAllLines(AccessFilePath, updatedLines);

                return true;
            });

            if (status)
            {
                WriteToFile.Write(
                    "Maxpulse Open Access Done--- " + DateTime.Now);
            }
            else
            {
                WriteToFile.Write(
                    "Maxpulse Open Access Close--- " + DateTime.Now);
            }

            return false;
        }

        #endregion

        #region ApplicationStatus

        public static bool ApplicationStatus
        {
            get
            {
                return ExecuteWithAccessLock(() =>
                {
                    string[] lines = File.ReadAllLines(AccessFilePath);

                    return lines.Any(line =>
                        line.Trim().Equals(
                            "Application-Status=true",
                            StringComparison.OrdinalIgnoreCase));
                });
            }
        }

        #endregion

        #region Application Open

        public static void ApplicationOpen()
        {
            /*
            if (Process.GetProcessesByName("MaxPulse").Length == 0)
            {
            */

            Process.Start(
                @"C:\MEDICORE\MaxPulse_General\MaxPulse.exe");

            WriteToFile.Write(
                "MaxPulse Application is Open -----" + DateTime.Now);

            /*
            }
            else
            {
                WriteToFile.Write(
                    "MaxPulse is already running.-----" + DateTime.Now);
            }
            */
        }

        public static void MyApplicationOpen()
        {
            Process[] maxPulse =
                Process.GetProcessesByName("Ananta");

            if (maxPulse.Length == 0)
            {
                ProcessStartInfo startInfo = new ProcessStartInfo();

                startInfo.FileName =
                    @"C:\MaxPluse-2.0\Application\Ananta.exe";

                startInfo.WindowStyle =
                    ProcessWindowStyle.Normal;

                Process.Start(startInfo);

                WriteToFile.Write(
                    "My Application Application is Open -----" +
                    DateTime.Now);
            }
            else
            {
                WriteToFile.Write(
                    "My Application is already running.-----" +
                    DateTime.Now);
            }
        }

        #endregion

        #region Application Close


        public static void ApplicationClose()
        {
            try
            {
                Process[] processes =
                    Process.GetProcessesByName("MaxPulse");

                if (processes.Length == 0)
                {
                    WriteToFile.Write(
                        "MaxPulse is not running: " + DateTime.Now);
                    return;
                }

                foreach (Process process in processes)
                {
                    try
                    {
                        // Try graceful close first
                        if (!process.HasExited)
                        {
                            process.CloseMainWindow();

                            if (!process.WaitForExit(5000))
                            {
                                // Force close if still running
                                process.Kill();
                                process.WaitForExit(5000);
                            }
                        }

                        WriteToFile.Write(
                            "MaxPulse closed: " + DateTime.Now);
                    }
                    finally
                    {
                        process.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                WriteToFile.Error(
                    "MaxPulse Close Error: " + ex);
            }
        }


        public static void MyApplicationClose()
        {
            Process[] maxPulse =
                Process.GetProcessesByName("Ananta");

            if (maxPulse.Length > 0)
            {
                foreach (Process max in maxPulse)
                {
                    max.Kill();

                    WriteToFile.Write(
                        "My Application is Close -----" +
                        DateTime.Now);

                    max.Dispose();
                }
            }
            else
            {
                WriteToFile.Write(
                    "My is not running. -----" + DateTime.Now);
            }
        }

        #endregion

        #region Hidden Folder

        public static void HiddenFolder()
        {
            try
            {
                string folderPath = @"C:\MEDICORE";

                if (Directory.Exists(folderPath))
                {
                    FileAttributes attributes =
                        File.GetAttributes(folderPath);

                    attributes |= FileAttributes.Hidden;

                    File.SetAttributes(folderPath, attributes);

                    WriteToFile.Write(
                        "MEDICORE Folder hidden successfully.");
                }
                else
                {
                    WriteToFile.Write(
                        "Folder does not exist.");
                }
            }
            catch (Exception ex)
            {
                WriteToFile.Write(
                    "An error occurred: " + ex.Message);
            }
        }

        #endregion

        #region Move Excel File

        public static void MoveExcelFile()
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "ExcelOLD");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string sourceFolderPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "SHARE");

            string destinationFolderPath = path;

            try
            {
                if (Directory.Exists(sourceFolderPath))
                {
                    string[] excelFiles =
                        Directory.GetFiles(
                            sourceFolderPath, "*.xls");

                    foreach (string excelFile in excelFiles)
                    {
                        string fileName =
                            Path.GetFileName(excelFile);

                        string destinationFilePath =
                            Path.Combine(
                                destinationFolderPath,
                                fileName);

                        CheckExistsFile(
                            destinationFolderPath,
                            fileName);

                        File.Move(
                            excelFile,
                            destinationFilePath);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        public static void CheckExistsFile(
            string destinationFilePath,
            string FileName)
        {
            string fullPath = Path.Combine(
                destinationFilePath,
                FileName);

            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }

        #endregion

        #region Move Report File

        public static void MoveReportFile()
        {
            string path = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Report");

            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }

            string sourceFolderPath =
                @"C:\MEDICORE\MaxPulse_General\Image";

            string destinationFolderPath = path;

            try
            {
                if (Directory.Exists(sourceFolderPath))
                {
                    string[] imageFiles =
                        Directory.GetFiles(
                            sourceFolderPath, "*.jpg");

                    foreach (string imageFile in imageFiles)
                    {
                        string fileName =
                            Path.GetFileName(imageFile);

                        string destinationFilePath =
                            Path.Combine(
                                destinationFolderPath,
                                fileName);

                        File.Move(
                            imageFile,
                            destinationFilePath);
                    }
                }
            }
            catch (Exception)
            {
                throw;
            }
        }

        #endregion
    }
}
