using HanyoKenpinLib.MSSQL.DAT;
using OBJ=HanyoKenpinLib.MSSQL.DAT.OBJ;
using HanyoKenpinLib.MSSQL.MST;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Text;
using CsvHelper;
using System.Configuration;
using CsvHelper.Configuration;
using DocumentFormat.OpenXml.Wordprocessing;
using UtfUnknown;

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


    internal class Base_Filed
    {
        public string kpn_read1_value      {get;set;}
        public string kpn_read1_code_type  {get;set;}
        public string kpn_read1_display    {get;set;}
        public string kpn_read2_value      {get;set;}
        public string kpn_read2_code_type  {get;set;}
        public string kpn_read2_display    {get;set;}
        public string kpn_read3_value      {get;set;}
        public string kpn_read3_code_type  {get;set;}
        public string kpn_read3_display    {get;set;}
        public string kea_value01          {get;set;}
        public string kea_value02          {get;set;}
        public string kea_value03          {get;set;}
        public string kea_value04          {get;set;}
        public string kea_value05          {get;set;}
        public string kea_value06          {get;set;}
        public string kea_value07          {get;set;}
        public string kea_value08          {get;set;}
        public string kea_value09          {get;set;}
        public string kea_value10          {get;set;}
        public string kea_value11          {get;set;}
        public string kea_value12          {get;set;}
        public string kea_value13          {get;set;}
        public string kea_value14          {get;set;}
        public string kea_value15          {get;set;}
        public string kea_value16          {get;set;}
        public string kea_value17          {get;set;}
        public string kea_value18          {get;set;}
        public string kea_value19          {get;set;}
        public string kea_value20          {get;set;}
        public string kpn_sort      {get;set;}
                                        
       
        public Base_Filed(List<MappingColumn> mps ,string[] imp){ 
        
            foreach (MappingColumn mp in mps)
            {
                var f = GetType().GetProperties().Where(e => e.Name == mp.tef_field_name).ToList();
                if( f != null && f.Count != 0){ 
                    f[0].SetValue(this, imp[mp.imf_column_no]);
                }
            }

            if(ClsCheck.IsNull(kpn_read1_display)){ kpn_read1_display = kpn_read1_value; }
            if(ClsCheck.IsNull(kpn_read2_display)){ kpn_read2_display = kpn_read2_value; }
            if(ClsCheck.IsNull(kpn_read3_display)){ kpn_read3_display = kpn_read3_value; }
    
        }
    }

  


    public class clsImport:clsHanyoBase{

        public int read_count;

        public int max_one_read_count = 999999;

        
        private List<Base_Filed> importList;
       
        /// <summary> </summary>
        public clsImport(string _program_id, long _shiji_no) : base(_program_id, _shiji_no) { }

        
        public int Execute( string file_path ,bool impadd ,bool header ,string kbn){

            try{ 
            
                return_message = "";
                SysDate = SQLServer.Instance.GetSysDate();

                var mei = mst_meisho.SelectByKey("file_type", file_type.ToString());
                if (mei != null) { max_one_read_count = mei.mei_num1; }

                read_count = 0;

                GetMappingData();
                if (mappings.Count == 0) {
                    return_message = "取り込み設定ができていません。";
                    return -1;
                }

                importList = new List<Base_Filed>();

                 var de = kbn == "1" ? "," : "\t";

                var config = new CsvConfiguration(CultureInfo.InvariantCulture) {
                    HasHeaderRecord = header,
                    Delimiter = de,
                    
                }; 

                using (var reader = new StreamReader(file_path, ClsFile.GetFileEncoding(file_path))) {
                    using (var csv = new CsvReader(reader, config)) {
                        while (csv.Read()) {
                            var columns = csv.GetRecord<dynamic>() as IDictionary<string, object>;

                            read_count++;
                            string[] vals = new string[columns.Values.Count];
                            columns.Values.CopyTo(vals, 0);
                
                            importList.Add(new Base_Filed(mappings, vals));
                
                            //必須等の入力チェック
                
                        } 
                    }
                }

                //各検品数の最大チェック
                var imp = importList.GroupBy(e => e.kpn_read1_value) .Select(group => new
                {
                    value = group.Key,
                    Count = group.Count() // 各グループの件数を取得
                }).OrderByDescending(e => e.Count);

                foreach (var result in imp) {
                    if(result.Count > max_one_read_count){ 
                        //error
                    }
                    //Console.WriteLine($"{result.value}: {result.Count}");
                }

                //その他チェック処理（重複等）
                if(impadd){
                    //追加の場合はDBと存在チェック

                }else{ 
                    //追加じゃない場合は検品してるかチェック
                }

                SQLServer.Instance.BeginTransaction();

                //追加取り込みじゃない場合削除処理
                if(!impadd){
                    var ke = trn_kenpin.DeleteShiji(shiji_no);
                    var ka = trn_kenpin_add.DeleteShiji(shiji_no);
                }

                int ren = trn_kenpin.GetMaxRenban(shiji_no);
                foreach(var bf in importList){
                    ren++;
                    var ke = new OBJ.trn_kenpin(program_id, SysDate) {
                        kpn_shiji_no = shiji_no,
                        kpn_renban = ren,
                        kpn_sort = ClsConvert.ToInteger(bf.kpn_sort),
                        kpn_read1_value = bf.kpn_read1_value,
                        kpn_read1_code_type = bf.kpn_read1_code_type,
                        kpn_read1_display = bf.kpn_read1_display,
                        kpn_read2_value = bf.kpn_read2_value,
                        kpn_read2_code_type = bf.kpn_read2_code_type,
                        kpn_read2_display = bf.kpn_read2_display,
                        kpn_read3_value = bf.kpn_read3_value,
                        kpn_read3_code_type = bf.kpn_read3_code_type,
                        kpn_read3_display = bf.kpn_read3_display,

                    };
                    ke.INSERT();

                    var ka = new OBJ.trn_kenpin_add(program_id, SysDate) {
                        kea_shiji_no = shiji_no,
                        kea_renban = ren,

                        kea_value01 = bf.kea_value01,
                        kea_value02 = bf.kea_value02,
                        kea_value03 = bf.kea_value03,
                        kea_value04 = bf.kea_value04,
                        kea_value05 = bf.kea_value05,
                        kea_value06 = bf.kea_value06,
                        kea_value07 = bf.kea_value07,
                        kea_value08 = bf.kea_value08,
                        kea_value09 = bf.kea_value09,
                        kea_value10 = bf.kea_value10,
                        kea_value11 = bf.kea_value11,
                        kea_value12 = bf.kea_value12,
                        kea_value13 = bf.kea_value13,
                        kea_value14 = bf.kea_value14,
                        kea_value15 = bf.kea_value15,
                        kea_value16 = bf.kea_value16,
                        kea_value17 = bf.kea_value17,
                        kea_value18 = bf.kea_value18,
                        kea_value19 = bf.kea_value19,
                        kea_value20 = bf.kea_value20,

                    };
                    ka.INSERT();
            
                }
            
                SQLServer.Instance.Commit();

                //read_count--;

                return 0;
        
            }catch(Exception ex){ 
                SQLServer.Instance.Rollback();
                Logs.Set.Error(ex);
                return_message = "取り込みに失敗しました。";
                return -1; 
            }
        
        }

     
    
    }
}
