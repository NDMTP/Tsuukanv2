using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBLib.MSSQL;
using SmtLib;
using SmtLib.DataBaseObjects;
using System.Data;
using System.Security.Principal;
using static SmtLib.FormatMessage;

namespace tsuukan_v2.MSSQL.DAT.OBJ
{
    public class dat_saisun_shukei : dbBase<dat_saisun_shukei>
    {
        public string sss_no;
        public string sss_kbn;
        public string sss_recvDate;
        public string sss_fileName;
        public string sss_kekka;
        public string sss_dateShubetsu;
        public string sss_size;
        public string sss_kensu;
        public string sss_tenso;

        public dat_saisun_shukei() { Init(null); }

        public dat_saisun_shukei(DataRow row)
        {
            Init(row);
        }
        public dat_saisun_shukei(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setFields(row);
        }
    }
}
namespace tsuukan_v2.MSSQL.DAT
{

}
