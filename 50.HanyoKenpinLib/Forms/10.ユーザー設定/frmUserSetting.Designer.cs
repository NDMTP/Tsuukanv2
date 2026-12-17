namespace HanyoKenpinLib.Forms
{
    partial class frmUserSetting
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
            this.stringBox1 = new CtrlLib.MyControls.StringBox();
            this.labelBox1 = new CtrlLib.MyControls.LabelBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // stringBox1
            // 
            this.stringBox1.AllowEmpty = false;
            this.stringBox1.Caption = "検品ユーザー";
            this.stringBox1.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper;
            this.stringBox1.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.stringBox1.ImeMode = System.Windows.Forms.ImeMode.Disable;
            this.stringBox1.InputPattern = CtrlLib.MyControls.InputPatterns.Code;
            this.stringBox1.Location = new System.Drawing.Point(253, 234);
            this.stringBox1.MaxLength = 10;
            this.stringBox1.Name = "stringBox1";
            this.stringBox1.PasteType = CtrlLib.MyControls.PasteTypes.Control;
            this.stringBox1.Size = new System.Drawing.Size(259, 30);
            this.stringBox1.TabIndex = 10;
            this.stringBox1.Text = "12";
            this.stringBox1.EnterKeyDown += new CtrlLib.MyControls.BaseTextBox.EnterKeyDownEventHandler(this.stringBox1_EnterKeyDown);
            // 
            // labelBox1
            // 
            this.labelBox1.AutoSize = true;
            this.labelBox1.Font = new System.Drawing.Font("ＭＳ ゴシック", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.labelBox1.Location = new System.Drawing.Point(180, 207);
            this.labelBox1.Name = "labelBox1";
            this.labelBox1.Size = new System.Drawing.Size(106, 24);
            this.labelBox1.TabIndex = 11;
            this.labelBox1.Text = "検品担当";
            // 
            // frmUserSetting
            // 
            this.ClientSize = new System.Drawing.Size(692, 626);
            this.Controls.Add(this.labelBox1);
            this.Controls.Add(this.stringBox1);
            this.Name = "frmUserSetting";
            this.Controls.SetChildIndex(this.panel1, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.stringBox1, 0);
            this.Controls.SetChildIndex(this.labelBox1, 0);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private CtrlLib.MyControls.StringBox stringBox1;
        private CtrlLib.MyControls.LabelBox labelBox1;
    }
}