using DBLib.MSSQL;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static SmtLib.FormatMessage;

namespace HanyoKenpinLib.MSSQL.DAT.OBJ
{
    public class trn_juchu : dbBase<trn_juchu>
    {
        // 1 指示No			
        public Int64 jch_shiji_no;
        // 2 受注No
        public string jch_juchu_no;
        // 3 作成日
        public DateTime jch_create_date;
        // 4 ファイル種別
        public int jch_file_type;
        // 5 読取順
        public int jch_read_order;
        // 6 連番位置From
        public int jch_ren_pos_from;
        // 7 連番桁数
        public int jch_ren_count;
        // 8 得意先名
        public string jch_tokuisaki_nm;
        // 9 商品名
        public string jch_shohin_nm;
        // 10 納期
        public DateTime? jch_noki_date;
        // 11 数量
        public int jch_suryo;
        // 12 種類
        public string jch_shurui;
        // 13 カーボンの色
        public string jch_carbon_color;
        // 14 方式
        public string jch_system;
        // 15 ウェイト
        public string jch_weight;
        // 16 書体
        public string jch_font;
        // 17 完了区分
        public int jch_kanryo_kb;
        // 18 更新方法
        public int jch_update_kb;

        // 削除
        public DateTime? jch_delete_datetime;
        // 削除
        public string jch_delete_tanto_code;

        public trn_juchu(){ Init(null); }

        public trn_juchu(DataRow row)
        {
            Init(row);
        }
        public trn_juchu(string _prog_id, DateTime _sysDate, DataRow row = null,int isIDENTITY =0)
        {
            Init(row,isIDENTITY);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row,int isIDENTITY =0)
        {
            if (isIDENTITY == 0) {
                setKeys(new List<string> { "jch_shiji_no" });
            } else {
                setKeys(new List<string> { "jch_shiji_no" },"jch_shiji_no");
            }
            setFields(row);
        }
    }
}

namespace HanyoKenpinLib.MSSQL.DAT
{

    public class trn_juchu
    {
        public static OBJ.trn_juchu SelectByKey(long jch_shiji_no) => new OBJ.trn_juchu().SELECT(jch_shiji_no);
        public static List<OBJ.trn_juchu> SELECT_ALL( ) => new OBJ.trn_juchu().SELECT_ALL();

        public static int isIDENTITY(){

            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
       
            sql.AppendLine("SELECT ");
            sql.AppendLine("  SCHEMA_NAME(t1.schema_id) AS schemaName ");
            sql.AppendLine(" ,t1.name AS tableName ");
            sql.AppendLine(" ,t2.name AS columnName ");
            sql.AppendLine(" ,t2.is_identity ");
            sql.AppendLine("FROM ");
            sql.AppendLine("  sys.tables t1 ");
            sql.AppendLine("INNER JOIN ");
            sql.AppendLine("  sys.columns t2 ");
            sql.AppendLine("  ON t1.object_id = t2.object_id ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  t2.is_identity = 1 ");
            sql.AppendLine("  AND t1.name = 'trn_juchu' ");
            sql.AppendLine("  AND t2.name = 'jch_shiji_no' ");
            sql.AppendLine(" ");
            sql.AppendLine("; ");

            DataTable dt = SQLServer.Instance.ExecuteTable(sql.ToString());

            if (dt is null ) {
                return 0;
            } else {
                return dt.Rows.Count;
            }

        }
    }
}