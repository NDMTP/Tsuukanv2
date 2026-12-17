using CtrlLib;
using System;
using System.Windows.Forms;
using HanyoKenpinLib.Classes;
using System.Drawing;
using DBLib.MSSQL;

namespace HanyoKenpinLib.Forms
{
    public partial class frmUserSetting : CtrlLib.BranchForm
    {

           
        public frmUserSetting()
        {
            InitializeComponent();
            Initialize("CL10-01", "検品担当設定");
        }

        public override void formLoad(object sender, EventArgs e)
        {

            stringBox1.Text = dbConst.user_code;
            InitFunc();
            this.Show();
            stringBox1.Focus();
        }
        
        #region Init

        private void InitFunc()
        {
            //ucFunction1.set_FunctionButtonControls(Keys.F1, btnKaishi); //業務開始
            //ucFunction1.set_FunctionButtonControls(Keys.F10, btnModoru); //戻る

            ucFunction1.SetFunctionButtons(
                new FunctionButtons("確定", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("戻る", _CrLf: true)
                );
        }
        #endregion

        #region Function
        public override void ucFunction1_F1(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F1(e);
            InputUser();
           
        }
        public override void ucFunction1_F5(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F5(e);
            
            try {
                this.FormResult = SmtLib.Enums.FormResults.Canceled;
                this.Close();
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
            }
        }
        #endregion

        #region Methods




        #endregion

        private void stringBox1_EnterKeyDown(object sender, KeyEventArgs e)
        {
            e.Handled = true;
            InputUser();
        }

        private void InputUser(){ 
            try {
                var ret =CtrlLib.MyControls.Common.InputAllItemCheck(this);
                if(!ret){ return; }

                this.FormResult = SmtLib.Enums.FormResults.Decide;
                dbConst.user_code = stringBox1.Text;
                this.Close();
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
            }
        
        }
    }
}
