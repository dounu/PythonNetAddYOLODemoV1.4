using PythonNetAddYOLODemo.Python;
using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PythonNetAddYOLODemo
{
    internal static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            CancellationTokenSource _cts;
            Task _detectionTask;
            try
            {
                Application.Run(new YOLODetectorForm());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"程序崩溃: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            
        }
    }
}
