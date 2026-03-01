using System;
using System.Windows.Forms;

namespace CalculatorApp
{
    /// <summary>
    /// Main entry point for the Calculator Application.
    /// Initializes the Windows Forms application and displays the calculator form.
    /// </summary>
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// Configures Windows Forms settings and launches the calculator form.
        /// </summary>
        [STAThread]  // Required for Windows Forms applications - Single Threaded Apartment
        static void Main()
        {
            // Enable visual styles for modern Windows appearance
            Application.EnableVisualStyles();
            // Use GDI+ text rendering for better text quality
            Application.SetCompatibleTextRenderingDefault(false);
            // Create and run the main calculator form
            Application.Run(new CalculatorForm());
        }
    }
}
