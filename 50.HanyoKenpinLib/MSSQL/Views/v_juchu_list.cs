using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace HanyoKenpinLib.MSSQL.View.OBJ
{
    public class v_juchu_list : dbBase<v_juchu_list>
    {

        //指示No
        public Int64 jch_shiji_no;
        //受注No
        public string jch_juchu_no ;
        //作成日
        public DateTime jch_create_date ;
        //ファイル種別
        public int jch_file_type ;
        //読取順
        public int jch_read_order ;
        //連番位置From
        public int jch_ren_pos_from ;
        //連番桁数
        public int jch_ren_count ;
        //得意先名
        public string jch_tokuisaki_nm ;
        //商品名
        public string jch_shohin_nm ;
        //納期
        public DateTime? jch_noki_date ;
        //数量
        public int? jch_suryo ;
        //種類
        public string jch_shurui ;
        //カーボンの色
        public string jch_carbon_color ;
        //方式
        public string jch_system ;
        //ウェイト
        public string jch_weight ;
        //書体
        public string jch_font ;
        //完了区分
        public int? jch_kanryo_kb ;
        //更新方法
        public int? jch_update_kb ;
        // 削除
        public DateTime? jch_delete_datetime;
        // 削除
        public string jch_delete_tanto_code;
        //検品件数
        public int? headercount ;
        //検品完了数
        public int kanryocount ;
        //ファイル種別 名称
        public string file_type_name ;
        //指示No.QRコード値
        public string read_qr_code;

        public v_juchu_list(){
             Init(null);
        }

        public v_juchu_list(DataRow row)
        {
            Init(row);
        }
        public v_juchu_list(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "jch_shiji_no" });
            setFields(row);
        }
    }
}
namespace HanyoKenpinLib.MSSQL.View
{
    public static class v_juchu_list
    {
        public static OBJ.v_juchu_list SelectByKey(long shiji_no) => new OBJ.v_juchu_list().SELECT(shiji_no);

    }
}
