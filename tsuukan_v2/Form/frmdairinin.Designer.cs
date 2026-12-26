
namespace tsuukan_v2.Form
{
    partial class frmdairinin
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
            this.txt_score = new CtrlLib.MyControls.BaseTextBox();
            this.txt_tantoid = new CtrlLib.MyControls.BaseTextBox();
            this.txt_tantomei = new CtrlLib.MyControls.BaseTextBox();
            this.label5 = new CtrlLib.MyControls.Label();
            this.label4 = new CtrlLib.MyControls.Label();
            this.label2 = new CtrlLib.MyControls.Label();
            this.label1 = new CtrlLib.MyControls.Label();
            this.txt_biko = new CtrlLib.MyControls.BaseTextBox();
            this.btn_delete = new CtrlLib.MyControls.BaseButton();
            this.btn_update = new CtrlLib.MyControls.BaseButton();
            this.btn_add = new CtrlLib.MyControls.BaseButton();
            this.btn_close = new System.Windows.Forms.Button();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label6 = new CtrlLib.MyControls.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pnHeader.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // pnHeader
            // 
            this.pnHeader.Size = new System.Drawing.Size(935, 45);
            // 
            // lblScreenName
            // 
            this.lblScreenName.Size = new System.Drawing.Size(162, 33);
            this.lblScreenName.Text = "■代理人設定";
            // 
            // ucFunction1
            // 
            this.ucFunction1.Location = new System.Drawing.Point(0, 570);
            this.ucFunction1.Size = new System.Drawing.Size(935, 90);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.White;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel2.Controls.Add(this.txt_score);
            this.panel2.Controls.Add(this.txt_tantoid);
            this.panel2.Controls.Add(this.txt_tantomei);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Controls.Add(this.label1);
            this.panel2.Controls.Add(this.txt_biko);
            this.panel2.Controls.Add(this.btn_delete);
            this.panel2.Controls.Add(this.btn_update);
            this.panel2.Controls.Add(this.btn_add);
            this.panel2.Controls.Add(this.btn_close);
            this.panel2.Controls.Add(this.panel3);
            this.panel2.Location = new System.Drawing.Point(12, 62);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(911, 215);
            this.panel2.TabIndex = 9;
            // 
            // txt_score
            // 
            this.txt_score.Caption = null;
            this.txt_score.Location = new System.Drawing.Point(610, 80);
            this.txt_score.Name = "txt_score";
            this.txt_score.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_score.Size = new System.Drawing.Size(223, 19);
            this.txt_score.TabIndex = 34;
            // 
            // txt_tantoid
            // 
            this.txt_tantoid.Caption = null;
            this.txt_tantoid.Location = new System.Drawing.Point(14, 80);
            this.txt_tantoid.Name = "txt_tantoid";
            this.txt_tantoid.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_tantoid.Size = new System.Drawing.Size(223, 19);
            this.txt_tantoid.TabIndex = 33;
            // 
            // txt_tantomei
            // 
            this.txt_tantomei.Caption = null;
            this.txt_tantomei.Location = new System.Drawing.Point(276, 80);
            this.txt_tantomei.Name = "txt_tantomei";
            this.txt_tantomei.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_tantomei.Size = new System.Drawing.Size(287, 19);
            this.txt_tantomei.TabIndex = 32;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.White;
            this.label5.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label5.Location = new System.Drawing.Point(13, 110);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 15);
            this.label5.TabIndex = 31;
            this.label5.Text = "備考";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.White;
            this.label4.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label4.Location = new System.Drawing.Point(607, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(35, 15);
            this.label4.TabIndex = 30;
            this.label4.Text = "スコア";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.White;
            this.label2.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label2.Location = new System.Drawing.Point(273, 60);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(55, 15);
            this.label2.TabIndex = 29;
            this.label2.Text = "担当者名";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.White;
            this.label1.Font = new System.Drawing.Font("Yu Gothic UI Semibold", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label1.Location = new System.Drawing.Point(12, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 15);
            this.label1.TabIndex = 28;
            this.label1.Text = "担当者ID";
            // 
            // txt_biko
            // 
            this.txt_biko.Caption = null;
            this.txt_biko.Location = new System.Drawing.Point(14, 129);
            this.txt_biko.Name = "txt_biko";
            this.txt_biko.PasteType = CtrlLib.MyControls.PasteTypes.RangeAndRemove;
            this.txt_biko.Size = new System.Drawing.Size(855, 21);
            this.txt_biko.TabIndex = 23;
            // 
            // btn_delete
            // 
            this.btn_delete.Caption = null;
            this.btn_delete.Location = new System.Drawing.Point(297, 167);
            this.btn_delete.Name = "btn_delete";
            this.btn_delete.Size = new System.Drawing.Size(130, 30);
            this.btn_delete.TabIndex = 22;
            this.btn_delete.Text = "🗑 削除 ";
            this.btn_delete.UseVisualStyleBackColor = true;
            this.btn_delete.Click += new System.EventHandler(this.btn_delete_Click);
            // 
            // btn_update
            // 
            this.btn_update.Caption = null;
            this.btn_update.Location = new System.Drawing.Point(156, 166);
            this.btn_update.Name = "btn_update";
            this.btn_update.Size = new System.Drawing.Size(130, 30);
            this.btn_update.TabIndex = 21;
            this.btn_update.Text = "✎ 編集更新";
            this.btn_update.UseVisualStyleBackColor = true;
            this.btn_update.Click += new System.EventHandler(this.btn_update_Click);
            // 
            // btn_add
            // 
            this.btn_add.Caption = null;
            this.btn_add.Location = new System.Drawing.Point(14, 165);
            this.btn_add.Name = "btn_add";
            this.btn_add.Size = new System.Drawing.Size(130, 30);
            this.btn_add.TabIndex = 20;
            this.btn_add.Text = "+ 新規追加";
            this.btn_add.UseVisualStyleBackColor = true;
            this.btn_add.Click += new System.EventHandler(this.btn_add_Click);
            // 
            // btn_close
            // 
            this.btn_close.Location = new System.Drawing.Point(775, 163);
            this.btn_close.Name = "btn_close";
            this.btn_close.Size = new System.Drawing.Size(94, 30);
            this.btn_close.TabIndex = 19;
            this.btn_close.Text = "➜] 閉じる";
            this.btn_close.UseVisualStyleBackColor = true;
            this.btn_close.Click += new System.EventHandler(this.btn_close_Click);
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.panel3.Controls.Add(this.label6);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(1033, 42);
            this.panel3.TabIndex = 0;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.label6.Font = new System.Drawing.Font("Yu Gothic UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.label6.Location = new System.Drawing.Point(10, 7);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(112, 25);
            this.label6.TabIndex = 32;
            this.label6.Text = "代理人情報 ";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(12, 293);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(911, 256);
            this.panel1.TabIndex = 10;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.Color.White;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dataGridView1.Location = new System.Drawing.Point(0, 0);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.ReadOnly = true;
            this.dataGridView1.RowTemplate.Height = 21;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(911, 256);
            this.dataGridView1.TabIndex = 0;
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.dataGridView1_SelectionChanged);
            // 
            // frmdairinin
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(935, 683);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Name = "frmdairinin";
            this.Text = "frmdairinin";
            this.Load += new System.EventHandler(this.frmdairinin_Load);
            this.Controls.SetChildIndex(this.panel2, 0);
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.panel1, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel2;
        private CtrlLib.MyControls.BaseTextBox txt_score;
        private CtrlLib.MyControls.BaseTextBox txt_tantoid;
        private CtrlLib.MyControls.BaseTextBox txt_tantomei;
        private CtrlLib.MyControls.Label label5;
        private CtrlLib.MyControls.Label label4;
        private CtrlLib.MyControls.Label label2;
        private CtrlLib.MyControls.Label label1;
        private CtrlLib.MyControls.BaseTextBox txt_biko;
        private CtrlLib.MyControls.BaseButton btn_delete;
        private CtrlLib.MyControls.BaseButton btn_update;
        private CtrlLib.MyControls.BaseButton btn_add;
        private System.Windows.Forms.Button btn_close;
        private System.Windows.Forms.Panel panel3;
        private CtrlLib.MyControls.Label label6;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
    }
}