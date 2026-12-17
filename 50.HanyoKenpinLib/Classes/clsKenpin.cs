using CtrlLib.MyControls;
using DBLib.MSSQL;
using DocumentFormat.OpenXml.Presentation;
using HanyoKenpinLib.MSSQL.DAT;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HanyoKenpinLib.Classes
{
    /// <summary> </summary>
    public class clsKenpin :clsHanyoBase
    {
        /// <summary> </summary>
        public Const.Mode mode { get; set; }
        
        /// <summary> </summary>
        public string read1_value;
        /// <summary> </summary>
        public string read1_disp;

        /// <summary> </summary>
        public List<GridColumn> columns { get; set; }

       
        /// <summary>
        /// 進捗の分母分子
        /// </summary>
        public string shinchoku{ 
            get{
                return kanryosu.ToString("#,##0").PadLeft(6,' ') +" / "+ columns.Count.ToString("#,##0").PadLeft(6,' ');          
            } 
        }
        /// <summary> </summary>
        private int kanryosu{
            get{ 
                 var ret = 0;
                switch(file_type){ 
                    case Const.File_Type.nayose:
                    case Const.File_Type.list:
                        columns.Where(e => e.kekka2_h == 1).ToList().ForEach(e => ret++);
                        break;
                    case Const.File_Type.konpo:
                        columns.Where(e => e.kekka2_h == 1 && e.kekka3_h == 1).ToList().ForEach(e => ret++);
                        break;
                }
                return ret;
            }
        }




        /// <summary> </summary>
        public clsKenpin(string _program_id, long _shiji_no) : base(_program_id, _shiji_no) { }

        /// <summary> </summary>
        public List<GridColumnInfo> SetDataGridColumn()
        {

            bool visi = false;
            if(file_type == Const.File_Type.konpo){ visi = true; }

            return new List<GridColumnInfo>()
            {
                new GridColumnInfo("kpn_read2_value", "読取値", 200) ,
                new GridColumnInfo("kpn_read2_display", "表示値", 250) ,
                new GridColumnInfo("kekka2", "結果",  100){ CellStyle = GridColumnInfo.CellStyle_Center() },
                new GridColumnInfo("kekka2_h", "結果_非表示",  0),

                new GridColumnInfo("kpn_read3_value", "読取値", 200){ IsVisible = visi } ,
                new GridColumnInfo("kpn_read3_display", "表示値", 250){ IsVisible = visi } ,
                new GridColumnInfo("kekka3", "結果",  100){ CellStyle = GridColumnInfo.CellStyle_Center() ,IsVisible = visi },
                new GridColumnInfo("kekka3_h", "結果_非表示",  0),         
                new GridColumnInfo("kpn_renban", "連番",  0),
              
            };
        } 

        public void Init(){ 
        
            mode = Const.Mode.none;
            columns = new List<GridColumn>();
            read1_value = "";
            read1_disp = "";
            return_message = "";
        }

        /// <summary> </summary>
        public List<GridColumn> SetData(string value ){

            kanryo_kb = 0;
            return_message = "";
            SysDate = SQLServer.Instance.GetSysDate();
            var ret = -1;
            switch(mode){ 
                //初期モードは親の番号が読み取られる
                case Const.Mode.none:
                    ret = GetData(value);
                    if(ret == 0){
                        Sound(true);
                        mode = Const.Mode.oya; 
                    }else{ 
                        Sound(false);
                    }
                    break;

                //親が読み取られた後は区分によって分岐させる
                case Const.Mode.oya:
                    if(file_type == Const.File_Type.konpo){
                        ret = Check_Konpo(value);
                    }else{ 
                        ret = Check_Nayose(value);
                    }

                    //全完了チェック
                    if(ret == 0 ){
                        Sound(true);
                        if( kanryosu == columns.Count){ 
                            if(update_kb == Const.Update_Kb.all){ trn_kenpin.UpdateAllKenpin(shiji_no, read1_value); }
                            Init();
                            kanryo_kb = 1;
                        }
                    }else{ 
                        Sound(false);
                    }

                    break;


            }
        
            return columns;
        }
        private void Sound(bool success){

            var file = IniSetting.Kenpin_SuccessSoundFile();
            if(!success){ file = IniSetting.Kenpin_ErrorSoundFile(); }

            if(ClsFile.IsExist(file)){
                using (var p = new System.Media.SoundPlayer(file)){ 
                    p.Play();
                }
            }
        }


        private int Check_Nayose(string value ){

            int ret = -1;
            GridColumn col = null;           
            var c2 = columns.Where(e => e.kpn_read2_value == value).ToList();

            if(c2 != null && c2.Count != 0 ){ col = c2[0]; }
            if(col is null){ 
                return_message = "検品対象外です。"; 
                InsertKenpinRrk(value, col);
                return ret;
            }

            if(col.kekka2_h == 1){
                return_message = "検品済みです。"; 
                InsertKenpinRrk(value, col);
                return ret;
            }

            if(read_order == Const.Read_Order.read ){ 
                //一覧の表示を並び替えていない場合を考慮して未検品の先頭か判断
                var order = columns.Where(e => e.kekka2_h == 0).ToList();
                if(order[0].kpn_read2_value != col.kpn_read2_value){ 
                    return_message = "検品順が間違っています。"; 
                    InsertKenpinRrk(value, col);
                    return ret;
                }
                
            }

            columns[columns.IndexOf(col)].kekka2_h = 1;
            columns[columns.IndexOf(col)].kekka2 = "◯";

            if(file_type ==Const.File_Type.list ) { ListExtension.ChangeOrder(columns, columns.IndexOf(col), columns.Count - 1); }
            if(update_kb == Const.Update_Kb.piece){ UpdateKenpin(col); }
            InsertKenpinRrk(value, col);
            return 0;
        }

        private int Check_Konpo(string value ){

            int ret = -1;

            GridColumn col = null;
            var c2 = columns.Where(e => e.kpn_read2_value == value).ToList();
            var c3 = columns.Where(e => e.kpn_read3_value == value).ToList();
            
            if(c2 != null && c2.Count != 0){ col = c2[0]; }
            if(c3 != null && c3.Count != 0){ col = c3[0]; }
            if (col == null){ 
                return_message = "検品対象外です。";
                InsertKenpinRrk(value, col);
                return ret;
            }

            if((col.kekka2_h == 1 && col.kpn_read2_value == value) ||
               (col.kekka3_h == 1 && col.kpn_read3_value == value)){
                return_message = "検品済みです。"; 
                InsertKenpinRrk(value, col);
                return ret;
            }

            if(read_order == Const.Read_Order.read ){

                c2 = columns.Where(e => e.kekka2_h == 0).ToList();
                c3 = columns.Where(e => e.kekka3_h == 0).ToList();
                if(!((c2 != null && c2.Count != 0 && c2[0].kpn_read2_value == value) || 
                   (c3 != null && c3.Count != 0 && c3[0].kpn_read3_value == value))){ 
                    return_message = "検品順が間違っています。"; 
                    InsertKenpinRrk(value, col);
                    return ret;
                }

                
            }
            if(col.kpn_read2_value == value){ 
                //2を読み取り後に3を読み取らずにもっかい2を読み取った場合エラー
                c2 = columns.Where(e => e.kekka2_h == 1 && e.kekka3_h == 0).ToList();
                if(c2 != null && c2.Count != 0){ 
                    return_message = "検品順が間違っています。"; 
                    InsertKenpinRrk(value, col);
                    return ret;
                }

            }else{ 
               
                if(col.kekka2_h == 0){ 
                    return_message = "検品順が間違っています。"; 
                    InsertKenpinRrk(value, col);
                    return ret;
                }

            }
            


            if( col.kpn_read2_value == value){
                columns[columns.IndexOf(col)].kekka2_h = 1;
                columns[columns.IndexOf(col)].kekka2 = "◯";
            }
            if( col.kpn_read3_value == value){
                columns[columns.IndexOf(col)].kekka3_h = 1;
                columns[columns.IndexOf(col)].kekka3 = "◯";
            }
            if(col.kekka2_h == 1 && col.kekka3_h == 1 ){ 
                if(file_type ==Const.File_Type.list ) { ListExtension.ChangeOrder(columns, columns.IndexOf(col), columns.Count - 1); }
                if(update_kb == Const.Update_Kb.piece){ UpdateKenpin(col); }
            }
            
            InsertKenpinRrk(value, col);
            return 0;

        }


        private int GetData(string value)
        {
            columns = new List<GridColumn>();
            //データ取得
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            
            sql.AppendLine(" SELECT ");
            sql.AppendLine("   kpn_renban,kpn_read1_value ,kpn_read1_display  ");
            sql.AppendLine("   ,kpn_read2_value ,kpn_read2_display  ");
            sql.AppendLine("   ,case when kpn_kenpin_datetime is null then '' else '◯' end kekka2   ");
            sql.AppendLine("   ,case when kpn_kenpin_datetime is null then 0 else 1 end  kekka2_h  ");
            sql.AppendLine("   ,kpn_read3_value ,kpn_read3_display  ");
            sql.AppendLine("   ,case when kpn_kenpin_datetime is null then '' else '◯' end kekka3   ");
            sql.AppendLine("   ,case when kpn_kenpin_datetime is null then 0 else 1 end  kekka3_h  ");
            sql.AppendLine("   ,kpn_kenpin_datetime ");
            sql.AppendLine(" FROM ");
            sql.AppendLine("    trn_kenpin  ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  1 = 1 ");
            sql.AppendLine("  AND kpn_delete_datetime is null ");
          
           
            var strWhere = new List<string>();

            // 検索条件パラメータの追加
            strWhere.Add("   kpn_shiji_no= @kpn_shiji_no ");
            prm.Add(new SqlParameter("@kpn_shiji_no", shiji_no));
           
            strWhere.Add("   kpn_read1_value= @kpn_read1_value ");
            prm.Add(new SqlParameter("@kpn_read1_value", value));
           
            
            if(strWhere.Count() > 0) { sql.Append(" AND "); }
            sql.AppendLine(string.Join(" AND ", strWhere.ToArray()));

            sql.AppendLine("ORDER BY ");
            if(file_type == Const.File_Type.list){ 
                sql.AppendLine("   case when kpn_kenpin_datetime is null then 0 else 1 end,kpn_sort, kpn_renban ");
            }else{ 
                sql.AppendLine("                                                           kpn_sort, kpn_renban ");
            }
            

            DataTable dt = SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());

            if(dt != null && dt.Rows.Count != 0 ) {
                
                read1_value = dt.Rows[0]["kpn_read1_value"].ToString();
                read1_disp = dt.Rows[0]["kpn_read1_display"].ToString();

                foreach(DataRow dr in dt.Rows) {
                    columns.Add(new GridColumn(dr));
                }
                var c = columns.Where(e => e.kekka2_h == 1).ToList();
                if(c.Count == columns.Count){
                    return_message = "検品済みです。";
                     InsertKenpinRrk(value, null);
                   return 1;
                }

                InsertKenpinRrk(value, null);
                return 0;
            }

            read1_value = "";
            read1_disp = "";
            InsertKenpinRrk(value, null);
            return_message = "該当データが存在しませんでした。";
            return -1;

        }       


        private int UpdateKenpin(GridColumn gc){

            var cn = ClsConvert.Right(SystemInformation.ComputerName,50);

            var kpn = new MSSQL.DAT.OBJ.trn_kenpin(program_id,SysDate) {
                kpn_shiji_no = shiji_no,
                kpn_renban = gc.kpn_renban,
                kpn_kenpin_datetime=SysDate,
                kpn_kenpin_tanto_code =dbConst.user_code,
                kpn_kenpin_serialno = cn,
            };

            return kpn.UPDATE_ValueNotNullOnly();
        }
        private int InsertKenpinRrk(string value,GridColumn gc){

            var kpr = new MSSQL.DAT.OBJ.trn_kenpin_rrk(program_id,SysDate) {
                kpr_shiji_no = shiji_no,
                kpr_value1 = read1_value,
                kpr_value2 = gc == null ? "" : gc.kpn_read2_value,
                kpr_value3 = gc == null ? "" : gc.kpn_read3_value,
                kpr_kenpin_kb = 1,
                kpr_read_value = value,
                kpr_result = return_message == "" ? 1 : 9,
                kpr_message = return_message,
                kpr_kenpin_date=SysDate,
                kpr_kenpin_tanto_code=dbConst.user_code,

            };

            return kpr.INSERT();
        }



    
    }

    /// <summary> </summary>
    public class GridColumn{ 

        public int kpn_renban  {get;set;}
        public string kpn_read2_value  {get;set;}
        public string kpn_read2_display   {get;set;}
        public string kekka2  {get;set;}
        public int kekka2_h   {get;set;}
        public string kpn_read3_value  {get;set;}
        public string kpn_read3_display  {get;set;}
        public string kekka3  {get;set;}
        public int kekka3_h  {get;set;}

        public GridColumn(DataRow row){ 
        
            foreach (var field in GetType().GetProperties())
            {
                if (row.Table.Columns.Contains(field.Name))
                {
                    field.SetValue(this, row[field.Name] == DBNull.Value ? null : row[field.Name]);
                }
            }
            
        }

    }




    public static class ListExtension
    {
        /// <summary>
        /// 指定した位置の要素を指定したインデックス位置に変更します。
        /// </summary>
        public static void ChangeOrder<T>(this List<T> list, int oldIndex, int newIndex)
        {
            if (newIndex > list.Count - 1)
                throw new ArgumentOutOfRangeException(nameof(newIndex));

            if (oldIndex == newIndex) return;

            T item = list[oldIndex];
            list.RemoveAt(oldIndex);

            if (newIndex > list.Count)
            {
                list.Add(item);
            }
            else
            {
                list.Insert(newIndex, item);
            }
        }

        /// <summary>
        /// 指定した条件に一致した最初の要素を指定したインデックス位置へ移動します。
        /// </summary>
        public static void ChangeOrder<T>(this List<T> list, Predicate<T> condition, int newIndex)
        {
            if (newIndex > list.Count - 1)
                throw new ArgumentOutOfRangeException(nameof(newIndex));

            int oldIndex = list.FindIndex(condition);
            ChangeOrder(list, oldIndex, newIndex);
        }
    }

}
