namespace HanyoKenpinLib.Forms
{
    partial class frmKenpinList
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
            this.dataGridView1 = new CtrlLib.MyControls.DataGridView();
            this.baseButton1 = new CtrlLib.MyControls.BaseButton();
            this.checkBox1 = new CtrlLib.MyControls.CheckBox();
            this.ucLabel5 = new CtrlLib.MyControls.ucLabel();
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
            // dataGridView1
            // 
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.DataGridColumns = null;
            this.dataGridView1.Location = new System.Drawing.Point(40, 157);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.Size = new System.Drawing.Size(1409, 668);
            this.dataGridView1.TabIndex = 20;
            // 
            // baseButton1
            // 
            this.baseButton1.Caption = null;
            this.baseButton1.Location = new System.Drawing.Point(1264, 108);
            this.baseButton1.Name = "baseButton1";
            this.baseButton1.Size = new System.Drawing.Size(169, 43);
            this.baseButton1.TabIndex = 24;
            this.baseButton1.Text = "baseButton1";
            this.baseButton1.UseVisualStyleBackColor = true;
            // 
            // checkBox1
            // 
            this.checkBox1.AlertCaption = "";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Caption = "";
            this.checkBox1.GroupName = null;
            this.checkBox1.Location = new System.Drawing.Point(40, 116);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(149, 28);
            this.checkBox1.TabIndex = 30;
            this.checkBox1.Text = "未検品のみ";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // ucLabel5
            // 
            this.ucLabel5.Font = new System.Drawing.Font("ＭＳ ゴシック", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ucLabel5.Location = new System.Drawing.Point(937, 51);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(529, 51);
            this.ucLabel5.TabIndex = 31;
            this.ucLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ucLabel5.Title_Text = "全体進捗";
            this.ucLabel5.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_width = 180;
            // 
            // frmKenpinList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1478, 921);
            this.Controls.Add(this.ucLabel5);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.baseButton1);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Name = "frmKenpinList";
            this.Text = "frmKenpin";
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.dataGridView1, 0);
            this.Controls.SetChildIndex(this.baseButton1, 0);
            this.Controls.SetChildIndex(this.checkBox1, 0);
            this.Controls.SetChildIndex(this.ucLabel5, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CtrlLib.MyControls.DataGridView dataGridView1;
        private CtrlLib.MyControls.BaseButton baseButton1;
        private CtrlLib.MyControls.CheckBox checkBox1;
        private CtrlLib.MyControls.ucLabel ucLabel5;
    }
}