namespace HanyoKenpinLib.Forms
{
    partial class frmJuchuList
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ucLabel1 = new CtrlLib.MyControls.ucLabel();
            this.ucLabel2 = new CtrlLib.MyControls.ucLabel();
            this.ucLabel3 = new CtrlLib.MyControls.ucLabel();
            this.dataGridView1 = new CtrlLib.MyControls.DataGridView();
            this.stringBox1 = new CtrlLib.MyControls.StringBox();
            this.stringBox2 = new CtrlLib.MyControls.StringBox();
            this.stringBox3 = new CtrlLib.MyControls.StringBox();
            this.baseButton1 = new CtrlLib.MyControls.BaseButton();
            this.ucLabel4 = new CtrlLib.MyControls.ucLabel();
            this.ucDateTimePicker2 = new CtrlLib.ucDateTimePicker();
            this.ucDateTimePicker1 = new CtrlLib.ucDateTimePicker();
            this.ucLabel5 = new CtrlLib.MyControls.ucLabel();
            this.checkBox1 = new CtrlLib.MyControls.CheckBox();
            this.txtTest = new CtrlLib.MyControls.StringBox();
            this.pnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // ucFunction1
            // 
            this.ucFunction1.FunctionButtonSize = new System.Drawing.Size(140, 60);
            this.ucFunction1.Location = new System.Drawing.Point(0, 833);
            this.ucFunction1.Size = new System.Drawing.Size(1478, 65);
            // 
            // ucLabel1
            // 
            this.ucLabel1.Location = new System.Drawing.Point(38, 93);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(339, 30);
            this.ucLabel1.TabIndex = 15;
            this.ucLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel1.Title_Text = "受注No";
            this.ucLabel1.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel1.Title_width = 120;
            // 
            // ucLabel2
            // 
            this.ucLabel2.Location = new System.Drawing.Point(38, 131);
            this.ucLabel2.Name = "ucLabel2";
            this.ucLabel2.Size = new System.Drawing.Size(755, 30);
            this.ucLabel2.TabIndex = 16;
            this.ucLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel2.Title_Text = "得意先";
            this.ucLabel2.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel2.Title_width = 120;
            // 
            // ucLabel3
            // 
            this.ucLabel3.Location = new System.Drawing.Point(38, 171);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(755, 30);
            this.ucLabel3.TabIndex = 17;
            this.ucLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_Text = "品名";
            this.ucLabel3.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_width = 120;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.DataGridColumns = null;
            this.dataGridView1.Location = new System.Drawing.Point(40, 219);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.Size = new System.Drawing.Size(1409, 606);
            this.dataGridView1.TabIndex = 20;
            this.dataGridView1.DataBindingComplete += new System.Windows.Forms.DataGridViewBindingCompleteEventHandler(this.dataGridView1_DataBindingComplete);
            // 
            // stringBox1
            // 
            this.stringBox1.Caption = null;
            this.stringBox1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.stringBox1.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.stringBox1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.stringBox1.InputPattern = CtrlLib.MyControls.InputPatterns.Barcode;
            this.stringBox1.Location = new System.Drawing.Point(158, 93);
            this.stringBox1.Name = "stringBox1";
            this.stringBox1.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.stringBox1.Size = new System.Drawing.Size(219, 30);
            this.stringBox1.TabIndex = 21;
            // 
            // stringBox2
            // 
            this.stringBox2.Caption = null;
            this.stringBox2.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.stringBox2.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.stringBox2.InputPattern = CtrlLib.MyControls.InputPatterns.All;
            this.stringBox2.Location = new System.Drawing.Point(158, 131);
            this.stringBox2.Name = "stringBox2";
            this.stringBox2.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.stringBox2.Size = new System.Drawing.Size(635, 30);
            this.stringBox2.TabIndex = 22;
            // 
            // stringBox3
            // 
            this.stringBox3.Caption = null;
            this.stringBox3.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.stringBox3.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.stringBox3.InputPattern = CtrlLib.MyControls.InputPatterns.All;
            this.stringBox3.Location = new System.Drawing.Point(158, 171);
            this.stringBox3.Name = "stringBox3";
            this.stringBox3.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.stringBox3.Size = new System.Drawing.Size(635, 30);
            this.stringBox3.TabIndex = 23;
            // 
            // baseButton1
            // 
            this.baseButton1.Caption = null;
            this.baseButton1.Location = new System.Drawing.Point(1253, 165);
            this.baseButton1.Name = "baseButton1";
            this.baseButton1.Size = new System.Drawing.Size(169, 43);
            this.baseButton1.TabIndex = 24;
            this.baseButton1.Text = "baseButton1";
            this.baseButton1.UseVisualStyleBackColor = true;
            this.baseButton1.Click += new System.EventHandler(this.baseButton1_Click);
            // 
            // ucLabel4
            // 
            this.ucLabel4.Location = new System.Drawing.Point(38, 51);
            this.ucLabel4.Name = "ucLabel4";
            this.ucLabel4.Size = new System.Drawing.Size(120, 30);
            this.ucLabel4.TabIndex = 25;
            this.ucLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel4.Title_Text = "作成日";
            this.ucLabel4.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel4.Title_width = 120;
            // 
            // ucDateTimePicker2
            // 
            this.ucDateTimePicker2.Caption = null;
            this.ucDateTimePicker2.Location = new System.Drawing.Point(158, 51);
            this.ucDateTimePicker2.Name = "ucDateTimePicker2";
            this.ucDateTimePicker2.Size = new System.Drawing.Size(165, 31);
            this.ucDateTimePicker2.TabIndex = 27;
            this.ucDateTimePicker2.Value = null;
            // 
            // ucDateTimePicker1
            // 
            this.ucDateTimePicker1.Caption = null;
            this.ucDateTimePicker1.Location = new System.Drawing.Point(381, 51);
            this.ucDateTimePicker1.Name = "ucDateTimePicker1";
            this.ucDateTimePicker1.Size = new System.Drawing.Size(165, 31);
            this.ucDateTimePicker1.TabIndex = 28;
            this.ucDateTimePicker1.Value = null;
            // 
            // ucLabel5
            // 
            this.ucLabel5.Location = new System.Drawing.Point(328, 52);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(50, 30);
            this.ucLabel5.TabIndex = 29;
            this.ucLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_Text = "～";
            this.ucLabel5.Title_TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ucLabel5.Title_width = 50;
            // 
            // checkBox1
            // 
            this.checkBox1.AlertCaption = "";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Caption = "";
            this.checkBox1.GroupName = null;
            this.checkBox1.Location = new System.Drawing.Point(828, 54);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(149, 28);
            this.checkBox1.TabIndex = 30;
            this.checkBox1.Text = "未完了のみ";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // txtTest
            // 
            this.txtTest.Caption = null;
            this.txtTest.InputPattern = CtrlLib.MyControls.InputPatterns.All;
            this.txtTest.Location = new System.Drawing.Point(898, 118);
            this.txtTest.Name = "txtTest";
            this.txtTest.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.txtTest.Size = new System.Drawing.Size(125, 43);
            this.txtTest.TabIndex = 31;
            // 
            // frmJuchuList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1478, 921);
            this.Controls.Add(this.txtTest);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.ucLabel5);
            this.Controls.Add(this.ucDateTimePicker1);
            this.Controls.Add(this.ucDateTimePicker2);
            this.Controls.Add(this.ucLabel4);
            this.Controls.Add(this.baseButton1);
            this.Controls.Add(this.stringBox3);
            this.Controls.Add(this.stringBox2);
            this.Controls.Add(this.stringBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.ucLabel1);
            this.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Name = "frmJuchuList";
            this.Text = "frmKenpin";
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.ucLabel1, 0);
            this.Controls.SetChildIndex(this.ucLabel2, 0);
            this.Controls.SetChildIndex(this.ucLabel3, 0);
            this.Controls.SetChildIndex(this.dataGridView1, 0);
            this.Controls.SetChildIndex(this.stringBox1, 0);
            this.Controls.SetChildIndex(this.stringBox2, 0);
            this.Controls.SetChildIndex(this.stringBox3, 0);
            this.Controls.SetChildIndex(this.baseButton1, 0);
            this.Controls.SetChildIndex(this.ucLabel4, 0);
            this.Controls.SetChildIndex(this.ucDateTimePicker2, 0);
            this.Controls.SetChildIndex(this.ucDateTimePicker1, 0);
            this.Controls.SetChildIndex(this.ucLabel5, 0);
            this.Controls.SetChildIndex(this.checkBox1, 0);
            this.Controls.SetChildIndex(this.txtTest, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CtrlLib.MyControls.ucLabel ucLabel1;
        private CtrlLib.MyControls.ucLabel ucLabel2;
        private CtrlLib.MyControls.ucLabel ucLabel3;
        private CtrlLib.MyControls.DataGridView dataGridView1;
        private CtrlLib.MyControls.StringBox stringBox1;
        private CtrlLib.MyControls.StringBox stringBox2;
        private CtrlLib.MyControls.StringBox stringBox3;
        private CtrlLib.MyControls.BaseButton baseButton1;
        private CtrlLib.MyControls.ucLabel ucLabel4;
        private CtrlLib.ucDateTimePicker ucDateTimePicker2;
        private CtrlLib.ucDateTimePicker ucDateTimePicker1;
        private CtrlLib.MyControls.ucLabel ucLabel5;
        private CtrlLib.MyControls.CheckBox checkBox1;
        private CtrlLib.MyControls.StringBox txtTest;
    }
}