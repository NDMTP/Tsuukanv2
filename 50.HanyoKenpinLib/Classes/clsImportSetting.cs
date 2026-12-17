using HanyoKenpinLib.MSSQL.DAT;

using HanyoKenpinLib.MSSQL.MST;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskBand;
using CsvHelper.Configuration;
using CsvHelper;
using System.Globalization;
using CtrlLib.MyControls;
using DocumentFormat.OpenXml.Spreadsheet;

namespace HanyoKenpinLib.Classes
{
    /*
     * 
     * 必須チェック　は別途（value1,2　パターンで3も）
     * 1検品の最大行数設定は名称マスタのNum1
     * displayがマッピングされてないときはvalueをいれる
     * code_typeは必須じゃなくてもええ
     * 
     */


    public class Left_Field
    {
        public int imf_column_no      {get;set;}
        public string imf_header_name      {get;set;}
        public string field_name  {get;set;}
        public int set_flg    {get;set;}
        public int?  tef_template_no    {get;set;}                        
        public string  tef_disp_name {get;set;}
        public int imf_column_width     {get;set;}
      
        public Left_Field(int col_no, string col_name){ 
        
            imf_column_no = col_no;
            imf_header_name = col_name;
            field_name = "";
            set_flg = 0;
           
        }
    }
    
    /// <summary> </summary>
    public class Right_Field{ 

        public int tef_template_no   {get;set;}
        public string tef_disp_name {get;set;}
        public string tef_field_name  {get;set;}
        public int tef_column_width  {get;set;}

        public Right_Field(DataRow row){ 
        
            foreach (var field in GetType().GetProperties())
            {
                if (row.Table.Columns.Contains(field.Name))
                {
                    field.SetValue(this, row[field.Name] == DBNull.Value ? null : row[field.Name]);
                }
            }
            
        }
        public Right_Field(int no,string disp,string field,int width){

            tef_template_no = no;
            tef_disp_name = disp;
            tef_field_name = field;
            tef_column_width = width;
        }

    }


    public class clsImportSetting:clsHanyoBase{

        public int read_count;

        public int max_one_read_count = 999999;
    
        public List<Left_Field> FieldL;
        public List<Right_Field> FieldR;
       
        /// <summary> </summary>
        public clsImportSetting(string _program_id, long _shiji_no) : base(_program_id, _shiji_no) { }

        /// <summary> </summary>
        public List<GridColumnInfo> SetGridColumnL()
        {
            return new List<GridColumnInfo>() {
                new GridColumnInfo("imf_header_name", "取り込み値", 380) ,
                new GridColumnInfo("tef_disp_name", "マッピング", 300) ,
                new GridColumnInfo("imf_column_no", "列番号", 0) ,
                };
        } 
        /// <summary> </summary>
        public List<GridColumnInfo> SetGridColumnR()
        {
            return new List<GridColumnInfo>() {
                new GridColumnInfo("tef_disp_name", "取り込み値", 300) ,
                new GridColumnInfo("tef_template_no", "列番号", 0) ,
            };
        } 

        public void Init(string file_path,string kbn){
            
            string[] vals = null;

            var de = kbn == "1" ? "," : "\t";
            var config = new CsvConfiguration(CultureInfo.InvariantCulture) {
                HasHeaderRecord = false,
                Delimiter = de,
            }; 

            using (var reader = new StreamReader(file_path, ClsFile.GetFileEncoding(file_path))) {
                using (var csv = new CsvReader(reader, config)) {
                    while (csv.Read()) {
                        var columns = csv.GetRecord<dynamic>() as IDictionary<string, object>;

                        read_count++;
                        vals = new string[columns.Values.Count];
                        columns.Values.CopyTo(vals, 0);
                       
                        break;
                        
                    } 
                }
            }

            GetMappingData();

            FieldL = new List<Left_Field>();
            for (int i = 0; i < vals.Length; i++) {
                var lf = new Left_Field(i, vals[i]);
                var m = mappings.Where(e => e.imf_column_no == lf.imf_column_no).FirstOrDefault();
                if (m != null) {
                    lf.set_flg = 1;
                    lf.tef_template_no = m.imf_template_no;
                    lf.tef_disp_name= m.tef_disp_name;
                    lf.imf_column_width = m.tef_column_width;
                }
                FieldL.Add(lf); 
            }

            FieldR = new List<Right_Field>();
            foreach( var t in mst_template_field.SELECT_ALL()){
                var m = mappings.Where(e => e.imf_template_no == t.tef_template_no).FirstOrDefault();
                if (m == null) {
                    FieldR.Add(new Right_Field(t.tef_template_no, t.tef_disp_name, t.tef_field_name,t.tef_column_width));    
                }
            }
        
        
        }
        
        public int LeftClick(int rowL, int rowR) { 
        
            try{
                return_message = "";

                if(FieldL[rowL].set_flg == 1){
                    var ret = RightClick(rowL);
                    if(ret != 0){ return ret; }
                }
                FieldL[rowL].set_flg = 1;
                FieldL[rowL].tef_template_no =FieldR[rowR].tef_template_no;
                FieldL[rowL].tef_disp_name = FieldR[rowR].tef_disp_name;
                FieldL[rowL].imf_column_width = FieldR[rowR].tef_column_width;
                FieldR.Remove(FieldR[rowR]);

                return 0;
            }catch(Exception e){
                Logs.Set.Error(e);
                return -1;
            }
            

        }
        
        public int RightClick(int rowL) { 
        
            try{
                return_message = "";

                if(FieldL[rowL].set_flg == 0){
                    return 1;
                }

                FieldR.Add(new Right_Field((int)FieldL[rowL].tef_template_no, FieldL[rowL].tef_disp_name, "",FieldL[rowL].imf_column_width));
                FieldL[rowL].set_flg = 0;
                FieldL[rowL].tef_template_no = null;
                FieldL[rowL].tef_disp_name = "" ;


                return 0;
            }catch(Exception e){
                Logs.Set.Error(e);
                return -1;
            }
            

        }

        public int Entry(){ 

            try{
                return_message = "";

                SysDate = SQLServer.Instance.GetSysDate();

                SQLServer.Instance.BeginTransaction();

                var d = mst_import_field.DeleteShiji(shiji_no);
               
                foreach(var l in FieldL){ 

                    if(l.set_flg == 0){ continue; }

                    var imf = new MSSQL.MST.OBJ.mst_import_field(program_id, SysDate) {
                        imf_shiji_no = shiji_no,
                        imf_column_no= l.imf_column_no,
                        imf_header_name= l.imf_header_name,
                        imf_template_no=l.tef_template_no,
                        imf_sort = l.imf_column_no,
                        imf_column_width = l.imf_column_width,
                    };
                    imf.INSERT();

                }

                SQLServer.Instance.Commit();

                return 0;
            }catch(Exception e){
                SQLServer.Instance.Rollback();
                Logs.Set.Error(e);
                return -1;
            }
        }

    
    }
}
