using CtrlLib;
using System;
using System.Windows.Forms;
using HanyoKenpinLib.Classes;
using System.Drawing;
using SmtLib;

namespace HanyoKenpinLib.Forms
{
    public partial class frmKenpin : CtrlLib.MainForm
    {

        public long shiji_no { get; set; }

        private HanyoKenpinLib.Classes.clsKenpin kenpin;
        
       
        public frmKenpin()
        {
            InitializeComponent();
            Initialize("CL04-01", "検品処理");
        }

        public override void formLoad(object sender, EventArgs e)
        {
         
            kenpin = new clsKenpin(ProgramID,shiji_no);
            
            SetHeaderData();
                     
            InitDataGridView();
            InitFunc();
            this.Show();
            stringBox1.Focus();
        }
        
        #region Init

         /// <summary>
        /// DataGridView設定(初期化)処理
        /// </summary>
        private void InitDataGridView()
        {
             // カラム設定
            dataGridView1.DataGridColumns = kenpin.SetDataGridColumn();
            dataGridView1.UseRowSelectedDefaultGridStyle();
            dataGridView1.AlternatingRowsDefaultCellStyle = null;
        }

        private void InitFunc()
        {
            //ucFunction1.set_FunctionButtonControls(Keys.F1, btnKaishi); //業務開始
            //ucFunction1.set_FunctionButtonControls(Keys.F10, btnModoru); //戻る
            var btnF5 = "";
            if(IniSetting.Common_IsInputUser() == 1){
                btnF5 = "ﾕｰｻﾞｰ切替";
            }
            ucFunction1.SetFunctionButtons(
                new FunctionButtons("", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("クリア", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons(btnF5, _CrLf: true),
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
        public override void ucFunction1_F3(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F3(e);
            
            try {
                dataGridView1.DataSource = null;
                InitDataGridView();
                SetHeaderData();
                kenpin.Init();
                ucLabel4.Text = kenpin.read1_value;
                ucLabel8.Text = kenpin.read1_disp;
                ucLabel7.Text = kenpin.shinchoku;

                ucLabel6.Text = kenpin.return_message;
                stringBox1.Text = "";
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{
                stringBox1.Focus();
            }
        }
        public override void ucFunction1_F5(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F5(e);
            
            try {
                var fUser = new frmUserSetting();
                fUser.ShowDialog();
                if(fUser.FormResult== Enums.FormResults.Canceled){ return; }
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{
                stringBox1.Focus();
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
            ucLabel5.Text = "";

            kenpin.GetJuchuData();
            if (kenpin.v_Juchu_List is null ) { return; }

            ucLabel1.Text = kenpin.v_Juchu_List.jch_juchu_no;
            ucLabel2.Text = kenpin.v_Juchu_List.jch_tokuisaki_nm;
            ucLabel3.Text = kenpin.v_Juchu_List.jch_shohin_nm;
            ucLabel5.Text = $"{kenpin.v_Juchu_List.kanryocount.ToString("#,##0").PadLeft(7,' ')} / {kenpin.v_Juchu_List.headercount?.ToString("#,##0").PadLeft(7,' ')}" ;

        }

        private void SetData(){ 
            InitDataGridView();

            dataGridView1.DataSource =  kenpin.SetData(stringBox1.Text);
            try {
                if (dataGridView1.Rows.Count != 0) { 

                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        row.Cells[2].Style.BackColor = Color.FromArgb(204, 255, 153);
                        row.Cells[2].Style.SelectionBackColor =  Color.FromArgb(204, 255, 153);
                        row.Cells[6].Style.BackColor = Color.FromArgb(204, 255, 153);
                        row.Cells[6].Style.SelectionBackColor =  Color.FromArgb(204, 255, 153);
                   
                    }
                }
            }
            catch (Exception ex)
            {
             
            }

            ucLabel4.Text = kenpin.read1_value;
            ucLabel8.Text = kenpin.read1_disp;
            ucLabel7.Text = kenpin.shinchoku;

            ucLabel6.Text = kenpin.return_message;

            if(kenpin.kanryo_kb == 1){
                SetHeaderData();
                ucLabel6.Text = "検品完了しました。";
            }

        }


        #endregion

        private void stringBox1_EnterKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            SetData();
        }

    }
}
