using CtrlLib;
using System;
using System.Windows.Forms;
using HanyoKenpinLib.Classes;
using System.Drawing;
using SmtLib;

namespace HanyoKenpinLib.Forms
{
    public partial class frmImport : CtrlLib.MainForm
    {

        public long shiji_no { get; set; }

        private HanyoKenpinLib.Classes.clsImport imp;
        
       
        public frmImport()
        {
            InitializeComponent();
            Initialize("CL05-01", "取り込み");
        }

        public override void formLoad(object sender, EventArgs e)
        {
         
            imp = new clsImport(ProgramID,shiji_no);


            InitForm();

            SetHeaderData();

         
            InitFunc();
            this.Show();
        }
        
        #region Init

        private void InitForm(){

            checkBox1.Checked = true;
            checkBox2.Checked = true;
            fileBox1.Text = xmlPath.GetPath(ProgramID + '_' + shiji_no);
            var kbn = xmlPath.GetPath(ProgramID + '_' + shiji_no + "_kbn");
            if(kbn == "2"){ 
                radioButton2.Checked = true;
            }else{
                radioButton1.Checked = true;
            }
            
        }

        private void InitFunc()
        {
            //ucFunction1.set_FunctionButtonControls(Keys.F1, btnKaishi); //業務開始
            ucFunction1.set_FunctionButtonControls(Keys.F12, baseButton1); //戻る

            ucFunction1.SetFunctionButtons(
                new FunctionButtons("取込", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("詳細", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("戻る", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("選択", _CrLf: false)
                );
        }
        #endregion

        #region Function
        public override void ucFunction1_F1(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F1(e);
            
            try {
                if (fileBox1.Text == "" || !ClsFile.IsExist(fileBox1.Text)) { 
                    ClsMsgBox.ShowMessage(this.Text, "E999", "ファイルを指定してください。");
                    return; 
                }

                xmlPath.SetPath(ProgramID + '_' + shiji_no, fileBox1.Text);
                var kbn = radioButton1.Checked ? "1" : "2";
                xmlPath.SetPath(ProgramID + '_' + shiji_no + "_kbn", kbn);


                var ret = imp.Execute(fileBox1.Text, checkBox1.Checked, checkBox2.Checked, kbn);
                if(ret != 0) { 
                    ClsMsgBox.ShowMessage(this.Text, "E999", imp.return_message);
                    return;
                }

                ClsMsgBox.ShowMessage(this.Text, "I999", "取り込み完了しました。");

            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
            }
        }  
        public override void ucFunction1_F5(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F5(e);
            
            try {
                if (fileBox1.Text == "" || !ClsFile.IsExist(fileBox1.Text)) { 
                    ClsMsgBox.ShowMessage(this.Text, "E999", "ファイルを指定してください。");
                    return; 
                }

                xmlPath.SetPath(ProgramID + '_' + shiji_no, fileBox1.Text);
                var kbn = radioButton1.Checked ? "1" : "2";
               

                var frm = new frmImportSetting();
                frm.shiji_no = shiji_no;
                frm.file_path= fileBox1.Text;
                frm.file_kbn = kbn;
                this.Hide();
                frm.ShowDialog();

                kbn = frm.file_kbn;
                xmlPath.SetPath(ProgramID + '_' + shiji_no + "_kbn", kbn);

                if(kbn == "2"){ 
                    radioButton2.Checked = true;
                }else{
                    radioButton1.Checked = true;
                }
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{
            
                this.Show();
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
                var f = ClsDialog.OpenFileDialog(fileBox1.Text, new string[] { "csvのファイル(*.csv;*.txt)|*.csv;*.txt" } );
                if(f == ""){ return; }
                fileBox1.Text = f;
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
         
            imp.GetJuchuData();
            if (imp.v_Juchu_List is null ) { return; }

            ucLabel1.Text = imp.v_Juchu_List.jch_juchu_no;
            ucLabel2.Text = imp.v_Juchu_List.jch_tokuisaki_nm;
            ucLabel3.Text = imp.v_Juchu_List.jch_shohin_nm;
        
        }

      


        #endregion

    
    }
}
