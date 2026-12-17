using DBLib.MSSQL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tsuukan_v2.MSSQL.MST.OBJ
{
    public class mst_person : dbBase<mst_person>
    {
        public string psn_ID;
        public string psn_name;
        public int psn_score;
        public string psn_biko;

        public mst_person()
        {
            Init(null);
        }

        public mst_person(DataRow row)
        {
            Init(row);
        }
        public mst_person(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "psn_ID" });
            setFields(row);
        }
    }
}
namespace tsuukan_v2.MSSQL.MST
{
    public class mst_person
    {
        public static OBJ.mst_person SelectByKey(string psn_ID) => new OBJ.mst_person().SELECT(psn_ID);
        public static List<OBJ.mst_person> SELECT_ALL() => new OBJ.mst_person().SELECT_ALL();
    }
}
