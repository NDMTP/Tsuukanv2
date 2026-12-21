
namespace tsuukan_v2.Form
{
    partial class frmtanto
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
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_close = new CtrlLib.MyControls.BaseButton();
            this.btn_delele = new CtrlLib.MyControls.BaseButton();
            this.btn_update = new CtrlLib.MyControls.BaseButton();
            this.txt_biko = new CtrlLib.MyControls.BaseTextBox();
            this.txt_filename = new CtrlLib.MyControls.Label();
            this.btn_on = new CtrlLib.MyControls.BaseButton();
            this.txt_tanto2 = new CtrlLib.MyControls.BaseTextBox();
            this.txt_tanto1 = new CtrlLib.MyControls.BaseTextBox();
            this.備考 = new CtrlLib.MyControls.Label();
            this.音声通知ファイル = new CtrlLib.MyControls.Label();
            this.担当者2 = new CtrlLib.MyControls.Label();
            this.cbx_day = new CtrlLib.MyControls.ucComboBox();
            this.担当者1 = new CtrlLib.MyControls.Label();
            this.曜日 = new CtrlLib.MyControls.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new CtrlLib.MyControls.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnHeader.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnHeader
            // 
            this.pnHeader.Size = new System.Drawing.Size(978, 45);
            // 
            // ucFunction1
            // 
            this.ucFunction1.Location = new System.Drawing.Point(0, 509);
            this.ucFunction1.Size = new System.Drawing.Size(978, 90);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.btn_close);
            this.panel2.Controls.Add(this.btn_delele);
            this.panel2.Controls.Add(this.btn_update);
            this.panel2.Controls.Add(this.txt_biko);
            this.panel2.Controls.Add(this.txt_filename);
            this.panel2.Controls.Add(this.btn_on);
            this.panel2.Controls.Add(this.txt_tanto2);
            this.panel2.Controls.Add(this.txt_tanto1);
            this.panel2.Controls.Add(this.備考);
            this.panel2.Controls.Add(this.音声通知ファイル);
            this.panel2.Controls.Add(this.担当者2);
            this.panel2.Controls.Add(this.cbx_day);
            this.panel2.Controls.Add(this.担当者1);
            this.panel2.Controls.Add(this.曜日);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(12, 62);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(957, 211);
            this.panel2.TabIndex = 9;
            // 
            // btn_close
            // 
            this.btn_close.Caption = null;
            this.btn_close.Location = new System.Drawing.Point(818, 168);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(111, 32);
            this.btn_close.TabIndex = 28;
            this.btn_close.Text = "➜] 閉じる";
            this.btn_close.UseVisualStyleBackColor = true;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // btn_delele
            // 
            this.btn_delele.Caption = null;
            this.btn_delele.Location = new System.Drawing.Point(156, 168);
            this.btn_delele.Name = "btn_delele";
            this.btn_delele.Size = new System.Drawing.Size(137, 30);
            this.btn_delele.TabIndex = 27;
            this.btn_delele.Text = "🗑 削除 ";
            this.btn_delele.UseVisualStyleBackColor = true;
            this.btn_delele.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.Caption = null;
            this.btn_update.Location = new System.Drawing.Point(13, 168);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(137, 30);
            this.btn_update.TabIndex = 26;
            this.btn_update.Text = "✎ 編集更新 ";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // txt_biko
            // 
            this.txt_biko.Caption = null;
            this.txt_biko.Location = new System.Drawing.Point(505, 132);
            this.txt_biko.Name = "txt_biko";
            this.txt_biko.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_biko.Size = new System.Drawing.Size(424, 22);
            this.txt_biko.TabIndex = 24;
            // 
            // txt_filename
            // 
            this.txt_filename.AutoSize = true;
            this.txt_filename.BackColor = System.Drawing.Color.White;
            this.txt_filename.Location = new System.Drawing.Point(113, 141);
            this.txt_filename.Name = "txt_filename";
            this.txt_filename.Size = new System.Drawing.Size(0, 13);
            this.txt_filename.TabIndex = 23;
            // 
            // btn_on
            // 
            this.btn_on.Caption = null;
            this.btn_on.Location = new System.Drawing.Point(13, 132);
            this.btn_on.Name = "btn_on";
            this.btn_on.Size = new System.Drawing.Size(94, 28);
            this.btn_on.TabIndex = 22;
            this.btn_on.Text = "ファイル";
            this.btn_on.UseVisualStyleBackColor = true;
            this.btn_on.Click += new System.EventHandler(this.btn_on_Click);
            // 
            // txt_tanto2
            // 
            this.txt_tanto2.Caption = null;
            this.txt_tanto2.Location = new System.Drawing.Point(650, 80);
            this.txt_tanto2.Name = "txt_tanto2";
            this.txt_tanto2.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_tanto2.Size = new System.Drawing.Size(279, 21);
            this.txt_tanto2.TabIndex = 21;
            // 
            // txt_tanto1
            // 
            this.txt_tanto1.Caption = null;
            this.txt_tanto1.Location = new System.Drawing.Point(317, 80);
            this.txt_tanto1.Name = "txt_tanto1";
            this.txt_tanto1.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_tanto1.Size = new System.Drawing.Size(284, 21);
            this.txt_tanto1.TabIndex = 20;
            // 
            // 備考
            // 
            this.備考.AutoSize = true;
            this.備考.BackColor = System.Drawing.Color.White;
            this.備考.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.備考.Location = new System.Drawing.Point(502, 112);
            this.備考.Name = "備考";
            this.備考.Size = new System.Drawing.Size(34, 17);
            this.備考.TabIndex = 11;
            this.備考.Text = "備考";
            // 
            // 音声通知ファイル
            // 
            this.音声通知ファイル.AutoSize = true;
            this.音声通知ファイル.BackColor = System.Drawing.Color.White;
            this.音声通知ファイル.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.音声通知ファイル.Location = new System.Drawing.Point(10, 112);
            this.音声通知ファイル.Name = "音声通知ファイル";
            this.音声通知ファイル.Size = new System.Drawing.Size(97, 17);
            this.音声通知ファイル.TabIndex = 9;
            this.音声通知ファイル.Text = "音声通知ファイル";
            // 
            // 担当者2
            // 
            this.担当者2.AutoSize = true;
            this.担当者2.BackColor = System.Drawing.Color.White;
            this.担当者2.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.担当者2.Location = new System.Drawing.Point(647, 60);
            this.担当者2.Name = "担当者2";
            this.担当者2.Size = new System.Drawing.Size(54, 17);
            this.担当者2.TabIndex = 7;
            this.担当者2.Text = "担当者2";
            // 
            // cbx_day
            // 
            this.cbx_day.Caption = null;
            this.cbx_day.ComboWidth = 249;
            this.cbx_day.CurrentIndex = 0;
            this.cbx_day.DropDownHeight = 106;
            this.cbx_day.DropDownWidth = 249;
            this.cbx_day.LabelVisible = false;
            this.cbx_day.Location = new System.Drawing.Point(13, 80);
            this.cbx_day.MoveFlg = false;
            this.cbx_day.Name = "cbx_day";
            this.cbx_day.SelectedIndex = -1;
            this.cbx_day.SelectedValue = "";
            this.cbx_day.Size = new System.Drawing.Size(249, 21);
            this.cbx_day.TabIndex = 6;
            // 
            // 担当者1
            // 
            this.担当者1.AutoSize = true;
            this.担当者1.BackColor = System.Drawing.Color.White;
            this.担当者1.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.担当者1.Location = new System.Drawing.Point(314, 60);
            this.担当者1.Name = "担当者1";
            this.担当者1.Size = new System.Drawing.Size(52, 17);
            this.担当者1.TabIndex = 3;
            this.担当者1.Text = "担当者1";
            // 
            // 曜日
            // 
            this.曜日.AutoSize = true;
            this.曜日.BackColor = System.Drawing.Color.White;
            this.曜日.Font = new System.Drawing.Font("Yu Gothic UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.曜日.Location = new System.Drawing.Point(10, 60);
            this.曜日.Name = "曜日";
            this.曜日.Size = new System.Drawing.Size(34, 17);
            this.曜日.TabIndex = 2;
            this.曜日.Text = "曜日";
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panel3.Controls.Add(this.label1);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1033, 42);
            this.panel3.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.Location = new System.Drawing.Point(9, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(262, 21);
            this.label1.TabIndex = 0;
            this.label1.Text = "担当者情報 編集 / 入力 (Input & Edit)";
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.White;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel4.Controls.Add(this.dataGridView1);
            this.panel4.Location = new System.Drawing.Point(12, 279);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(957, 217);
            this.panel4.TabIndex = 10;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(953, 213);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // frmtanto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(978, 622);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel2);
            this.Name = "frmtanto";
            this.Text = "frmtanto";
            this.Load += new System.EventHandler(this.frmtanto_Load);
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.panel4, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private CtrlLib.MyControls.BaseButton btn_close;
        private CtrlLib.MyControls.BaseButton btn_delele;
        private CtrlLib.MyControls.BaseButton btn_update;
        private CtrlLib.MyControls.BaseTextBox txt_biko;
        private CtrlLib.MyControls.Label txt_filename;
        private CtrlLib.MyControls.BaseButton btn_on;
        private CtrlLib.MyControls.BaseTextBox txt_tanto2;
        private CtrlLib.MyControls.BaseTextBox txt_tanto1;
        private CtrlLib.MyControls.Label 備考;
        private CtrlLib.MyControls.Label 音声通知ファイル;
        private CtrlLib.MyControls.Label 担当者2;
        private CtrlLib.MyControls.ucComboBox cbx_day;
        private CtrlLib.MyControls.Label 担当者1;
        private CtrlLib.MyControls.Label 曜日;
        private System.Windows.Forms.Panel panel3;
        private CtrlLib.MyControls.Label label1;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}