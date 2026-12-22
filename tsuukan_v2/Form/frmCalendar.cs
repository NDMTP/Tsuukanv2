using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using MST = tsuukan_v2.MSSQL.MST;
using OBJ = tsuukan_v2.MSSQL.MST.OBJ;

namespace tsuukan_v2.Form
{
    public partial class frmCalendar : CtrlLib.MainForm
    {
        public frmCalendar()
        {
            InitializeComponent();
        }

        private int year = 2027;
        private int month = 1;
        private Label[] days;

        // Lưu pattern từng ngày trong tháng: "1" = 平日 (mặc định), "0" = 日/祝日, "2" = 土曜日
        private readonly Dictionary<string, string> monthPatterns = new Dictionary<string, string>();
        // Lưu ghi chú (cal_biko) từng ngày trong tháng
        private readonly Dictionary<string, string> monthBikos = new Dictionary<string, string>();
        // Cờ chặn vòng lặp: khi code gán .Text cho RichTextBox thì không kích hoạt ngược TextChanged
        private bool isSyncing = false;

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

            monthPatterns.Clear();
            monthBikos.Clear();

            DateTime firstDay = new DateTime(y, m, 1);
            int startPos = (int)firstDay.DayOfWeek;
            int totalDays = DateTime.DaysInMonth(y, m);

            // 1. Mặc định toàn bộ tháng là "1" (ngày thường) và biko rỗng
            for (int d = 1; d <= totalDays; d++)
            {
                string key = new DateTime(y, m, d).ToString("yyyy/MM/dd");
                monthPatterns[key] = "1";
                monthBikos[key] = string.Empty;
            }

            // 2. Đọc dữ liệu đã lưu từ DB (nếu có)
            try
            {
                var rows = MST.mst_calender.SELECT_ALL() ?? new List<OBJ.mst_calender>();
                string prefix = string.Format("{0:D4}/{1:D2}/", y, m);

                foreach (var r in rows)
                {
                    if (string.IsNullOrWhiteSpace(r.cal_date)) continue;
                    string key = r.cal_date.Trim().Replace('-', '/');
                    if (!key.StartsWith(prefix)) continue;

                    string p = (r.cal_pattern ?? "1").Trim();
                    if (p == "0" || p == "1" || p == "2")
                        monthPatterns[key] = p;

                    monthBikos[key] = (r.cal_biko ?? string.Empty).Trim();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("カレンダー読み込みエラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // 3. Đổ số ngày lên Label
            int currentDay = 1;
            for (int i = 0; i < days.Length; i++)
            {
                if (i < startPos || currentDay > totalDays)
                {
                    days[i].Text = "";
                    days[i].Tag = null;
                    days[i].BackColor = Color.FromArgb(255, 255, 255);
                    days[i].ForeColor = Color.Black;
                }
                else
                {
                    DateTime dt = new DateTime(y, m, currentDay);
                    days[i].Text = currentDay.ToString();
                    days[i].Tag = dt;
                    currentDay++;
                }
            }

            // 4. Đổ 2 RichTextBox từ monthPatterns + monthBikos (có cờ tránh lặp TextChanged)
            SyncTextBoxesFromPatterns();
            RefreshCalendarColors();
        }

        private string FormatLineWithBiko(string dateKey)
        {
            string biko = monthBikos.ContainsKey(dateKey) ? monthBikos[dateKey] : string.Empty;
            return string.IsNullOrWhiteSpace(biko) ? dateKey : $"{dateKey} ({biko})";
        }

        private void SyncTextBoxesFromPatterns()
        {
            isSyncing = true;
            try
            {
                var holidays = monthPatterns
                    .Where(kv => kv.Value == "0")
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key));

                var saturdays = monthPatterns
                    .Where(kv => kv.Value == "2")
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key));

                richTextBox2.Text = string.Join(Environment.NewLine, holidays);
                richTextBox1.Text = string.Join(Environment.NewLine, saturdays);
            }
            finally
            {
                isSyncing = false;
            }
        }

        // richTextBox2: cột 日/祝日 -> pattern "0", chữ đỏ trên lịch
        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;
            ApplyTextBoxToPattern(richTextBox2, "0");
        }

        // richTextBox1: cột 土曜日 -> pattern "2"
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;
            ApplyTextBoxToPattern(richTextBox1, "2");
        }

        private void ApplyTextBoxToPattern(RichTextBox rtb, string targetPattern)
        {
            var parsed = ParseDatesWithBiko(rtb);

            // Trả các ngày từng mang pattern này nhưng đã bị xóa khỏi ô về "1" và xóa biko
            foreach (var key in monthPatterns.Keys.ToList())
            {
                if (monthPatterns[key] == targetPattern && !parsed.ContainsKey(key))
                {
                    monthPatterns[key] = "1";
                    monthBikos[key] = string.Empty;
                }
            }

            // Gán pattern + biko mới cho các ngày hợp lệ đang có trong ô
            foreach (var kv in parsed)
            {
                if (monthPatterns.ContainsKey(kv.Key))
                {
                    monthPatterns[kv.Key] = targetPattern;
                    monthBikos[kv.Key] = kv.Value;
                }
            }

            RefreshCalendarColors();
        }

        private Dictionary<string, string> ParseDatesWithBiko(RichTextBox rtb)
        {
            var result = new Dictionary<string, string>();
            if (rtb == null || string.IsNullOrWhiteSpace(rtb.Text)) return result;

            var lines = rtb.Text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var rawLine in lines)
            {
                string line = rawLine.Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string biko = string.Empty;
                string datePart = line;

                // Tách phần trong ngoặc (...) hoặc （...） làm cal_biko
                int openIdx = line.IndexOfAny(new[] { '(', '（' });
                if (openIdx >= 0)
                {
                    int closeIdx = line.LastIndexOfAny(new[] { ')', '）' });
                    if (closeIdx > openIdx)
                    {
                        biko = line.Substring(openIdx + 1, closeIdx - openIdx - 1).Trim();
                    }
                    else
                    {
                        biko = line.Substring(openIdx + 1).Trim();
                    }
                    datePart = line.Substring(0, openIdx).Trim();
                }

                string s = datePart.Replace('-', '/');
                if (s.Length <= 5 && s.Contains("/"))
                    s = string.Format("{0:D4}/{1}", year, s);

                if (DateTime.TryParseExact(s, "yyyy/MM/dd", CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out DateTime dt))
                {
                    result[dt.ToString("yyyy/MM/dd")] = biko;
                }
            }
            return result;
        }

        private void RefreshCalendarColors()
        {
            foreach (var lbl in days)
            {
                if (!(lbl.Tag is DateTime dt)) continue;
                string key = dt.ToString("yyyy/MM/dd");
                string p = monthPatterns.ContainsKey(key) ? monthPatterns[key] : "1";

                if (p == "0")
                {
                    lbl.BackColor = Color.FromArgb(252, 228, 228);
                    lbl.ForeColor = Color.Red;
                }
                else if (p == "2")
                {
                    lbl.BackColor = Color.FromArgb(250, 236, 199);
                    lbl.ForeColor = Color.Black;
                }
                else
                {
                    lbl.BackColor = Color.FromArgb(255, 255, 255);
                    lbl.ForeColor = Color.Black;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(year + "年" + month + "月のカレンダーを保存しますか？", "保存確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                // Đồng bộ lần cuối từ cả 2 RichTextBox trước khi lưu
                ApplyTextBoxToPattern(richTextBox2, "0");
                ApplyTextBoxToPattern(richTextBox1, "2");

                foreach (var kv in monthPatterns.OrderBy(x => x.Key))
                {
                    string calDate = kv.Key;
                    string calPattern = kv.Value;
                    string calBiko = monthBikos.ContainsKey(calDate) ? monthBikos[calDate] : string.Empty;

                    int affected;
                    if (MST.mst_calender.ExistsByDate(calDate))
                    {
                        affected = UpdateCalendar(calDate, calPattern, calBiko);
                    }
                    else
                    {
                        affected = MST.mst_calender.InsertCalendar(calDate, calPattern);
                        if (affected > 0 && !string.IsNullOrEmpty(calBiko))
                        {
                            UpdateCalendar(calDate, calPattern, calBiko);
                        }
                    }

                    if (affected <= 0)
                        throw new Exception("保存に失敗しました: " + calDate);
                }

                MessageBox.Show("保存しました。", "保存完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int UpdateCalendar(string calDate, string calPattern, string calBiko)
        {
            var query = new StringBuilder();
            query.AppendLine("UPDATE mst_calender");
            query.AppendLine(" SET cal_pattern = @cal_pattern");
            query.AppendLine("    ,cal_biko    = @cal_biko");
            query.AppendLine(" WHERE cal_date = @cal_date");

            var prm = new List<SqlParameter>
            {
                new SqlParameter("@cal_pattern", calPattern),
                new SqlParameter("@cal_biko", calBiko ?? string.Empty),
                new SqlParameter("@cal_date", calDate)
            };

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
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

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }
    }
}