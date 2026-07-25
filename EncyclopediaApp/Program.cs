using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;

namespace EncyclopediaApp
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Utilities accessutility = new Utilities();

            try
            {
                if (PriorProcess() != null)
                {
                    MessageBox.Show("Another instance of this application is running.");
                    return;
                }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new EncyclopediaForm());

            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("Program", "Main", ex.ToString());
                MessageBox.Show("Error: " + ex.ToString());
            }

            finally
            {
                accessutility = null;
            }
        }

        #region PriorProcess
        public static Process PriorProcess()
        // Returns a System.Diagnostics.Process pointing to
        // a pre-existing process with the same name as the
        // current one, if any; or null if the current process
        // is unique.
        {
            Utilities accessutility = new Utilities();

            try
            {
                Process curr = Process.GetCurrentProcess();
                Process[] procs = Process.GetProcessesByName(curr.ProcessName);
                foreach (Process p in procs)
                {
                    if ((p.Id != curr.Id) &&
                        (p.MainModule.FileName == curr.MainModule.FileName))
                        return p;
                }
                return null;
            }

            catch (Exception ex)
            {
                accessutility.InsertExceptionRecord("Program", "PriorProcess", ex.ToString());
                return null;
            }

            finally
            {
                accessutility = null;
            }
        }
        #endregion
    }
}
