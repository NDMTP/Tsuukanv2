using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Principal;
using System.Threading.Tasks;

namespace tsuukan_v2.MSSQL.MST.OBJ
{
    public class mst_tanto : dbBase<mst_tanto>
    {
        public string tnt_dayOfWeek;
        public string tnt_youbi;
        public string tnt_tanto1;
        public string tnt_tanto2;
        public string tnt_mp3;
        public string tnt_biko;

        public mst_tanto()
        {
            Init(null);
        }

        public mst_tanto(DataRow row)
        {
            Init(row);
        }
        public mst_tanto(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "tnt_dayOfWeek" });
            setFields(row);
        }
    }
    
}

namespace tsuukan_v2.MSSQL.MST
{
    public class mst_tanto
    {
        public static OBJ.mst_tanto SelectByKey(string tnt_dayOfWeek) => new OBJ.mst_tanto().SELECT(tnt_dayOfWeek);
        public static List<OBJ.mst_tanto> SELECT_ALL() => new OBJ.mst_tanto().SELECT_ALL();

        // 取得：今日の担当者情報

    }
}
