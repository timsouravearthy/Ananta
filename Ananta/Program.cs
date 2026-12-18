namespace Ananta
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            //Application.Run(new frmOpenReportFile("https://embananta.goldenbuzz.in/uploads/Report/HRV_Test%20_202407031658.jpg"));
            Application.Run(new frmLogin());
            //Application.Run(new MDIParentDashboard());
        }
    }
}