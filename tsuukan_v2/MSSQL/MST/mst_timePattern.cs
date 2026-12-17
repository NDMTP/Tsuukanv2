using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace tsuukan_v2.MSSQL.MST.OBJ
{
    public class mst_timePattern : dbBase<mst_timePattern>
    {

        public string tpt_ID;
        public string tpt_time1;
        public string tpt_time2;
        public string tpt_time3;
        public string tpt_time4;
        public string tpt_time5;
        public string tpt_biko;

        public mst_timePattern()
        {
            Init(null);
        }

        public mst_timePattern(DataRow row)
        {
            Init(row);
        }
        public mst_timePattern(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "tpt_ID" });
            setFields(row);
        }
    }
}

namespace tsuukan_v2.MSSQL.MST
{
    public class mst_timePattern
    {

        public static OBJ.mst_timePattern SelectByKey(string tpt_ID) => new OBJ.mst_timePattern().SELECT(tpt_ID);
        public static List<OBJ.mst_timePattern> SELECT_ALL() => new OBJ.mst_timePattern().SELECT_ALL();
      
    }
}