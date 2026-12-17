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
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskBand;
using CtrlLib.MyControls;

namespace HanyoKenpinLib.Classes
{

    public class clsKenpinList:clsHanyoBase{


        public List<GridColumnInfo> GridColumns;

        /// <summary> </summary>
        public clsKenpinList(string _program_id, long _shiji_no) : base(_program_id, _shiji_no) { }

        /// <summary> </summary>
        public List<GridColumnInfo> SetDataGridColumn()
        {
            GetMappingData();
            GridColumns = new List<GridColumnInfo>();

            if (mappings != null) { 

                foreach(var map in mappings){

                    GridColumns.Add(new GridColumnInfo(map.tef_field_name, map.imf_header_name, map.tef_column_width));

                }

             }

            GridColumns.Add(new GridColumnInfo("kpn_kenpin_datetime", "検品日時", 250){ CellStyle = GridColumnInfo.CellStyle_Center("yyyy/MM/dd HH:mm:ss") });
            GridColumns.Add(new GridColumnInfo("kpn_kenpin_tanto_code", "検品担当", 150));
            GridColumns.Add(new GridColumnInfo("kpn_renban", "連番", 0));
         
        
            return GridColumns;
        } 
        
        public DataTable GetListData(bool all = false){ 

            //データ取得
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            
            sql.AppendLine("SELECT ");

            var v = new List<string>();
            foreach(var g in GridColumns){  v.Add(g.ColunmName);  }

            sql.AppendLine(string.Join(" , ", v.ToArray()));
           
            sql.AppendLine("  ,kpn_kenpin_datetime    , kpn_kenpin_tanto_code ");
            sql.AppendLine("FROM ");
            sql.AppendLine("  trn_kenpin  ");
            sql.AppendLine("    LEFT JOIN trn_kenpin_add On kpn_shiji_no = kea_shiji_no and kpn_renban = kea_renban   ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  kpn_shiji_no = @kpn_shiji_no ");
            sql.AppendLine(" AND kpn_delete_datetime is null ");
            if(!all){ 
                sql.AppendLine(" AND kpn_kenpin_datetime is null ");
            }
            sql.AppendLine("ORDER BY ");
            sql.AppendLine("    kpn_renban ");
            
            prm.Add(new SqlParameter("@kpn_shiji_no", shiji_no));
            
            return SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());

          
        }
    
    }
}
