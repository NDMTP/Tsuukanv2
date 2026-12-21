using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



namespace tsuukan_v2.Form
{
    public partial class frmBase : CtrlLib.MainForm
    {
        public frmBase()
        {
            InitializeComponent();
        }

        private void labelBox1_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private int year = 2027;
        private int month = 1;
        private Label[] days;
        private void frmBase_Load(object sender, EventArgs e)
        {


            days = new Label[]
            {
                lb_00, lb_01, lb_02, lb_03, lb_04, lb_05, lb_06,
                lb_10, lb_11, lb_12, lb_13, lb_14, lb_15, lb_16,
                lb_20, lb_21, lb_22, lb_23, lb_24, lb_25, lb_26,
                lb_30, lb_31, lb_32, lb_33, lb_34, lb_35, lb_36,
                lb_40, lb_41, lb_42, lb_43, lb_44, lb_45, lb_46,
                lb_50, lb_51, lb_52, lb_53, lb_54, lb_55, lb_56
            };

            LoadCalendar(year, month);

        }
        private void LoadCalendar(int y, int m)
        {
            lb_year.Text = y + "年";
            lb_month.Text = m + "月";

            // 1. Tìm thứ của ngày mùng 1 (0 = Chủ nhật ... 6 = Thứ 7)
            DateTime firstDay = new DateTime(y, m, 1);
            int startPos = (int)firstDay.DayOfWeek;

            // 2. Lấy tổng số ngày trong tháng
            int totalDays = DateTime.DaysInMonth(y, m);

            int currentDay = 1;


            for (int i = 0; i < days.Length; i++)
            {
                // Chưa tới ngày mùng 1 hoặc đã qua ngày cuối tháng -> để trống
                if (i < startPos || currentDay > totalDays)
                {
                    days[i].Text = "";
                    days[i].BackColor = Color.FromArgb(255, 255, 255);
                    days[i].ForeColor = Color.Black;
                }
                else
                {
                    // Điền số ngày vào Label
                    days[i].Text = currentDay.ToString();

                    currentDay++;
                }
            }
        }


        private void btnPrev_Click(object sender, EventArgs e)
        {
            month--;
            if (month < 1)
            {
                month = 12;
                year--;
            }
            LoadCalendar(year, month);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            month++;
            if (month > 12)
            {
                month = 1;
                year++;
            }
            LoadCalendar(year, month);
        }
    }
}
