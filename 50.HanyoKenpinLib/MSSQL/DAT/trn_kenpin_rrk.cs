using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HanyoKenpinLib.MSSQL.DAT.OBJ
{
    public class trn_kenpin_rrk : dbBase<trn_kenpin_rrk>
    {
        // 1 履歴連番
        public Int64 kpr_seq_no;
        // 2 指示No
        public Int64 kpr_shiji_no;
        // 3 値1
        public string kpr_value1;
        // 4 値2
        public string kpr_value2;
        // 5 値3
        public string kpr_value3;
        // 6 検品区分
        public int kpr_kenpin_kb;
        // 7 読取値
        public string kpr_read_value;
        // 8 バーコード種別
        public string kpr_read_code_type;
        // 9 結果
        public int kpr_result;
        // 10 メッセージ
        public string kpr_message;
        // 11 検品日時
        public DateTime? kpr_kenpin_date;
        // 12 検品端末シリアルID
        public string kpr_kenpin_serialno;
        // 13 検品担当者コード
        public string kpr_kenpin_tanto_code;


        public trn_kenpin_rrk(){ Init(null); }

        public trn_kenpin_rrk(DataRow row )
        {
            Init(row);
        }
        public trn_kenpin_rrk(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "kpr_seq_no" }, "kpr_seq_no");
            setFields(row);
        }
    }
}
namespace HanyoKenpinLib.MSSQL.DAT
{
    public static class trn_kenpin_rrk
    {

    }
}
