using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HanyoKenpinLib.Classes
{

    public class Const{ 
        /// <summary> </summary>
        public enum File_Type{ 
                nayose = 1
                ,konpo = 3
                ,list = 4
        }
        /// <summary> </summary>
        public enum Read_Order{ 
                read = 1
                ,none = 0
        }
        /// <summary> 読み取り後の更新が全件終わったときか1行ごとか</summary>
        public enum Update_Kb{ 
                all = 1
                ,piece = 0
        }
        /// <summary> </summary>
        public enum Mode {
            none
           ,oya
 
        }
    
    }

       /// <summary> </summary>
    public class MappingColumn{ 

        public int imf_column_no   {get;set;}
        public string imf_header_name {get;set;}
        public int imf_template_no {get;set;}
        public string tef_field_name  {get;set;}
        public string tef_disp_name  {get;set;}
        public int  tef_column_width {get;set;}
        public MappingColumn(DataRow row){ 
        
            foreach (var field in GetType().GetProperties())
            {
                if (row.Table.Columns.Contains(field.Name))
                {
                    field.SetValue(this, row[field.Name] == DBNull.Value ? null : row[field.Name]);
                }
            }
            
        }

    }

    public class clsHanyoBase
    {
      
        public long shiji_no { get;set; }
        /// <summary> </summary>
        public Const.File_Type file_type{ get;set; }
        /// <summary> </summary>
        public Const.Read_Order read_order{ get;set; }
        /// <summary> </summary>
        public Const.Update_Kb update_kb{ get;set; }

        /// <summary> </summary>
        public int kanryo_kb { get; set; }

        /// <summary> </summary>
        public string return_message;

        public DateTime SysDate ;
        public string user_code ;
        public string program_id ;

      
        public List<MappingColumn> mappings;

        public MSSQL.View.OBJ.v_juchu_list v_Juchu_List;

        public clsHanyoBase(string _program_id,long _shiji_no){

            shiji_no = _shiji_no;
            program_id = _program_id;
            GetJuchuData();
        }

        public void GetJuchuData(){ 
        
           v_Juchu_List = MSSQL.View.v_juchu_list.SelectByKey(shiji_no);
            
            if(v_Juchu_List is null){
                return_message = "受注データの取得に失敗しました。";
                return; 
            }

            file_type = (Const.File_Type)v_Juchu_List.jch_file_type;
            read_order = (Const.Read_Order)v_Juchu_List.jch_read_order;
            update_kb = (Const.Update_Kb)v_Juchu_List.jch_update_kb;
            kanryo_kb = (int)v_Juchu_List.jch_kanryo_kb;

        }

        public void GetMappingData(){ 

            mappings = new List<MappingColumn>();
            //データ取得
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            
            sql.AppendLine("SELECT ");
            sql.AppendLine("   imf_column_no    , imf_header_name    , imf_template_no    , tef_field_name ,tef_disp_name ,tef_column_width");
            sql.AppendLine("FROM ");
            sql.AppendLine("  mst_import_field  ");
            sql.AppendLine("    INNER JOIN mst_template_field ON tef_template_no = imf_template_no  ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  imf_shiji_no = @imf_shiji_no ");
            sql.AppendLine("ORDER BY ");
            sql.AppendLine("    imf_sort ,imf_column_no ");
            
            prm.Add(new SqlParameter("@imf_shiji_no", shiji_no));
            
            DataTable dt = SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());

            if(dt != null && dt.Rows.Count != 0 ) {
              
                foreach(DataRow dr in dt.Rows) {
                    mappings.Add(new MappingColumn(dr));
                }
              
            }
        
        }
    }
}
