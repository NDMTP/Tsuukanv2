using CtrlLib;
using SmtLib;
using System;
using System.Diagnostics;
using System.Windows.Forms;
using SmtLib.DataBaseObjects;
using HanyoKenpinLib.Forms;

namespace HanyoKenpinSystem
{
    public static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {

            HanyoKenpinLib.Logs.Init(HanyoKenpinSystem.Logs.Set);  HanyoKenpinLib.SQLLogs.Init(HanyoKenpinSystem.SQLLogs.Set);
            CtrlLib.Logs.Init(HanyoKenpinSystem.Logs.Set);  CtrlLib.SQLLogs.Init(HanyoKenpinSystem.SQLLogs.Set);
            SmtLib.Logs.Init(HanyoKenpinSystem.Logs.Set);  SmtLib.SQLLogs.Init(HanyoKenpinSystem.SQLLogs.Set);


            var p = Process.GetProcessesByName(Application.ProductName);
            if(p.Length > 1)
            {
                MessageBox.Show("既にクライアントシステムが起動されています。", "物流システム", MessageBoxButtons.OK);
                return;
            }
            Logs.Set.Info("Begin windows application.");
            Logs.Set.Info($"MachineName {Environment.MachineName}, UserName {Environment.UserName}" );
   
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                XmlMessageLib.SetXmlMessage();
                SQLServer.Instance.UpdateConnectionString(clsCommon.ConnectionString());
                var frmMain = new frmJuchuList();
                frmMain.StartPosition = FormStartPosition.CenterScreen;
                Application.Run(frmMain);
            }
            catch(Exception ex)
            {
                ClsMsgBox.ShowMessage("物流システム", "E999", ex);
            }
            finally
            {
                Logs.Set.Info("end windows application.");
            }
        }
    }
}
