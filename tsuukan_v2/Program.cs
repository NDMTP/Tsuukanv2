using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using tsuukan_v2.Form;
using tsuukan_v2.Forms;

namespace tsuukan_v2
{
    internal static class Program
    {
        /// <summary>
        /// アプリケーションのメイン エントリ ポイントです。
        /// </summary>
        [STAThread]
        static void Main()
        {
            XmlMessageLib.SetXmlMessage();
            SQLServer.Instance.UpdateConnectionString(clsCommon.ConnectionString());

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new frmCalendar());
        }
    }
}
