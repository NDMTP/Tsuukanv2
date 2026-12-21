namespace tsuukan_v2.Forms
{
    partial class MainForm
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnl_jisseki = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_check4 = new CtrlLib.MyControls.Label();
            this.lbl_check3 = new CtrlLib.MyControls.Label();
            this.lbl_check2 = new CtrlLib.MyControls.Label();
            this.lbl_time4 = new CtrlLib.MyControls.Label();
            this.lbl_time3 = new CtrlLib.MyControls.Label();
            this.label2 = new CtrlLib.MyControls.Label();
            this.lbl_time1 = new CtrlLib.MyControls.Label();
            this.lbl_time2 = new CtrlLib.MyControls.Label();
            this.lbl_checkTime1 = new CtrlLib.MyControls.Label();
            this.lbl_checkTime2 = new CtrlLib.MyControls.Label();
            this.lbl_checkTime3 = new CtrlLib.MyControls.Label();
            this.lbl_checkTime4 = new CtrlLib.MyControls.Label();
            this.label3 = new CtrlLib.MyControls.Label();
            this.label1 = new CtrlLib.MyControls.Label();
            this.lbl_check1 = new CtrlLib.MyControls.Label();
            this.pnl_todayTanto = new System.Windows.Forms.TableLayoutPanel();
            this.lbl_tanto = new CtrlLib.MyControls.Label();
            this.label = new CtrlLib.MyControls.Label();
            this.lbl_DateTimeNow = new CtrlLib.MyControls.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.timer2 = new System.Windows.Forms.Timer(this.components);
            this.lbl_oshiraseMessage = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_jissekiLog_click = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_tanto_click = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_dairiTop = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_dairiBottom = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_yoteiMessage = new tsuukan_v2.Controls.RoundedLabel();
            this.lbl_nextTime = new tsuukan_v2.Controls.RoundedLabel();
            this.pnHeader.SuspendLayout();
            this.pnl_jisseki.SuspendLayout();
            this.pnl_todayTanto.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnHeader
            // 
            this.pnHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.pnHeader.Controls.Add(this.lbl_DateTimeNow);
            this.pnHeader.Size = new System.Drawing.Size(1350, 52);
            this.pnHeader.Controls.SetChildIndex(this.lblScreenName, 0);
            this.pnHeader.Controls.SetChildIndex(this.lbl_DateTimeNow, 0);
            // 
            // lblScreenName
            // 
            this.lblScreenName.Font = new System.Drawing.Font("MS Gothic", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.lblScreenName.Padding = new System.Windows.Forms.Padding(20, 13, 0, 0);
            this.lblScreenName.Size = new System.Drawing.Size(163, 46);
            // 
            // ucFunction1
            // 
            this.ucFunction1.Location = new System.Drawing.Point(0, 696);
            this.ucFunction1.Size = new System.Drawing.Size(1350, 0);
            // 
            // pnl_jisseki
            // 
            this.pnl_jisseki.BackColor = System.Drawing.Color.MidnightBlue;
            this.pnl_jisseki.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.pnl_jisseki.ColumnCount = 5;
            this.pnl_jisseki.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 46.53938F));
            this.pnl_jisseki.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 53.46062F));
            this.pnl_jisseki.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 249F));
            this.pnl_jisseki.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 261F));
            this.pnl_jisseki.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 267F));
            this.pnl_jisseki.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 147F));
            this.pnl_jisseki.Controls.Add(this.lbl_check4, 4, 1);
            this.pnl_jisseki.Controls.Add(this.lbl_check3, 3, 1);
            this.pnl_jisseki.Controls.Add(this.lbl_check2, 2, 1);
            this.pnl_jisseki.Controls.Add(this.lbl_time4, 4, 0);
            this.pnl_jisseki.Controls.Add(this.lbl_time3, 3, 0);
            this.pnl_jisseki.Controls.Add(this.label2, 0, 1);
            this.pnl_jisseki.Controls.Add(this.lbl_time1, 1, 0);
            this.pnl_jisseki.Controls.Add(this.lbl_time2, 2, 0);
            this.pnl_jisseki.Controls.Add(this.lbl_checkTime1, 1, 2);
            this.pnl_jisseki.Controls.Add(this.lbl_checkTime2, 2, 2);
            this.pnl_jisseki.Controls.Add(this.lbl_checkTime3, 3, 2);
            this.pnl_jisseki.Controls.Add(this.lbl_checkTime4, 4, 2);
            this.pnl_jisseki.Controls.Add(this.label3, 0, 2);
            this.pnl_jisseki.Controls.Add(this.label1, 0, 0);
            this.pnl_jisseki.Controls.Add(this.lbl_check1, 1, 1);
            this.pnl_jisseki.Location = new System.Drawing.Point(86, 383);
            this.pnl_jisseki.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_jisseki.Name = "pnl_jisseki";
            this.pnl_jisseki.RowCount = 3;
            this.pnl_jisseki.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.4382F));
            this.pnl_jisseki.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.5618F));
            this.pnl_jisseki.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 50F));
            this.pnl_jisseki.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.pnl_jisseki.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.pnl_jisseki.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.pnl_jisseki.Size = new System.Drawing.Size(1197, 163);
            this.pnl_jisseki.TabIndex = 0;
            // 
            // lbl_check4
            // 
            this.lbl_check4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_check4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_check4.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_check4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_check4.Location = new System.Drawing.Point(928, 55);
            this.lbl_check4.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_check4.Name = "lbl_check4";
            this.lbl_check4.Size = new System.Drawing.Size(268, 55);
            this.lbl_check4.TabIndex = 16;
            this.lbl_check4.Text = "担当";
            this.lbl_check4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_check3
            // 
            this.lbl_check3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_check3.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_check3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_check3.Location = new System.Drawing.Point(666, 55);
            this.lbl_check3.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_check3.Name = "lbl_check3";
            this.lbl_check3.Size = new System.Drawing.Size(261, 55);
            this.lbl_check3.TabIndex = 15;
            this.lbl_check3.Text = "担当";
            this.lbl_check3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_check2
            // 
            this.lbl_check2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_check2.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_check2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_check2.Location = new System.Drawing.Point(416, 55);
            this.lbl_check2.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_check2.Name = "lbl_check2";
            this.lbl_check2.Size = new System.Drawing.Size(249, 55);
            this.lbl_check2.TabIndex = 14;
            this.lbl_check2.Text = "担当";
            this.lbl_check2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_time4
            // 
            this.lbl_time4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_time4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(214)))), ((int)(((byte)(254)))));
            this.lbl_time4.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_time4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_time4.Location = new System.Drawing.Point(928, 1);
            this.lbl_time4.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_time4.Name = "lbl_time4";
            this.lbl_time4.Size = new System.Drawing.Size(268, 53);
            this.lbl_time4.TabIndex = 6;
            this.lbl_time4.Text = "17:30";
            this.lbl_time4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_time3
            // 
            this.lbl_time3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(214)))), ((int)(((byte)(254)))));
            this.lbl_time3.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_time3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_time3.Location = new System.Drawing.Point(666, 1);
            this.lbl_time3.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_time3.Name = "lbl_time3";
            this.lbl_time3.Size = new System.Drawing.Size(261, 53);
            this.lbl_time3.TabIndex = 5;
            this.lbl_time3.Text = "15:20";
            this.lbl_time3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.label2.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(1, 55);
            this.label2.Margin = new System.Windows.Forms.Padding(0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(192, 55);
            this.label2.TabIndex = 1;
            this.label2.Text = "実施者";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_time1
            // 
            this.lbl_time1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(214)))), ((int)(((byte)(254)))));
            this.lbl_time1.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_time1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_time1.Location = new System.Drawing.Point(194, 1);
            this.lbl_time1.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_time1.Name = "lbl_time1";
            this.lbl_time1.Size = new System.Drawing.Size(221, 53);
            this.lbl_time1.TabIndex = 3;
            this.lbl_time1.Text = "09:30";
            this.lbl_time1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_time2
            // 
            this.lbl_time2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(214)))), ((int)(((byte)(254)))));
            this.lbl_time2.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_time2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_time2.Location = new System.Drawing.Point(416, 1);
            this.lbl_time2.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_time2.Name = "lbl_time2";
            this.lbl_time2.Size = new System.Drawing.Size(249, 53);
            this.lbl_time2.TabIndex = 4;
            this.lbl_time2.Text = "13:00";
            this.lbl_time2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_checkTime1
            // 
            this.lbl_checkTime1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_checkTime1.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_checkTime1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_checkTime1.Location = new System.Drawing.Point(194, 111);
            this.lbl_checkTime1.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_checkTime1.Name = "lbl_checkTime1";
            this.lbl_checkTime1.Size = new System.Drawing.Size(221, 51);
            this.lbl_checkTime1.TabIndex = 8;
            this.lbl_checkTime1.Text = "09:30";
            this.lbl_checkTime1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_checkTime2
            // 
            this.lbl_checkTime2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_checkTime2.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_checkTime2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_checkTime2.Location = new System.Drawing.Point(416, 111);
            this.lbl_checkTime2.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_checkTime2.Name = "lbl_checkTime2";
            this.lbl_checkTime2.Size = new System.Drawing.Size(249, 51);
            this.lbl_checkTime2.TabIndex = 9;
            this.lbl_checkTime2.Text = "13:00";
            this.lbl_checkTime2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_checkTime3
            // 
            this.lbl_checkTime3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_checkTime3.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_checkTime3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_checkTime3.Location = new System.Drawing.Point(666, 111);
            this.lbl_checkTime3.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_checkTime3.Name = "lbl_checkTime3";
            this.lbl_checkTime3.Size = new System.Drawing.Size(261, 51);
            this.lbl_checkTime3.TabIndex = 10;
            this.lbl_checkTime3.Text = "15:20";
            this.lbl_checkTime3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_checkTime4
            // 
            this.lbl_checkTime4.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lbl_checkTime4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_checkTime4.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_checkTime4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_checkTime4.Location = new System.Drawing.Point(928, 111);
            this.lbl_checkTime4.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_checkTime4.Name = "lbl_checkTime4";
            this.lbl_checkTime4.Size = new System.Drawing.Size(268, 51);
            this.lbl_checkTime4.TabIndex = 11;
            this.lbl_checkTime4.Text = "17:30";
            this.lbl_checkTime4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.label3.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(1, 111);
            this.label3.Margin = new System.Windows.Forms.Padding(0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(192, 51);
            this.label3.TabIndex = 2;
            this.label3.Text = "実施時間";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label3.Click += new System.EventHandler(this.label3_Click);
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.label1.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(1, 1);
            this.label1.Margin = new System.Windows.Forms.Padding(0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(192, 53);
            this.label1.TabIndex = 0;
            this.label1.Text = "通函時間";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_check1
            // 
            this.lbl_check1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.lbl_check1.Font = new System.Drawing.Font("Times New Roman", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_check1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_check1.Location = new System.Drawing.Point(194, 55);
            this.lbl_check1.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_check1.Name = "lbl_check1";
            this.lbl_check1.Size = new System.Drawing.Size(221, 55);
            this.lbl_check1.TabIndex = 13;
            this.lbl_check1.Text = "担当";
            this.lbl_check1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_todayTanto
            // 
            this.pnl_todayTanto.BackgroundImage = global::tsuukan_v2.Properties.Resources.bg;
            this.pnl_todayTanto.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pnl_todayTanto.ColumnCount = 2;
            this.pnl_todayTanto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 51.54749F));
            this.pnl_todayTanto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 48.45251F));
            this.pnl_todayTanto.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 346F));
            this.pnl_todayTanto.Controls.Add(this.lbl_tanto, 1, 0);
            this.pnl_todayTanto.Controls.Add(this.label, 0, 0);
            this.pnl_todayTanto.Location = new System.Drawing.Point(86, 568);
            this.pnl_todayTanto.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_todayTanto.Name = "pnl_todayTanto";
            this.pnl_todayTanto.RowCount = 1;
            this.pnl_todayTanto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnl_todayTanto.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.pnl_todayTanto.Size = new System.Drawing.Size(1197, 122);
            this.pnl_todayTanto.TabIndex = 16;
            this.pnl_todayTanto.Paint += new System.Windows.Forms.PaintEventHandler(this.tableLayoutPanel1_Paint);
            // 
            // lbl_tanto
            // 
            this.lbl_tanto.BackColor = System.Drawing.Color.Transparent;
            this.lbl_tanto.Font = new System.Drawing.Font("Times New Roman", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tanto.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_tanto.Location = new System.Drawing.Point(617, 0);
            this.lbl_tanto.Margin = new System.Windows.Forms.Padding(0);
            this.lbl_tanto.Name = "lbl_tanto";
            this.lbl_tanto.Size = new System.Drawing.Size(580, 120);
            this.lbl_tanto.TabIndex = 4;
            this.lbl_tanto.Text = "担当1";
            this.lbl_tanto.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label
            // 
            this.label.BackColor = System.Drawing.Color.Transparent;
            this.label.Font = new System.Drawing.Font("Times New Roman", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label.ForeColor = System.Drawing.Color.White;
            this.label.Location = new System.Drawing.Point(0, 0);
            this.label.Margin = new System.Windows.Forms.Padding(0);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(521, 120);
            this.label.TabIndex = 3;
            this.label.Text = "本日の担当";
            this.label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DateTimeNow
            // 
            this.lbl_DateTimeNow.BackColor = System.Drawing.Color.Transparent;
            this.lbl_DateTimeNow.Font = new System.Drawing.Font("Yu Gothic UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DateTimeNow.ForeColor = System.Drawing.SystemColors.Control;
            this.lbl_DateTimeNow.Location = new System.Drawing.Point(985, 0);
            this.lbl_DateTimeNow.Name = "lbl_DateTimeNow";
            this.lbl_DateTimeNow.Size = new System.Drawing.Size(362, 52);
            this.lbl_DateTimeNow.TabIndex = 3;
            this.lbl_DateTimeNow.Text = "2026年12月07日(月) 11:44";
            this.lbl_DateTimeNow.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_oshiraseMessage
            // 
            this.lbl_oshiraseMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_oshiraseMessage.BorderRadius = 12;
            this.lbl_oshiraseMessage.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_oshiraseMessage.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lbl_oshiraseMessage.Location = new System.Drawing.Point(87, 368);
            this.lbl_oshiraseMessage.Name = "lbl_oshiraseMessage";
            this.lbl_oshiraseMessage.Size = new System.Drawing.Size(630, 37);
            this.lbl_oshiraseMessage.TabIndex = 24;
            this.lbl_oshiraseMessage.Text = "●通函に行く方は自分の名前のボタンを押してください。";
            this.lbl_oshiraseMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_jissekiLog_click
            // 
            this.lbl_jissekiLog_click.BackColor = System.Drawing.Color.White;
            this.lbl_jissekiLog_click.BorderRadius = 15;
            this.lbl_jissekiLog_click.Font = new System.Drawing.Font("Times New Roman", 36F, System.Drawing.FontStyle.Bold);
            this.lbl_jissekiLog_click.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_jissekiLog_click.Location = new System.Drawing.Point(1031, 569);
            this.lbl_jissekiLog_click.Name = "lbl_jissekiLog_click";
            this.lbl_jissekiLog_click.Size = new System.Drawing.Size(251, 119);
            this.lbl_jissekiLog_click.TabIndex = 23;
            this.lbl_jissekiLog_click.Text = "履歴";
            this.lbl_jissekiLog_click.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_jissekiLog_click.Visible = false;
            // 
            // lbl_tanto_click
            // 
            this.lbl_tanto_click.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_tanto_click.BorderRadius = 10;
            this.lbl_tanto_click.Font = new System.Drawing.Font("Times New Roman", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_tanto_click.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.lbl_tanto_click.Location = new System.Drawing.Point(88, 429);
            this.lbl_tanto_click.Name = "lbl_tanto_click";
            this.lbl_tanto_click.Size = new System.Drawing.Size(484, 259);
            this.lbl_tanto_click.TabIndex = 20;
            this.lbl_tanto_click.Text = "担当";
            this.lbl_tanto_click.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_tanto_click.Visible = false;
            this.lbl_tanto_click.Click += new System.EventHandler(this.lbl_tanto_click_Click);
            // 
            // lbl_dairiTop
            // 
            this.lbl_dairiTop.BackColor = System.Drawing.Color.White;
            this.lbl_dairiTop.BorderRadius = 10;
            this.lbl_dairiTop.Font = new System.Drawing.Font("Times New Roman", 72F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_dairiTop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_dairiTop.Location = new System.Drawing.Point(799, 430);
            this.lbl_dairiTop.Name = "lbl_dairiTop";
            this.lbl_dairiTop.Size = new System.Drawing.Size(481, 260);
            this.lbl_dairiTop.TabIndex = 18;
            this.lbl_dairiTop.Text = "代理";
            this.lbl_dairiTop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_dairiTop.Visible = false;
            this.lbl_dairiTop.Click += new System.EventHandler(this.roundedLabel2_Click);
            // 
            // lbl_dairiBottom
            // 
            this.lbl_dairiBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_dairiBottom.BorderRadius = 10;
            this.lbl_dairiBottom.Location = new System.Drawing.Point(798, 429);
            this.lbl_dairiBottom.Name = "lbl_dairiBottom";
            this.lbl_dairiBottom.Size = new System.Drawing.Size(483, 262);
            this.lbl_dairiBottom.TabIndex = 17;
            this.lbl_dairiBottom.Visible = false;
            // 
            // lbl_yoteiMessage
            // 
            this.lbl_yoteiMessage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_yoteiMessage.BorderRadius = 12;
            this.lbl_yoteiMessage.Font = new System.Drawing.Font("Times New Roman", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_yoteiMessage.ForeColor = System.Drawing.SystemColors.HighlightText;
            this.lbl_yoteiMessage.Location = new System.Drawing.Point(185, 55);
            this.lbl_yoteiMessage.Name = "lbl_yoteiMessage";
            this.lbl_yoteiMessage.Size = new System.Drawing.Size(181, 37);
            this.lbl_yoteiMessage.TabIndex = 11;
            this.lbl_yoteiMessage.Text = "次回通函は";
            this.lbl_yoteiMessage.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_nextTime
            // 
            this.lbl_nextTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(214)))), ((int)(((byte)(254)))));
            this.lbl_nextTime.BorderRadius = 30;
            this.lbl_nextTime.Font = new System.Drawing.Font("Times New Roman", 250.25F, System.Drawing.FontStyle.Bold);
            this.lbl_nextTime.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(7)))), ((int)(((byte)(40)))), ((int)(((byte)(85)))));
            this.lbl_nextTime.Location = new System.Drawing.Point(87, 71);
            this.lbl_nextTime.Name = "lbl_nextTime";
            this.lbl_nextTime.Size = new System.Drawing.Size(1199, 284);
            this.lbl_nextTime.TabIndex = 10;
            this.lbl_nextTime.Text = "13:00";
            this.lbl_nextTime.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_nextTime.Click += new System.EventHandler(this.lbl_nextTime_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(240)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1350, 719);
            this.Controls.Add(this.lbl_oshiraseMessage);
            this.Controls.Add(this.lbl_jissekiLog_click);
            this.Controls.Add(this.lbl_tanto_click);
            this.Controls.Add(this.lbl_dairiTop);
            this.Controls.Add(this.lbl_dairiBottom);
            this.Controls.Add(this.pnl_todayTanto);
            this.Controls.Add(this.pnl_jisseki);
            this.Controls.Add(this.lbl_yoteiMessage);
            this.Controls.Add(this.lbl_nextTime);
            this.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.Controls.SetChildIndex(this.lbl_nextTime, 0);
            this.Controls.SetChildIndex(this.lbl_yoteiMessage, 0);
            this.Controls.SetChildIndex(this.pnl_jisseki, 0);
            this.Controls.SetChildIndex(this.pnl_todayTanto, 0);
            this.Controls.SetChildIndex(this.lbl_dairiBottom, 0);
            this.Controls.SetChildIndex(this.lbl_dairiTop, 0);
            this.Controls.SetChildIndex(this.lbl_tanto_click, 0);
            this.Controls.SetChildIndex(this.lbl_jissekiLog_click, 0);
            this.Controls.SetChildIndex(this.lbl_oshiraseMessage, 0);
            this.Controls.SetChildIndex(this.pnHeader, 0);
            this.Controls.SetChildIndex(this.ucFunction1, 0);
            this.pnHeader.ResumeLayout(false);
            this.pnHeader.PerformLayout();
            this.pnl_jisseki.ResumeLayout(false);
            this.pnl_todayTanto.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Controls.RoundedLabel lbl_nextTime;
        private Controls.RoundedLabel lbl_yoteiMessage;
        private System.Windows.Forms.TableLayoutPanel pnl_jisseki;
        private CtrlLib.MyControls.Label label1;
        private CtrlLib.MyControls.Label label3;
        private CtrlLib.MyControls.Label label2;
        private CtrlLib.MyControls.Label lbl_time1;
        private CtrlLib.MyControls.Label lbl_time4;
        private CtrlLib.MyControls.Label lbl_time3;
        private CtrlLib.MyControls.Label lbl_time2;
        private System.Windows.Forms.TableLayoutPanel pnl_todayTanto;
        private CtrlLib.MyControls.Label lbl_check4;
        private CtrlLib.MyControls.Label lbl_check3;
        private CtrlLib.MyControls.Label lbl_check2;
        private CtrlLib.MyControls.Label lbl_check1;
        private CtrlLib.MyControls.Label lbl_checkTime1;
        private CtrlLib.MyControls.Label lbl_checkTime2;
        private CtrlLib.MyControls.Label lbl_checkTime3;
        private CtrlLib.MyControls.Label lbl_checkTime4;
        private CtrlLib.MyControls.Label label;
        private CtrlLib.MyControls.Label lbl_tanto;
        private CtrlLib.MyControls.Label lbl_DateTimeNow;
        private Controls.RoundedLabel lbl_dairiBottom;
        private Controls.RoundedLabel lbl_dairiTop;
        private Controls.RoundedLabel lbl_tanto_click;
        private Controls.RoundedLabel lbl_jissekiLog_click;
        private Controls.RoundedLabel lbl_oshiraseMessage;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Timer timer2;
    }
}

