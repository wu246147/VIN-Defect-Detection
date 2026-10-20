using Licenses;
using SuperDog;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Management;
using System.Threading;
using System.Windows.Forms;

namespace VIN_Defect_Detection
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {

            //if (!DogClass.LookForDog(777))
            //{
            //    MessageBox.Show("未找到许可！");
            //    return;
            //}

            bool AllowMultiple = false;
            if (Reg.IsRegeditExit("AllowMultiple"))
            {
                if (Reg.GetRegistData("AllowMultiple") == "1")
                {
                    AllowMultiple = true;
                }
            }

            bool processExist = false;
            if (!AllowMultiple)
            {
                Process[] processes = Process.GetProcesses();
                Process currentProcess = Process.GetCurrentProcess();
                foreach (Process p in processes)
                {
                    if (p.ProcessName == currentProcess.ProcessName && p.Id != currentProcess.Id)
                    {
                        processExist = true;
                    }
                }
            }

            if (processExist)
            {
                Application.Exit();
                MessageBox.Show("软件已设置禁止多开！", "重复", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                LicenseKey key = new LicenseKey();
                if (key.IsTrue())
                {
                    Application.Run(new mainForm());
                }
            }
        }
    }
}
