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
    public class mst_meisho : dbBase<mst_meisho>
    {
        // 1 区分
        public string mei_kb ;
        // 2 ソート
        public int mei_sort ;
        // 3 コード
        public string mei_cd ;
        // 4 名称
        public string mei_nm ;
        // 5 備考
        public string mei_biko ;
        // 6 数値1
        public int mei_num1 ;
        // 7 数値2
        public int mei_num2;
        // 8 値1
        public string mei_val1;
        // 9 値2
        public string mei_val2;
        // 10 表示
        public int mei_hyoji_kb;
        // 11 作成者ID
        public string cre_user_id;
        //12 作成日時
        public DateTime? cre_datetime;
        //13 作成プログラムID
        public string cre_prog_id;
        //14 更新者ID
        public string upd_user_id;
        //15 更新日時
        public DateTime? upd_datetime;
        //16 更新プログラムID
        public string upd_prog_id;

        public mst_meisho(){
             Init(null);
        }

        public mst_meisho(DataRow row)
        {
            Init(row);
        }
        public mst_meisho(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "mei_kb","mei_cd" });
            setFields(row);
        }
    }
}
namespace HanyoKenpinLib.MSSQL.MST
{
    public class mst_meisho
    {
         public static OBJ.mst_meisho SelectByKey(string mei_kb,string mei_cd ) => new OBJ.mst_meisho().SELECT(mei_kb,mei_cd);
        public static List<OBJ.mst_meisho> SelectAll() => new OBJ.mst_meisho().SELECT_ALL();

        public static IEnumerable<OBJ.mst_meisho> getMeishoByKbn(string kbn, bool includeHEAD = false)
        {
            StringBuilder query = new StringBuilder();
            query.AppendLine(" SELECT * FROM mst_meisho ");
            query.AppendLine(" WHERE mei_kb = @mei_kb ");
            query.AppendLine("   AND mei_hyoji_kb = 1 ");
            query.AppendLine(" ORDER BY mei_sort ");
           
            List<SqlParameter> param = new List<SqlParameter>();
            param.Add(new SqlParameter("@mei_kb", kbn));
            var dt = SQLServer.Instance.ExecuteTable(query, param);
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    yield return new OBJ.mst_meisho(row);
                }
            }
        }
    }
}
