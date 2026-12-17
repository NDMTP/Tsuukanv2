using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace HanyoKenpinLib.MSSQL.MST.OBJ
{
    public class mst_template_field : dbBase<mst_template_field>
    {
        public int tef_template_no;
        public int tef_sort;
        public string tef_field_name;
        public string tef_disp_name;
        public int tef_column_width;

        public mst_template_field(){
             Init(null);
        }

        public mst_template_field(DataRow row)
        {
            Init(row);
        }
        public mst_template_field(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "tef_template_no" });
            setFields(row);
        }
    }
}
namespace HanyoKenpinLib.MSSQL.MST
{
    public class mst_template_field
    {
        public static OBJ.mst_template_field SelectByKey(int tef_template_no ) => new OBJ.mst_template_field().SELECT(tef_template_no);
        public static List<OBJ.mst_template_field> SELECT_ALL( ) => new OBJ.mst_template_field().SELECT_ALL(order:"tef_sort");

    }
}
