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
    public class mst_kanri : dbBase<mst_kanri>
    {
        // 1 区分
        public string kanri_kb;
        // 2  値
        public string kanri_value;
        // 3  備考
        public string biko;
        // 4  作成者ID
        public string cre_user_id;
        // 5  作成日時
        public DateTime cre_datetime;
        // 6  作成プログラムID
        public string cre_prog_id;
        // 7  更新者ID
        public string upd_user_id;
        // 8  更新日時
        public DateTime upd_datetime;
        // 9  更新プログラムID
        public string upd_prog_id;
    }
}
namespace HanyoKenpinLib.MSSQL.MST
{
    public class mst_kanri
    {
    }
}
