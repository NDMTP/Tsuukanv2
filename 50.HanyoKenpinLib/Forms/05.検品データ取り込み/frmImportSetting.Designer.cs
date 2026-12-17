namespace HanyoKenpinLib.Forms
{
    partial class frmImportSetting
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
            this.dataGridView2 = new CtrlLib.MyControls.DataGridView();
            this.baseButton1 = new CtrlLib.MyControls.BaseButton();
            this.baseButton2 = new CtrlLib.MyControls.BaseButton();
            this.radioButton2 = new CtrlLib.MyControls.RadioButton();
            this.radioButton1 = new CtrlLib.MyControls.RadioButton();
            this.ucLabel5 = new CtrlLib.MyControls.ucLabel();
            this.pnHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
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
            this.ucLabel1.Location = new System.Drawing.Point(40, 51);
            this.ucLabel1.Name = "ucLabel1";
            this.ucLabel1.Size = new System.Drawing.Size(339, 30);
            this.ucLabel1.TabIndex = 15;
            this.ucLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel1.Title_Text = "受注No";
            this.ucLabel1.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel1.Title_width = 150;
            // 
            // ucLabel2
            // 
            this.ucLabel2.Location = new System.Drawing.Point(40, 89);
            this.ucLabel2.Name = "ucLabel2";
            this.ucLabel2.Size = new System.Drawing.Size(755, 30);
            this.ucLabel2.TabIndex = 16;
            this.ucLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel2.Title_Text = "得意先";
            this.ucLabel2.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel2.Title_width = 150;
            // 
            // ucLabel3
            // 
            this.ucLabel3.Location = new System.Drawing.Point(40, 129);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(755, 30);
            this.ucLabel3.TabIndex = 17;
            this.ucLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_Text = "品名";
            this.ucLabel3.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_width = 150;
            // 
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.DataGridColumns = null;
            this.dataGridView1.Location = new System.Drawing.Point(40, 219);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.Size = new System.Drawing.Size(779, 490);
            this.dataGridView1.TabIndex = 20;
            // 
            // dataGridView2
            // 
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.DataGridColumns = null;
            this.dataGridView2.Location = new System.Drawing.Point(935, 219);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowTemplate.Height = 21;
            this.dataGridView2.Size = new System.Drawing.Size(442, 490);
            this.dataGridView2.TabIndex = 24;
            // 
            // baseButton1
            // 
            this.baseButton1.Caption = null;
            this.baseButton1.Font = new System.Drawing.Font("ＭＳ ゴシック", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.baseButton1.Location = new System.Drawing.Point(838, 368);
            this.baseButton1.Name = "baseButton1";
            this.baseButton1.Size = new System.Drawing.Size(75, 62);
            this.baseButton1.TabIndex = 25;
            this.baseButton1.Text = "←";
            this.baseButton1.UseVisualStyleBackColor = true;
            this.baseButton1.Click += new System.EventHandler(this.baseButton1_Click);
            // 
            // baseButton2
            // 
            this.baseButton2.Caption = null;
            this.baseButton2.Font = new System.Drawing.Font("ＭＳ ゴシック", 36F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.baseButton2.Location = new System.Drawing.Point(838, 517);
            this.baseButton2.Name = "baseButton2";
            this.baseButton2.Size = new System.Drawing.Size(75, 62);
            this.baseButton2.TabIndex = 26;
            this.baseButton2.Text = "→";
            this.baseButton2.UseVisualStyleBackColor = true;
            this.baseButton2.Click += new System.EventHandler(this.baseButton2_Click);
            // 
            // radioButton2
            // 
            this.radioButton2.AlertCaption = "";
            this.radioButton2.AutoSize = true;
            this.radioButton2.Caption = "";
            this.radioButton2.GroupName = "MainForm";
            this.radioButton2.Location = new System.Drawing.Point(312, 177);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(76, 28);
            this.radioButton2.TabIndex = 28;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "タブ";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AlertCaption = "";
            this.radioButton1.AutoSize = true;
            this.radioButton1.Caption = "";
            this.radioButton1.GroupName = "MainForm";
            this.radioButton1.Location = new System.Drawing.Point(194, 177);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(100, 28);
            this.radioButton1.TabIndex = 27;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "カンマ";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            // 
            // ucLabel5
            // 
            this.ucLabel5.Location = new System.Drawing.Point(40, 175);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(371, 32);
            this.ucLabel5.TabIndex = 29;
            this.ucLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_Text = "区切り文字";
            this.ucLabel5.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_width = 150;
            // 
            // frmImportSetting
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1478, 921);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.ucLabel5);
            this.Controls.Add(this.baseButton2);
            this.Controls.Add(this.baseButton1);
            this.Controls.Add(this.dataGridView2);
            this.Controls.Add(this.dataGridView1);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.ucLabel1);
            this.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Name = "frmImportSetting";
            this.Text = "frmKenpin";
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.ucLabel1, 0);
            this.Controls.SetChildIndex(this.ucLabel2, 0);
            this.Controls.SetChildIndex(this.ucLabel3, 0);
            this.Controls.SetChildIndex(this.dataGridView1, 0);
            this.Controls.SetChildIndex(this.dataGridView2, 0);
            this.Controls.SetChildIndex(this.baseButton1, 0);
            this.Controls.SetChildIndex(this.baseButton2, 0);
            this.Controls.SetChildIndex(this.ucLabel5, 0);
            this.Controls.SetChildIndex(this.radioButton1, 0);
            this.Controls.SetChildIndex(this.radioButton2, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CtrlLib.MyControls.ucLabel ucLabel1;
        private CtrlLib.MyControls.ucLabel ucLabel2;
        private CtrlLib.MyControls.ucLabel ucLabel3;
        private CtrlLib.MyControls.DataGridView dataGridView1;
        private CtrlLib.MyControls.DataGridView dataGridView2;
        private CtrlLib.MyControls.BaseButton baseButton1;
        private CtrlLib.MyControls.BaseButton baseButton2;
        private CtrlLib.MyControls.RadioButton radioButton2;
        private CtrlLib.MyControls.RadioButton radioButton1;
        private CtrlLib.MyControls.ucLabel ucLabel5;
    }
}