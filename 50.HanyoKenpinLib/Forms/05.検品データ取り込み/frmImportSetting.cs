using CtrlLib;
using System;
using System.Windows.Forms;
using HanyoKenpinLib.Classes;
using System.Drawing;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Vml.Office;
using System.Data;
using System.Diagnostics;
using CtrlLib.MyControls;
using SmtLib;

namespace HanyoKenpinLib.Forms
{
    public partial class frmImportSetting : CtrlLib.MainForm
    {

        public long shiji_no { get; set; }
        public string file_path { get; set; }

        public string file_kbn { get; set; }

        private HanyoKenpinLib.Classes.clsImportSetting impS;
        
       
        public frmImportSetting()
        {
            InitializeComponent();
            Initialize("CL05-02", "取り込み設定詳細");
        }

        public override void formLoad(object sender, EventArgs e)
        {
         
            impS = new clsImportSetting(ProgramID,shiji_no);

            if(file_kbn == "2"){ 
                radioButton2.Checked = true;
            }else{
                radioButton1.Checked = true;
            }
            
            SetHeaderData();
         
            InitDataGridView();
            InitFunc();
            SetData();

            this.Show();
        }
        
        #region Init

         /// <summary>
        /// DataGridView設定(初期化)処理
        /// </summary>
        private void InitDataGridView()
        {
             // カラム設定
            dataGridView1.DataGridColumns = impS.SetGridColumnL();
            dataGridView1.UseRowSelectedDefaultGridStyle();
            dataGridView2.DataGridColumns = impS.SetGridColumnR();
            dataGridView2.UseRowSelectedDefaultGridStyle();
 
        }

        private void InitFunc()
        {
            //ucFunction1.set_FunctionButtonControls(Keys.F1, btnKaishi); //業務開始
            //ucFunction1.set_FunctionButtonControls(Keys.F10, btnModoru); //戻る

            ucFunction1.SetFunctionButtons(
                new FunctionButtons("登録", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("戻る", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false)
                );
        }
        #endregion

        #region Function
        public override void ucFunction1_F1(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F1(e);
            
            try {
                impS.FieldL = (List<Left_Field>)dataGridView1.DataSource;

                var ret_m = ClsMsgBox.ShowMessage(Text, "Q001", "登録");
                if(ret_m == DialogResult.No){ return; }

                file_kbn = radioButton1.Checked ? "1" : "2";
              
                var ret = impS.Entry();
                if (ret != 0) {
                    ClsMsgBox.ShowMessage(this.Text, "E999", impS.return_message == "" ? "登録に失敗しました。" : impS.return_message);
                    return; 
                }

                ClsMsgBox.ShowMessage(Text, "I001", "登録");
                this.Close();

            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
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
        #endregion

        #region Methods

        private void SetHeaderData()
        {
            ucLabel1.Text = "";
            ucLabel2.Text = "";
            ucLabel3.Text = "";
         
            impS.GetJuchuData();
            if (impS.v_Juchu_List is null ) { return; }

            ucLabel1.Text = impS.v_Juchu_List.jch_juchu_no;
            ucLabel2.Text = impS.v_Juchu_List.jch_tokuisaki_nm;
            ucLabel3.Text = impS.v_Juchu_List.jch_shohin_nm;
        
        }

        private void SetData(){ 

            InitDataGridView();
            var kbn = radioButton1.Checked ? "1" : "2";

            impS.Init(file_path, kbn);
            dataGridView1.DataSource = impS.FieldL;
            dataGridView2.DataSource = impS.FieldR;
           
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            SetData();
        }


        #endregion

        /// <summary>
        /// ←
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void baseButton1_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count <= 0 || dataGridView2.SelectedRows.Count <= 0)  {                
                return;
            }

            var l = dataGridView1.SelectedRows[0].Index;
            var r = dataGridView2.SelectedRows[0].Index;

            impS.FieldL = (List<Left_Field>)dataGridView1.DataSource;
            impS.FieldR = (List<Right_Field>)dataGridView2.DataSource;

            var ret = impS.LeftClick(l, r);

            if (ret != 0) { return; }

            // カラム設定
            dataGridView1.DataGridColumns = impS.SetGridColumnL();
            dataGridView1.UseRowSelectedDefaultGridStyle();
            dataGridView2.DataGridColumns = impS.SetGridColumnR();
            dataGridView2.UseRowSelectedDefaultGridStyle();

            dataGridView1.DataSource = null;
            dataGridView2.DataSource = null;

            dataGridView1.DataSource = impS.FieldL;
            dataGridView2.DataSource = impS.FieldR;

            if (dataGridView1.Rows.Count > l+1) {
                dataGridView1.CurrentCell = dataGridView1[ 1, l+1];
            }
        }

        /// <summary>
        /// →
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void baseButton2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count <= 0)  {                
                return;
            }

            var l = dataGridView1.SelectedRows[0].Index;
          
            impS.FieldL = (List<Left_Field>)dataGridView1.DataSource;
            impS.FieldR = (List<Right_Field>)dataGridView2.DataSource;

            var ret = impS.RightClick(l);

            if (ret != 0) { return; }

            // カラム設定
            dataGridView1.DataGridColumns = impS.SetGridColumnL();
            dataGridView1.UseRowSelectedDefaultGridStyle();
            dataGridView2.DataGridColumns = impS.SetGridColumnR();
            dataGridView2.UseRowSelectedDefaultGridStyle();

            dataGridView1.DataSource = null;
            dataGridView2.DataSource = null;

            dataGridView1.DataSource = impS.FieldL;
            dataGridView2.DataSource = impS.FieldR;

            if (dataGridView1.Rows.Count > l+1) {
                dataGridView1.CurrentCell = dataGridView1[ 1, l+1];
            }
        }


    }
}
