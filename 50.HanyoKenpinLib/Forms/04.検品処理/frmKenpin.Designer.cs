namespace HanyoKenpinLib.Forms
{
    partial class frmKenpin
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
            this.ucLabel4 = new CtrlLib.MyControls.ucLabel();
            this.ucLabel5 = new CtrlLib.MyControls.ucLabel();
            this.dataGridView1 = new CtrlLib.MyControls.DataGridView();
            this.stringBox1 = new CtrlLib.MyControls.StringBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ucLabel6 = new CtrlLib.MyControls.ucLabel();
            this.ucLabel7 = new CtrlLib.MyControls.ucLabel();
            this.ucLabel8 = new CtrlLib.MyControls.ucLabel();
            this.pnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.groupBox1.SuspendLayout();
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
            this.ucLabel1.Location = new System.Drawing.Point(40, 54);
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
            this.ucLabel2.Location = new System.Drawing.Point(40, 92);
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
            this.ucLabel3.Location = new System.Drawing.Point(40, 132);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(755, 30);
            this.ucLabel3.TabIndex = 17;
            this.ucLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_Text = "品名";
            this.ucLabel3.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_width = 120;
            // 
            // ucLabel4
            // 
            this.ucLabel4.Location = new System.Drawing.Point(118, 183);
            this.ucLabel4.Name = "ucLabel4";
            this.ucLabel4.Size = new System.Drawing.Size(322, 30);
            this.ucLabel4.TabIndex = 18;
            this.ucLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel4.Title_Text = "親番号";
            this.ucLabel4.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel4.Title_width = 100;
            // 
            // ucLabel5
            // 
            this.ucLabel5.Font = new System.Drawing.Font("ＭＳ ゴシック", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ucLabel5.Location = new System.Drawing.Point(937, 54);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(529, 51);
            this.ucLabel5.TabIndex = 19;
            this.ucLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ucLabel5.Title_Text = "全体進捗";
            this.ucLabel5.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_width = 180;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.DataGridColumns = null;
            this.dataGridView1.Location = new System.Drawing.Point(118, 219);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.Size = new System.Drawing.Size(1242, 490);
            this.dataGridView1.TabIndex = 20;
            // 
            // stringBox1
            // 
            this.stringBox1.Caption = null;
            this.stringBox1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.stringBox1.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.stringBox1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.stringBox1.InputPattern = CtrlLib.MyControls.InputPatterns.Barcode;
            this.stringBox1.Location = new System.Drawing.Point(61, 31);
            this.stringBox1.MaxLength = 50;
            this.stringBox1.Name = "stringBox1";
            this.stringBox1.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.stringBox1.Size = new System.Drawing.Size(911, 30);
            this.stringBox1.TabIndex = 21;
            this.stringBox1.EnterKeyDown += new CtrlLib.MyControls.BaseTextBox.EnterKeyDownEventHandler(this.stringBox1_EnterKeyDown);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.stringBox1);
            this.groupBox1.Location = new System.Drawing.Point(157, 713);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1048, 76);
            this.groupBox1.TabIndex = 22;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "読み取り";
            // 
            // ucLabel6
            // 
            this.ucLabel6.Location = new System.Drawing.Point(102, 795);
            this.ucLabel6.Name = "ucLabel6";
            this.ucLabel6.Size = new System.Drawing.Size(1150, 30);
            this.ucLabel6.TabIndex = 23;
            this.ucLabel6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel6.Title_Text = "メッセージ";
            this.ucLabel6.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel6.Title_width = 150;
            // 
            // ucLabel7
            // 
            this.ucLabel7.Location = new System.Drawing.Point(1078, 183);
            this.ucLabel7.Name = "ucLabel7";
            this.ucLabel7.Size = new System.Drawing.Size(282, 30);
            this.ucLabel7.TabIndex = 24;
            this.ucLabel7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel7.Title_Text = "進捗";
            this.ucLabel7.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel7.Title_width = 80;
            // 
            // ucLabel8
            // 
            this.ucLabel8.Location = new System.Drawing.Point(446, 183);
            this.ucLabel8.Name = "ucLabel8";
            this.ucLabel8.Size = new System.Drawing.Size(582, 30);
            this.ucLabel8.TabIndex = 25;
            this.ucLabel8.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel8.Title_Text = "親番号";
            this.ucLabel8.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel8.Title_width = 0;
            // 
            // frmKenpin
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1478, 921);
            this.Controls.Add(this.ucLabel8);
            this.Controls.Add(this.ucLabel7);
            this.Controls.Add(this.ucLabel6);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ucLabel5);
            this.Controls.Add(this.ucLabel4);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.ucLabel1);
            this.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Name = "frmKenpin";
            this.Text = "frmKenpin";
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.ucLabel1, 0);
            this.Controls.SetChildIndex(this.ucLabel2, 0);
            this.Controls.SetChildIndex(this.ucLabel3, 0);
            this.Controls.SetChildIndex(this.ucLabel4, 0);
            this.Controls.SetChildIndex(this.ucLabel5, 0);
            this.Controls.SetChildIndex(this.dataGridView1, 0);
            this.Controls.SetChildIndex(this.groupBox1, 0);
            this.Controls.SetChildIndex(this.ucLabel6, 0);
            this.Controls.SetChildIndex(this.ucLabel7, 0);
            this.Controls.SetChildIndex(this.ucLabel8, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CtrlLib.MyControls.ucLabel ucLabel1;
        private CtrlLib.MyControls.ucLabel ucLabel2;
        private CtrlLib.MyControls.ucLabel ucLabel3;
        private CtrlLib.MyControls.ucLabel ucLabel4;
        private CtrlLib.MyControls.ucLabel ucLabel5;
        private CtrlLib.MyControls.DataGridView dataGridView1;
        private CtrlLib.MyControls.StringBox stringBox1;
        private System.Windows.Forms.GroupBox groupBox1;
        private CtrlLib.MyControls.ucLabel ucLabel6;
        private CtrlLib.MyControls.ucLabel ucLabel7;
        private CtrlLib.MyControls.ucLabel ucLabel8;
    }
}