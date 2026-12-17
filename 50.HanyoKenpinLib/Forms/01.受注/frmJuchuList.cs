using CtrlLib;
using CtrlLib.MyControls;
using SmtLib.DataBaseObjects;
using SmtLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static HanyoKenpinLib.Forms.frmKenpin;
using HanyoKenpinLib.Classes;
using DBLib.MSSQL;
using CtrlLib.Wfr;

namespace HanyoKenpinLib.Forms
{
    public partial class frmJuchuList : CtrlLib.MainForm
    {
              

        
        /// <summary>
        /// DataGridView カラム設定(定義)
        /// </summary>
        private List<GridColumnInfo> DataGridColumns = new List<GridColumnInfo>()
        {
            //new GridColumnInfo("kpn_read1_value", "読取値", 250) ,
            //new GridColumnInfo("kpn_read1_display", "表示値", 120) ,
            //new GridColumnInfo("kekka1", "結果",  150){ CellStyle = GridColumnInfo.CellStyle_Center() },
            //new GridColumnInfo("kekka1_h", "結果_非表示",  0),
            new GridColumnInfo("jch_create_date", "作成日",  150){ CellStyle = GridColumnInfo.CellStyle_Center() },
            new GridColumnInfo("jch_juchu_no", "受注No", 200) ,
            new GridColumnInfo("jch_tokuisaki_nm", "得意先名", 300) ,
            new GridColumnInfo("jch_shohin_nm", "商品名",  300),
            new GridColumnInfo("headercount", "全数",  120){ CellStyle = GridColumnInfo.CellStyle_Right("#,##0") },
            new GridColumnInfo("kanryocount", "完了数",  120){ CellStyle = GridColumnInfo.CellStyle_Right("#,##0") },
            new GridColumnInfo("jch_shiji_no", "指示No",  0),
            new GridColumnInfo("jch_file_type", "ファイル種別",  0),
           
        };

        public frmJuchuList()
        {
            InitializeComponent();
              Initialize("CL01-01", "受注一覧");
        }

         public override void formLoad(object sender, EventArgs e)
        {
            InitDataGridView();
            InitFunc();

            checkBox1.Checked = true;

        }

        
        #region Init

         /// <summary>
        /// DataGridView設定(初期化)処理
        /// </summary>
        private void InitDataGridView()
        {
            // カラム設定
            dataGridView1.DataSource = null;
            dataGridView1.DataGridColumns = this.DataGridColumns;
            dataGridView1.UseRowSelectedDefaultGridStyle();
           
        }

        private void InitFunc()
        {
            ucFunction1.set_FunctionButtonControls(Keys.F12, baseButton1); //業務開始
            //ucFunction1.set_FunctionButtonControls(Keys.F10, btnModoru); //戻る

            //ucFunction1.SetFunctionButtons(
            //    new FunctionButtons("新規", _enabled: false),
            //    new FunctionButtons("編集", _enabled: false),
            //    new FunctionButtons("削除", _enabled: false),
            //    new FunctionButtons("", _enabled: false),
            //    new FunctionButtons("複写", _enabled: false),
            //    new FunctionButtons("検品", _enabled: true),
            //    new FunctionButtons("CSV出力", _enabled: false),
            //    new FunctionButtons("状況照会", _enabled: false),
            //    new FunctionButtons("", _enabled: false),
            //    new FunctionButtons("戻る", _enabled: true),

            //    new FunctionButtons("", _CrLf: false),
            //    new FunctionButtons("検索", _CrLf: false)
            //    );
            var btn1 = "";
            var btn2 = "";
            var btn7 = "";
            if(IniSetting.Common_IsAdmin() == 1){ 
                btn1 = "新規"; 
                btn2 = "編集"; 
                btn7 = "取込"; 
            }

              ucFunction1.SetFunctionButtons(
                new FunctionButtons(btn1, _enabled: true),
                new FunctionButtons(btn2, _enabled: true),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("", _enabled: false),
                new FunctionButtons("指示書発行", _enabled: true),
                new FunctionButtons("検品", _enabled: true),
                new FunctionButtons(btn7, _enabled: true),
                new FunctionButtons("状況照会", _enabled: true),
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
                var frm = new frmJuchuEdit();
                frm.OperatingMode = Enums.OperatingModes.Adding;
                this.Hide();
                frm.ShowDialog();
                if (frm.FormResult == Enums.FormResults.Inserted) { 
                    SetData();
                    FormProcessEnd();
                    this.Show();
                    if (dataGridView1.RowCount > 0) {
                        dataGridView1.CurrentCell = dataGridView1[ 1, dataGridView1.RowCount-1 ];
                    }

                    dataGridView1.Focus();
                }
                
            
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
                this.Show();
            }
        }
        public override void ucFunction1_F2(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F1(e);
            
            try {
                FormProcessStart();
                if (dataGridView1.SelectedRows.Count > 0) {
                    var shiji = dataGridView1.SelectedRows[0].Cells["jch_shiji_no"].Value.ToString();
                    var frm = new frmJuchuEdit();
                    frm.OperatingMode = Enums.OperatingModes.Editing;
                    frm.shiji_no = ClsConvert.ToLong(shiji);
                    this.Hide();
                    frm.ShowDialog();
                    SetData();
                    FormProcessEnd();
                    this.Show();
                    dataGridView1.Focus();
                }
                
              
            
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
                this.Show();
            }
        }

        public override void ucFunction1_F5(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F5(e);
            try
            {
                FormProcessStart();
                if (dataGridView1.SelectedRows.Count > 0)
                {
                    var shiji = dataGridView1.SelectedRows[0].Cells["jch_shiji_no"].Value.ToString();

                    var dt = getShiji(ClsConvert.ToLong(shiji));
                    var rpt = new WfrBase("作業指示書", dt, "RptShijisho.wfr");

                    // プレビュー出す
                    rpt.ExecutePreview();


                }
            }
            catch (Exception ex)
            {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }
            finally
            {
                FormProcessEnd();
                this.Show();
            }
        }

        public override void ucFunction1_F6(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F6(e);
            try{
                if (dataGridView1.SelectedRows.Count > 0) {                
                    var shiji = dataGridView1.SelectedRows[0].Cells["jch_shiji_no"].Value.ToString();
                    var ft = dataGridView1.SelectedRows[0].Cells["jch_file_type"].Value.ToString();
                    if(ft == "2"){ 
                        ClsMsgBox.ShowMessage(this.Text, "I999", "PCでは検品できません。");
                        SetData();
                        return;
                    }

                    if(IniSetting.Common_IsInputUser() == 1){
                        var fUser = new frmUserSetting();
                        fUser.ShowDialog();
                        if(fUser.FormResult== Enums.FormResults.Canceled){  
                            SetData();
                            return; 
                        }
                    }

                    var frm = new frmKenpin();
                    frm.OperatingMode = SmtLib.Enums.OperatingModes.Adding;
                    frm.shiji_no = ClsConvert.ToLong(shiji);
                    this.Hide();
                    frm.ShowDialog();
                    SetData();
                }
                
            }catch(Exception ex){
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
                 this.Show();
            }

           
        }
        public override void ucFunction1_F7(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F7(e);
            
            try {
                FormProcessStart();
                if (dataGridView1.SelectedRows.Count > 0) {
                    var shiji = dataGridView1.SelectedRows[0].Cells["jch_shiji_no"].Value.ToString();
                    var frm = new frmImport();
                    frm.shiji_no = ClsConvert.ToLong(shiji);
                    this.Hide();
                    frm.ShowDialog();
                    SetData();
                }
                
              
            
            } catch (Exception ex)  {
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
                this.Show();
            }
        }
        public override void ucFunction1_F8(EventArgsFunctionButtonClick e)
        {
            base.ucFunction1_F8(e);
            try{
                if (dataGridView1.SelectedRows.Count > 0) {                
                    var shiji = dataGridView1.SelectedRows[0].Cells["jch_shiji_no"].Value.ToString();
                   
                    var frm = new frmKenpinList();
                    frm.OperatingMode = SmtLib.Enums.OperatingModes.Adding;
                    frm.shiji_no = ClsConvert.ToLong(shiji);
                    this.Hide();
                    frm.ShowDialog();
                    SetData();
                }
                
            }catch(Exception ex){
                ClsMsgBox.ShowMessage(this.Text, "E999", ex);
            }finally{ 
                FormProcessEnd();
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
            var row_no = 0;
            if(dataGridView1.RowCount != 0){
                foreach (DataGridViewRow r in dataGridView1.SelectedRows){
                    row_no = r.Index;
                    break;
                }
            }

            InitDataGridView();

             //データ取得
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            
            sql.AppendLine(" SELECT ");
            sql.AppendLine("   jch_create_date  ,jch_juchu_no  ,jch_tokuisaki_nm  ,jch_shohin_nm  ");
            sql.AppendLine("    ,headercount  ,kanryocount ,jch_shiji_no ,jch_file_type ");
            //sql.AppendLine("  * ");
            sql.AppendLine(" FROM ");
            sql.AppendLine("    v_juchu_list  ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  1 = 1 ");
            sql.AppendLine("  AND jch_delete_datetime is null ");
          
           
            var strWhere = new List<string>();

            // 検索条件パラメータの追加
            if (ucDateTimePicker2.Value != null) {
                strWhere.Add("   format(jch_create_date,'yyyy/MM/dd') >= @jch_create_date_f ");
                prm.Add(new SqlParameter("@jch_create_date_f", ucDateTimePicker2.GetValueStr()));
            }
            if (ucDateTimePicker1.Value != null) {
                strWhere.Add("   format(jch_create_date,'yyyy/MM/dd') <= @jch_create_date_t ");
                prm.Add(new SqlParameter("@jch_create_date_t", ucDateTimePicker1.GetValueStr()));
            }
            
            if (!ClsCheck.IsNull(stringBox1.Text)) {
                strWhere.Add("   jch_juchu_no = @jch_juchu_no ");
                prm.Add(new SqlParameter("@jch_juchu_no", stringBox1.Text));
            }
            if (!ClsCheck.IsNull(stringBox2.Text)) {
                strWhere.Add("   jch_tokuisaki_nm LIKE @jch_tokuisaki_nm ");
                prm.Add(new SqlParameter("@jch_tokuisaki_nm", $"%{stringBox2.Text}%"));
            }
            if (!ClsCheck.IsNull(stringBox3.Text)) {
                strWhere.Add("   jch_shohin_nm LIKE @jch_shohin_nm ");
                prm.Add(new SqlParameter("@jch_shohin_nm", $"%{stringBox3.Text}%"));
            }
            if (checkBox1.Checked) {
                strWhere.Add("   jch_kanryo_kb = @jch_kanryo_kb ");
                prm.Add(new SqlParameter("@jch_kanryo_kb", 0));
            }
            
            //// 一個もなかったらエラー
            //if (strWhere.Count <= 0)
            //{
            //    ClsMsgBox.ShowMessage(this.Text, "E999", "検索条件を入力してください。");
            //    return;
            //}
            
            if(strWhere.Count() > 0) { sql.Append(" AND "); }
            sql.AppendLine(string.Join(" AND ", strWhere.ToArray()));

            sql.AppendLine("ORDER BY ");
            sql.AppendLine("    jch_shiji_no ");


            DataTable dataTable = SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());
            //insert, delete, update -> ExecuteNonQuery
            //select -> ExecuteTable

            if (dataTable is null || dataTable.Rows.Count == 0 ) { return; }
            

            dataGridView1.DataSource = dataTable;

            if (dataTable.Rows.Count > 0) {
                dataGridView1.CurrentCell = dataGridView1[ 1, row_no];
            }
        }

        private DataTable getShiji(long siji)
        {
            //データ取得
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();

            sql.AppendLine(" SELECT ");
            sql.AppendLine("  * ");
            sql.AppendLine(" FROM ");
            sql.AppendLine("    v_juchu_list  ");
            sql.AppendLine("WHERE ");
            sql.AppendLine("  jch_shiji_no = @jch_shiji_no ");

            prm.Add(new SqlParameter("@jch_shiji_no", siji));

            DataTable dataTable = SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());

            return dataTable; 
        }

        #endregion

        private void dataGridView1_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            try {
                if (dataGridView1.Rows.Count == 0) { return; }

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if(row.Cells[4].Value.ToString() == ""){ continue; }

                    if(row.Cells[4].Value.ToString() == row.Cells[5].Value.ToString()){ 
                        row.Cells[5].Style.BackColor = Color.FromArgb(192, 230, 245);
                        row.Cells[5].Style.SelectionBackColor = Color.FromArgb(192, 230, 245);
                        row.Cells[5].Style.ForeColor = Color.FromArgb(0, 0, 255);
                        row.Cells[5].Style.SelectionForeColor = Color.FromArgb(0, 0, 255);


                    }else{ 
                        row.Cells[5].Style.BackColor = Color.FromArgb(255, 204, 153);
                        row.Cells[5].Style.SelectionBackColor = Color.FromArgb(255, 204, 153);
                        row.Cells[5].Style.ForeColor = Color.FromArgb(255, 0, 0);
                        row.Cells[5].Style.SelectionForeColor = Color.FromArgb(255, 0, 0);
                    }
                   
                }
            }
            catch (Exception ex)
            {
             
            }
     
        }

        private void baseButton1_Click(object sender, EventArgs e)
        {
            txtTest.Text += "PUSH!!!";
        }
    }
}
