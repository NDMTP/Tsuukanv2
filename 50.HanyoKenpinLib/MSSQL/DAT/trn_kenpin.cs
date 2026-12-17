using DBLib.MSSQL;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static SmtLib.FormatMessage;

namespace HanyoKenpinLib.MSSQL.DAT.OBJ
{
    public class trn_kenpin : dbBase<trn_kenpin>
    {

        // 1 指示No
        public Int64 kpn_shiji_no;
        // 2 検品連番
        public int kpn_renban;
        // 2 検品順
        public int kpn_sort;
        
        // 3 読取1_値
        public string kpn_read1_value;
        // 4 読取1_バーコード種
        public string kpn_read1_code_type;
        // 5 読取1_表示内容
        public string kpn_read1_display;
        // 6 読取2_値
        public string kpn_read2_value;
        // 7 読取2_バーコード種
        public string kpn_read2_code_type;
        // 8 読取2_表示内容
        public string kpn_read2_display;
        // 9 読取3_値
        public string kpn_read3_value;
        // 10 読取3_バーコード種
        public string kpn_read3_code_type;
        // 11 読取3_表示内容
        public string kpn_read3_display;
        // 12 検品日時
        public DateTime? kpn_kenpin_datetime;
        // 13 検品端末シリアルID
        public string kpn_kenpin_serialno;
        // 14 検品担当者コード
        public string kpn_kenpin_tanto_code;

        // 削除
        public DateTime? kpn_delete_datetime;
        // 削除
        public string kpn_delete_tanto_code;

        public trn_kenpin(){
            Init(null);
        }

        public trn_kenpin(DataRow row)
        {
            Init(row);
        }
        public trn_kenpin(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "kpn_shiji_no", "kpn_renban" });
            setFields(row);
        }
    }
}

namespace HanyoKenpinLib.MSSQL.DAT
{

    public static class trn_kenpin
    {
        public static OBJ.trn_kenpin SelectByKey(long shiji_no, int renban) => new OBJ.trn_kenpin().SELECT(shiji_no, renban);

        public static int UpdateAllKenpin(long kpn_shiji_no,string value1)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
       
            query.AppendLine(" Update trn_kenpin ");
            query.AppendLine("   Set kpn_kenpin_datetime = CURRENT_TIMESTAMP ");
            query.AppendLine("   , kpn_kenpin_serialno = @kpn_kenpin_serialno ");
            query.AppendLine("   , kpn_kenpin_tanto_code = @kpn_kenpin_tanto_code ");
                                 
            query.AppendLine("   , upd_user_id = @upd_user_id ");
            query.AppendLine("   , upd_datetime = CURRENT_TIMESTAMP ");
            query.AppendLine("   , upd_prog_id = @upd_prog_id ");

            query.AppendLine(" WHERE kpn_shiji_no =  @kpn_shiji_no ");
          
            query.AppendLine("   AND kpn_read1_value =  @kpn_read1_value ");
            query.AppendLine("   AND kpn_delete_datetime is null ");
    
            var cn = ClsConvert.Right(SystemInformation.ComputerName,50);
            prm.Add(new SqlParameter("@kpn_kenpin_tanto_code", dbConst.user_code));
            prm.Add(new SqlParameter("@kpn_shiji_no", kpn_shiji_no));
            prm.Add(new SqlParameter("@kpn_read1_value", value1));
            prm.Add(new SqlParameter("@upd_user_id", dbConst.user_code));
            prm.Add(new SqlParameter("@kpn_kenpin_serialno", cn));
            prm.Add(new SqlParameter("@upd_prog_id", ""));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
            
        }
        public static int DeleteShiji(long kpn_shiji_no)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
           
            query.AppendLine(" Delete From trn_kenpin ");
            query.AppendLine(" WHERE kpn_shiji_no =  @kpn_shiji_no ");
            
            prm.Add(new SqlParameter("@kpn_shiji_no", kpn_shiji_no));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
            
        }

         
        public static int GetMaxRenban(long kpn_shiji_no)
        {
            List<SqlParameter> prm = new List<SqlParameter>();
            prm.Add(new SqlParameter("@kpn_shiji_no", kpn_shiji_no));
          
            DataTable dt = SQLServer.Instance.ExecuteTable(" SELECT MAX(kpn_renban) SEQ FROM trn_kenpin WHERE kpn_shiji_no =  @kpn_shiji_no  ",prm.ToArray());

            if (dt is null || dt.Rows.Count == 0)
            {
                return 0;
            }
            else
            {
                return ClsConvert.ToInteger(dt.Rows[0][0].ToString());
            }
        }
    }
}