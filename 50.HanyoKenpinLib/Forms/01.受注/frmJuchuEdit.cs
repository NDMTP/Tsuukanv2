using CtrlLib;
using System;
using System.Windows.Forms;
using HanyoKenpinLib.Classes;
using System.Drawing;
using SmtLib;
using HanyoKenpinLib.MSSQL.DAT;
using SmtLib.DataBaseObjects;
using HanyoKenpinLib.MSSQL.MST;
using System.Security.Principal;

namespace HanyoKenpinLib.Forms
{
    public partial class frmJuchuEdit : CtrlLib.MainForm
    {

        public long shiji_no { get; set; }

        private HanyoKenpinLib.Classes.clsHanyoBase juchu;

        private int isIDENTITY;
       
        public frmJuchuEdit()
        {
            InitializeComponent();
            Initialize("CL01-02", "受注登録");
        }

        public override void formLoad(object sender, EventArgs e)
        {
         
            juchu = new clsHanyoBase(ProgramID,shiji_no);

            Init();

            SetHeaderData();
                     
            InitFunc();
            this.Show();
            numberBox1.Focus();
        }

        #region Init



        private void Init(){ 

            //IDENTITYの設定確認
            isIDENTITY = trn_juchu.isIDENTITY();

            if( isIDENTITY != 1 ){ //IDENTITYの設定確認してされてない場合は画面のをセット
                numberBox1.Enabled = true;
            }else{ 
                numberBox1.Enabled = false;
            }
        
            ucDateTimePicker1.Value = DateTime.Now;

            radioButton1.Checked = true;
            radioButton4.Checked = true;
            radioButton6.Checked = true;

            //名称マスタでコンボ作成
            ucComboBox1.Clear();
            foreach (var status in mst_meisho.getMeishoByKbn("file_type"))
            {
                ucComboBox1.AddItem(status.mei_nm, status.mei_cd);
            }
        }

        private void InitFunc()
        {
            //ucFunction1.set_FunctionButtonControls(Keys.F1, btnKaishi); //業務開始
            //ucFunction1.set_FunctionButtonControls(Keys.F10, btnModoru); //戻る
           
            ucFunction1.SetFunctionButtons(
                new FunctionButtons("登録", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: true),
                new FunctionButtons("", _CrLf: false),
                new FunctionButtons("", _CrLf: true),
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

                var chkJch = MSSQL.DAT.trn_juchu.SelectByKey(ClsConvert.ToLong(numberBox1.Value));
                if (chkJch != null && OperatingMode == Enums.OperatingModes.Adding) { 
                    ClsMsgBox.ShowMessage(Text, "E999", "登録済み指示Noです。");
                    return;
                }

                SysDate = SQLServer.Instance.GetSysDate();
                var jch = new MSSQL.DAT.OBJ.trn_juchu(ProgramID, SysDate,isIDENTITY:isIDENTITY){ 
                    jch_create_date = (DateTime)ucDateTimePicker1.Value,
                    jch_juchu_no = stringBox2.Text,
                    jch_tokuisaki_nm = stringBox3.Text,
                    jch_shohin_nm = stringBox4.Text,
                    jch_file_type = ClsConvert.ToInteger(ucComboBox1.SelectedValue),
                    jch_read_order = radioButton1.Checked ? 1 : 0,
                    jch_update_kb = radioButton4.Checked ? 1 : 0,
                    jch_kanryo_kb = radioButton5.Checked ? 1 : 0,
                };

                if(OperatingMode == Enums.OperatingModes.Adding) {
                    if( isIDENTITY != 1 ){ //IDENTITYの設定確認してされてない場合は画面のをセット
                        jch.jch_shiji_no = ClsConvert.ToLong(numberBox1.Value);
                    }
                    jch.INSERT();
                }else{
                    jch.jch_shiji_no = ClsConvert.ToLong(numberBox1.Value);
                    jch.UPDATE_ValueNotNullOnly();
                }
                FormResult = Enums.FormResults.Inserted;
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
                FormResult = Enums.FormResults.Canceled;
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
            if (OperatingMode == Enums.OperatingModes.Adding)  { return; }
            
            juchu.GetJuchuData();

            numberBox1.Value = juchu.v_Juchu_List.jch_shiji_no.ToString();
            numberBox1.Enabled = false;
            ucDateTimePicker1.Value = juchu.v_Juchu_List.jch_create_date;
            stringBox2.Text = juchu.v_Juchu_List.jch_juchu_no;
            stringBox3.Text = juchu.v_Juchu_List.jch_tokuisaki_nm;
            stringBox4.Text = juchu.v_Juchu_List.jch_shohin_nm;
            ucComboBox1.SelectedValue = juchu.v_Juchu_List.jch_file_type.ToString();
            if( juchu.v_Juchu_List.jch_read_order == 1){
                radioButton1.Checked = true;
            }else{
                radioButton2.Checked = true;
            }

            if( juchu.v_Juchu_List.jch_update_kb == 1){
                radioButton4.Checked = true;
            }else{
                radioButton3.Checked = true;
            }
            if( juchu.v_Juchu_List.jch_kanryo_kb == 1){
                radioButton5.Checked = true;
            }else{
                radioButton6.Checked = true;
            }
        }


        #endregion

        

    }
}
