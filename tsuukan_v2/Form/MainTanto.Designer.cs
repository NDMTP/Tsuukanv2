
namespace tsuukan_v2.Form
{
    partial class MainTanto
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
            this.btn_person1 = new System.Windows.Forms.Button();
            this.btn_person2 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.pnHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnHeader
            // 
            this.pnHeader.Size = new System.Drawing.Size(1350, 45);
            // 
            // ucFunction1
            // 
            this.ucFunction1.Location = new System.Drawing.Point(0, 606);
            this.ucFunction1.Size = new System.Drawing.Size(1350, 90);
            // 
            // btn_person1
            // 
            this.btn_person1.BackColor = System.Drawing.Color.Transparent;
            this.btn_person1.Font = new System.Drawing.Font("MS Gothic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btn_person1.Location = new System.Drawing.Point(12, 63);
            this.btn_person1.Name = "btn_person1";
            this.btn_person1.Size = new System.Drawing.Size(278, 114);
            this.btn_person1.TabIndex = 9;
            this.btn_person1.Text = "名前1";
            this.btn_person1.UseVisualStyleBackColor = false;
            this.btn_person1.Visible = false;
            // 
            // btn_person2
            // 
            this.btn_person2.BackColor = System.Drawing.Color.Transparent;
            this.btn_person2.Font = new System.Drawing.Font("MS Gothic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.btn_person2.Location = new System.Drawing.Point(347, 63);
            this.btn_person2.Name = "btn_person2";
            this.btn_person2.Size = new System.Drawing.Size(278, 114);
            this.btn_person2.TabIndex = 10;
            this.btn_person2.Text = "名前1";
            this.btn_person2.UseVisualStyleBackColor = false;
            this.btn_person2.Visible = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.Font = new System.Drawing.Font("MS Gothic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.button2.Location = new System.Drawing.Point(681, 63);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(297, 114);
            this.button2.TabIndex = 11;
            this.button2.Text = "名前1";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Visible = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.Font = new System.Drawing.Font("MS Gothic", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.button3.Location = new System.Drawing.Point(1034, 63);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(278, 114);
            this.button3.TabIndex = 12;
            this.button3.Text = "名前1";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Visible = false;
            // 
            // MainTanto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1350, 719);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.btn_person2);
            this.Controls.Add(this.btn_person1);
            this.Name = "MainTanto";
            this.Text = "maintanto";
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.Controls.SetChildIndex(this.btn_person1, 0);
            this.Controls.SetChildIndex(this.btn_person2, 0);
            this.Controls.SetChildIndex(this.button2, 0);
            this.Controls.SetChildIndex(this.button3, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.Button btn_person1;
        internal System.Windows.Forms.Button btn_person2;
        internal System.Windows.Forms.Button button2;
        internal System.Windows.Forms.Button button3;
    }
}