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
    public class mst_import_field : dbBase<mst_import_field>
    {
        public long imf_shiji_no;
        public int imf_column_no;
        public string imf_header_name;
        public int? imf_template_no;
        public int? imf_column_width;
        public int? imf_sort;
        public mst_import_field(){
             Init(null);
        }

        public mst_import_field(DataRow row)
        {
            Init(row);
        }
        public mst_import_field(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "imf_shiji_no" ,"imf_column_no"});
            setFields(row);
        }
    }
}
namespace HanyoKenpinLib.MSSQL.MST
{
    public class mst_import_field
    {
        public static OBJ.mst_import_field SelectByKey(long imf_shiji_no, int imf_column_no) => new OBJ.mst_import_field().SELECT(imf_shiji_no,imf_column_no);
        public static List<OBJ.mst_import_field> SELECT_ALL( ) => new OBJ.mst_import_field().SELECT_ALL();

        public static int DeleteShiji(long imf_shiji_no)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
           
            query.AppendLine(" Delete From mst_import_field ");
            query.AppendLine(" WHERE imf_shiji_no =  @imf_shiji_no ");
            
            prm.Add(new SqlParameter("@imf_shiji_no", imf_shiji_no));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
            
        }

    }
}
