
using SzkolaJezykowa.Data;

namespace SzkolaJezykowa
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            DatabaseInitializer.Initialize();

            Application.Run(new Form1());
        }
    }
}
