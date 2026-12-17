using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SmtLib.FormatMessage;

namespace HanyoKenpinLib.MSSQL.DAT.OBJ
{
    public class trn_kenpin_add : dbBase<trn_kenpin_add>
    {
        // 1 指示No
        public Int64 kea_shiji_no;
        // 2 検品連番
        public int kea_renban;

        public string kea_value01;
        public string kea_value02 ;
        public string kea_value03 ;
        public string kea_value04 ;
        public string kea_value05 ;
        public string kea_value06 ;
        public string kea_value07 ;
        public string kea_value08 ;
        public string kea_value09 ;
        public string kea_value10 ;
        public string kea_value11 ;
        public string kea_value12 ;
        public string kea_value13 ;
        public string kea_value14 ;
        public string kea_value15 ;
        public string kea_value16 ;
        public string kea_value17 ;
        public string kea_value18 ;
        public string kea_value19 ;
        public string kea_value20;

        public trn_kenpin_add(){
            Init(null);
        }

        public trn_kenpin_add(DataRow row)
        {
            Init(row);
        }
        public trn_kenpin_add(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "kea_shiji_no", "kea_renban" });
            setFields(row);
        }
    }
}

namespace HanyoKenpinLib.MSSQL.DAT
{

    public static class trn_kenpin_add
    {
        public static int DeleteShiji(long kea_shiji_no)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
           
            query.AppendLine(" Delete From trn_kenpin_add ");
            query.AppendLine(" WHERE kea_shiji_no =  @kea_shiji_no ");
            
            prm.Add(new SqlParameter("@kea_shiji_no", kea_shiji_no));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
            
        }
    }
}