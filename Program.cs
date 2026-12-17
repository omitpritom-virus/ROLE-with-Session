namespace Assignment
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Start with "--demo" (the "Injection Demo" profile in Visual Studio)
            // to run the SQL injection demo instead of the real application.
            
                Application.Run(new Form1());
        }
    }
}
