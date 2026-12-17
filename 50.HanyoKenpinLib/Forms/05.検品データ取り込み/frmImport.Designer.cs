namespace HanyoKenpinLib.Forms
{
    partial class frmImport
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
            this.fileBox1 = new CtrlLib.MyControls.FileBox();
            this.ucLabel4 = new CtrlLib.MyControls.ucLabel();
            this.checkBox1 = new CtrlLib.MyControls.CheckBox();
            this.baseButton1 = new CtrlLib.MyControls.BaseButton();
            this.checkBox2 = new CtrlLib.MyControls.CheckBox();
            this.radioButton1 = new CtrlLib.MyControls.RadioButton();
            this.radioButton2 = new CtrlLib.MyControls.RadioButton();
            this.ucLabel5 = new CtrlLib.MyControls.ucLabel();
            this.pnHeader.SuspendLayout();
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
            this.ucLabel1.Location = new System.Drawing.Point(116, 173);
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
            this.ucLabel2.Location = new System.Drawing.Point(116, 211);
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
            this.ucLabel3.Location = new System.Drawing.Point(116, 251);
            this.ucLabel3.Name = "ucLabel3";
            this.ucLabel3.Size = new System.Drawing.Size(755, 30);
            this.ucLabel3.TabIndex = 17;
            this.ucLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_Text = "品名";
            this.ucLabel3.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel3.Title_width = 150;
            // 
            // fileBox1
            // 
            this.fileBox1.AllowDrop = true;
            this.fileBox1.Caption = null;
            this.fileBox1.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.fileBox1.ImeMode = System.Windows.Forms.ImeMode.Hiragana;
            this.fileBox1.InputPattern = CtrlLib.MyControls.InputPatterns.File;
            this.fileBox1.Location = new System.Drawing.Point(268, 346);
            this.fileBox1.MaxLength = 200;
            this.fileBox1.Name = "fileBox1";
            this.fileBox1.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.fileBox1.Size = new System.Drawing.Size(869, 30);
            this.fileBox1.TabIndex = 18;
            // 
            // ucLabel4
            // 
            this.ucLabel4.Location = new System.Drawing.Point(116, 346);
            this.ucLabel4.Name = "ucLabel4";
            this.ucLabel4.Size = new System.Drawing.Size(125, 30);
            this.ucLabel4.TabIndex = 19;
            this.ucLabel4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel4.Title_Text = "ファイル";
            this.ucLabel4.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel4.Title_width = 150;
            // 
            // checkBox1
            // 
            this.checkBox1.AlertCaption = "";
            this.checkBox1.AutoSize = true;
            this.checkBox1.Caption = "";
            this.checkBox1.GroupName = null;
            this.checkBox1.Location = new System.Drawing.Point(268, 401);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(293, 28);
            this.checkBox1.TabIndex = 20;
            this.checkBox1.Text = "追加で取り込みを行う。";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // baseButton1
            // 
            this.baseButton1.Caption = null;
            this.baseButton1.Location = new System.Drawing.Point(1154, 343);
            this.baseButton1.Name = "baseButton1";
            this.baseButton1.Size = new System.Drawing.Size(121, 36);
            this.baseButton1.TabIndex = 21;
            this.baseButton1.Text = "baseButton1";
            this.baseButton1.UseVisualStyleBackColor = true;
            // 
            // checkBox2
            // 
            this.checkBox2.AlertCaption = "";
            this.checkBox2.AutoSize = true;
            this.checkBox2.Caption = "";
            this.checkBox2.GroupName = null;
            this.checkBox2.Location = new System.Drawing.Point(268, 453);
            this.checkBox2.Name = "checkBox2";
            this.checkBox2.Size = new System.Drawing.Size(149, 28);
            this.checkBox2.TabIndex = 22;
            this.checkBox2.Text = "ヘッダー有";
            this.checkBox2.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            this.radioButton1.AlertCaption = null;
            this.radioButton1.AutoSize = true;
            this.radioButton1.Caption = "";
            this.radioButton1.GroupName = "MainForm";
            this.radioButton1.Location = new System.Drawing.Point(270, 508);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(100, 28);
            this.radioButton1.TabIndex = 23;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "カンマ";
            this.radioButton1.UseVisualStyleBackColor = true;
            // 
            // radioButton2
            // 
            this.radioButton2.AlertCaption = "";
            this.radioButton2.AutoSize = true;
            this.radioButton2.Caption = "";
            this.radioButton2.GroupName = "MainForm";
            this.radioButton2.Location = new System.Drawing.Point(388, 508);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(76, 28);
            this.radioButton2.TabIndex = 24;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "タブ";
            this.radioButton2.UseVisualStyleBackColor = true;
            // 
            // ucLabel5
            // 
            this.ucLabel5.Location = new System.Drawing.Point(116, 506);
            this.ucLabel5.Name = "ucLabel5";
            this.ucLabel5.Size = new System.Drawing.Size(371, 32);
            this.ucLabel5.TabIndex = 25;
            this.ucLabel5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_Text = "区切り文字";
            this.ucLabel5.Title_TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.ucLabel5.Title_width = 150;
            // 
            // frmImport
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.ClientSize = new System.Drawing.Size(1478, 921);
            this.Controls.Add(this.radioButton2);
            this.Controls.Add(this.radioButton1);
            this.Controls.Add(this.checkBox2);
            this.Controls.Add(this.baseButton1);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.fileBox1);
            this.Controls.Add(this.ucLabel4);
            this.Controls.Add(this.ucLabel3);
            this.Controls.Add(this.ucLabel2);
            this.Controls.Add(this.ucLabel1);
            this.Controls.Add(this.ucLabel5);
            this.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.Name = "frmImport";
            this.Text = "frmKenpin";
            this.Controls.SetChildIndex(this.ucLabel5, 0);
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.ucLabel1, 0);
            this.Controls.SetChildIndex(this.ucLabel2, 0);
            this.Controls.SetChildIndex(this.ucLabel3, 0);
            this.Controls.SetChildIndex(this.ucLabel4, 0);
            this.Controls.SetChildIndex(this.fileBox1, 0);
            this.Controls.SetChildIndex(this.checkBox1, 0);
            this.Controls.SetChildIndex(this.baseButton1, 0);
            this.Controls.SetChildIndex(this.checkBox2, 0);
            this.Controls.SetChildIndex(this.radioButton1, 0);
            this.Controls.SetChildIndex(this.radioButton2, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private CtrlLib.MyControls.ucLabel ucLabel1;
        private CtrlLib.MyControls.ucLabel ucLabel2;
        private CtrlLib.MyControls.ucLabel ucLabel3;
        private CtrlLib.MyControls.FileBox fileBox1;
        private CtrlLib.MyControls.ucLabel ucLabel4;
        private CtrlLib.MyControls.CheckBox checkBox1;
        private CtrlLib.MyControls.BaseButton baseButton1;
        private CtrlLib.MyControls.CheckBox checkBox2;
        private CtrlLib.MyControls.RadioButton radioButton1;
        private CtrlLib.MyControls.RadioButton radioButton2;
        private CtrlLib.MyControls.ucLabel ucLabel5;
    }
}