using CtrlLib;
using SmtLib.DataBaseObjects;
using SmtLib;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using HanyoKenpinLib.Classes;
using HanyoKenpinLib.MSSQL.DAT;
using DBLib.MSSQL;

namespace HanyoKenpinLib.Forms
{
    public partial class frmKenpinList : CtrlLib.MainForm
    {
              

        public long shiji_no { get; set; }

        private HanyoKenpinLib.Classes.clsKenpinList kenpinList;
       

        public frmKenpinList()
        {
            InitializeComponent();
              Initialize("CL03-01", "検品状況照会");
        }

         public override void formLoad(object sender, EventArgs e)
        {
            kenpinList = new clsKenpinList(ProgramID,shiji_no);
          
            InitDataGridView();
            InitFunc();

            checkBox1.Checked = true;
            SetData();
        }

        
        #region Init

         /// <summary>
        /// DataGridView設定(初期化)処理
        /// </summary>
        private void InitDataGridView()
        {
            // カラム設定
            dataGridView1.DataSource = null;
            dataGridView1.DataGridColumns =  kenpinList.SetDataGridColumn();
            dataGridView1.UseRowSelectedDefaultGridStyle(MultiSelect:true);
           
        }

        private void InitFunc()
        {
            ucFunction1.set_FunctionButtonControls(Keys.F12, baseButton1); //業務開始
            //ucFunction1.set_FunctionButtonControls(Keys.F10, btnModoru); //戻る
            var btn3 = "";
            if(IniSetting.Common_IsAdmin() == 1){ btn3 = "削除"; }

            ucFunction1.SetFunctionButtons(
                new FunctionButtons("Excel出力", _enabled: true),
                new FunctionButtons("Csv出力", _enabled: true),
                new FunctionButtons(btn3, _enabled: true),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("戻る", _enabled: true),

                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("検索", _CrLf: false)
            );
        }
        #endregion

        #region Function
        public override void ucFunction1_F1(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F1(e);
            
            try {
                FormProcessStart();
                if (dataGridView1.RowCount > 0)
                {
                    var file_path = xmlPath.GetPath(ProgramID);
                    file_path = ClsDialog.SaveFileDialog(file_path, new string[] { "Excelファイル(*.xlsx)|*.xlsx" });
                    
                    if (file_path == "") { return; }

                    xmlPath.SetPath(ProgramID, file_path);

                    DataTable dt = dataGridView1.DataTable;
                    if (dt == null) return;
                   
                    List<string> list = new List<string>();
                    foreach(var c in dataGridView1.DataGridColumns ){ 
                        if( !c.IsVisible || c.Width == 0){ list.Add(c.HeaderDispName); }
                    }

                    
                    if (list != null)
                    {
                        foreach (string colname in list)
                        {
                            dt.Columns.Remove(colname);
                        }
                    }
                    var lstSheetFormat = new List<clsExport.SheetFormat>() { new clsExport.SheetFormat(dt) };
                    clsExport.Excel(lstSheetFormat, file_path, true);

                }
                
                //var frm = new frmShiwakeMiList();
                //this.Hide();
                //frm.ShowDialog();
            
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
            }
        }
        public override void ucFunction1_F2(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F2(e);
            
            try {
                FormProcessStart();
                if (dataGridView1.RowCount > 0)
                {
                    var file_path = xmlPath.GetPath(ProgramID +"csv");
                    file_path = ClsDialog.SaveFileDialog(file_path, new string[] { "csvファイル(*.csv)|*.csv" });
                    
                    if (file_path == "") { return; }

                    xmlPath.SetPath(ProgramID +"csv", file_path);

                    DataTable dt = dataGridView1.DataTable;
                    if (dt == null) return;
                   
                    List<string> list = new List<string>();
                    foreach(var c in dataGridView1.DataGridColumns ){ 
                        if( !c.IsVisible || c.Width == 0){ list.Add(c.HeaderDispName); }
                    }

                    
                    if (list != null)
                    {
                        foreach (string colname in list)
                        {
                            dt.Columns.Remove(colname);
                        }
                    }
                    clsExport.Text( file_path,clsExport.TextType.CSV,dt);

                }
                
                //var frm = new frmShiwakeMiList();
                //this.Hide();
                //frm.ShowDialog();
            
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
            }
        }
        public override void ucFunction1_F3(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F3(e);
            
            try {
                FormProcessStart();
                if (dataGridView1.SelectedRows.Count > 0)
                {

                    var ret_m = ClsMsgBox.ShowMessage(Text, "Q001", "削除");
                    if(ret_m == DialogResult.No){ return; }

                    SysDate = SQLServer.Instance.GetSysDate();
                    SQLServer.Instance.BeginTransaction();

                    var ret = 0;
                    foreach( DataGridViewRow row in dataGridView1.SelectedRows ){
                        var renban = ClsConvert.ToInteger(row.Cells["kpn_renban"].Value.ToString());
                        var kp = trn_kenpin.SelectByKey(shiji_no, renban);
                        if( kp != null && kp.kpn_kenpin_datetime != null ){
                            ret = -1;
                            break;
                        }
                        kp = new MSSQL.DAT.OBJ.trn_kenpin(ProgramID, SysDate) { 
                            kpn_shiji_no = shiji_no,
                            kpn_renban = renban,
                            kpn_delete_datetime = DateTime.Now,
                            kpn_delete_tanto_code = dbConst.user_code,
                        };
                        kp.UPDATE_ValueNotNullOnly();
                    }

                    switch(ret) {
                        case 0:
                            SQLServer.Instance.Commit();
                            ClsMsgBox.ShowMessage(this.Text, "I999", "削除しました。");
                            SetData();
                            break; 
                        case -1:
                            SQLServer.Instance.Rollback();
                            ClsMsgBox.ShowMessage(this.Text, "E999", "検品済みのデータは削除できません。");
                            break;
                        case -2:
                            break;
                    }
                }
                
                //var frm = new frmShiwakeMiList();
                //this.Hide();
                //frm.ShowDialog();
            
            } catch (Exception ex)  {
                SQLServer.Instance.Rollback();
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
                
            }
        }
        public override void ucFunction1_F10(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F10(e);
            
            try {
                this.Close();
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
            }
        }
        public override void ucFunction1_F12(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F12(e);
            
            try {
                FormProcessStart();
                SetData();
                
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
            }
        }
        #endregion

        #region Methods

        private void SetData()
        {
            InitDataGridView();

            //データ取得
            List<SqlParameter> prm = new List<SqlParameter>();
      
            var strWhere = new List<string>();

            ucLabel5.Text = "";
            kenpinList.GetJuchuData();
            ucLabel5.Text = $"{kenpinList.v_Juchu_List.kanryocount.ToString("#,##0").PadLeft(7,' ')} / {kenpinList.v_Juchu_List.headercount?.ToString("#,##0").PadLeft(7,' ')}" ;


            DataTable dataTable = kenpinList.GetListData(!checkBox1.Checked);

            if (dataTable is null || dataTable.Rows.Count == 0 ) { return; }


            dataGridView1.DataSource = dataTable;
            
        }


        #endregion

    }
}
