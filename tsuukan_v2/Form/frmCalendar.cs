using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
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
            InitRichTextBoxStyle(doyobi);
            InitRichTextBoxStyle(nichishuku);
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
            bool hasDbRowsInMonth = false;
            try
            {
                var rows = MST.mst_calender.SELECT_ALL() ?? new List<OBJ.mst_calender>();
                string prefix = string.Format("{0:D4}/{1:D2}/", y, m);

                foreach (var r in rows)
                {
                    if (string.IsNullOrWhiteSpace(r.cal_date)) continue;
                    string key = r.cal_date.Trim().Replace('-', '/');
                    if (!key.StartsWith(prefix)) continue;

                    hasDbRowsInMonth = true;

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

            // 2b. Tháng chưa có dữ liệu trong DB -> tự chèn sẵn Thứ 7 / Chủ nhật / ngày lễ
            SeedDefaultWeekends(y, m, hasDbRowsInMonth);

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

        private HashSet<string> LoadHolidaysFromIni(int y)
        {
            var result = new HashSet<string>();
            try
            {
                string holidayPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ini", "holiday.txt");
                if (!File.Exists(holidayPath)) return result;

                foreach (string line in File.ReadAllLines(holidayPath, Encoding.GetEncoding("Shift_JIS")))
                {
                    string s = line.Trim().Replace('-', '/');
                    if (s.StartsWith(y + "/"))
                        result.Add(s);
                }
            }
            catch
            {
                // Bỏ qua nếu không có file hoặc lỗi đọc, vẫn tự chèn Chủ nhật/Thứ 7
            }
            return result;
        }

        private void SeedDefaultWeekends(int y, int m, bool hasDbRowsInMonth)
        {
            if (hasDbRowsInMonth) return;

            HashSet<string> holidays = LoadHolidaysFromIni(y);
            int totalDays = DateTime.DaysInMonth(y, m);

            for (int d = 1; d <= totalDays; d++)
            {
                DateTime dt = new DateTime(y, m, d);
                string key = dt.ToString("yyyy/MM/dd");

                if (dt.DayOfWeek == DayOfWeek.Sunday || holidays.Contains(key))
                {
                    monthPatterns[key] = "0";
                }
                else if (dt.DayOfWeek == DayOfWeek.Saturday)
                {
                    monthPatterns[key] = "2";
                }
            }
        }

        private string FormatLineWithBiko(string dateKey, string biko)
        {
            string cleanBiko = (biko ?? string.Empty).Trim();
            return string.IsNullOrEmpty(cleanBiko) ? dateKey : $"{dateKey} ({cleanBiko})";
        }

        private void InitRichTextBoxStyle(RichTextBox rtb)
        {
            if (rtb == null) return;

            rtb.DetectUrls = false;
            rtb.LanguageOption = RichTextBoxLanguageOptions.UIFonts;
            rtb.Font = new Font("MS Gothic", 10f, FontStyle.Regular);
            rtb.ForeColor = Color.Black;
        }

        private void ForceUniformStyle(RichTextBox rtb)
        {
            if (rtb == null || rtb.TextLength == 0) return;

            int start = rtb.SelectionStart;
            int len = rtb.SelectionLength;

            rtb.SelectAll();
            rtb.SelectionFont = rtb.Font;
            rtb.SelectionColor = rtb.ForeColor;

            rtb.SelectionStart = start;
            rtb.SelectionLength = len;
            rtb.SelectionFont = rtb.Font;
            rtb.SelectionColor = rtb.ForeColor;
        }

        private void SyncTextBoxesFromPatterns()
        {
            isSyncing = true;
            try
            {
                var holidays = monthPatterns
                    .Where(kv => kv.Value == "0")
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key, monthBikos.ContainsKey(kv.Key) ? monthBikos[kv.Key] : string.Empty));

                var saturdays = monthPatterns
                    .Where(kv => kv.Value == "2")
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key, monthBikos.ContainsKey(kv.Key) ? monthBikos[kv.Key] : string.Empty));

                nichishuku.Text = string.Join(Environment.NewLine, holidays);
                doyobi.Text = string.Join(Environment.NewLine, saturdays);

                ForceUniformStyle(nichishuku);
                ForceUniformStyle(doyobi);
            }
            finally
            {
                isSyncing = false;
            }
        }

        // nichishuku: cột 日/祝日 -> pattern "0", chữ đỏ trên lịch
        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;

            isSyncing = true;
            try
            {
                ForceUniformStyle(nichishuku);
            }
            finally
            {
                isSyncing = false;
            }

            ApplyTextBoxToPattern(nichishuku, "0", allowErrors: true);
        }

        // doyobi: cột 土曜日 -> pattern "2"
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;

            isSyncing = true;
            try
            {
                ForceUniformStyle(doyobi);
            }
            finally
            {
                isSyncing = false;
            }

            ApplyTextBoxToPattern(doyobi, "2", allowErrors: true);
        }

        private void ApplyTextBoxToPattern(RichTextBox rtb, string targetPattern, bool allowErrors)
        {
            ParseBox(rtb, targetPattern, out var parsed, out var errors);

            if (!allowErrors && errors.Count > 0)
                return;

            foreach (var key in monthPatterns.Keys.ToList())
            {
                if (monthPatterns[key] == targetPattern && !parsed.ContainsKey(key))
                {
                    monthPatterns[key] = "1";
                    monthBikos[key] = string.Empty;
                }
            }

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

        private void ParseBox(
            RichTextBox rtb,
            string targetPattern,
            out Dictionary<string, string> parsed,
            out List<string> errors)
        {
            parsed = new Dictionary<string, string>();
            errors = new List<string>();

            string boxLabel = targetPattern == "0" ? "日/祝日 (日・祝日欄)" : "土曜日 (土曜日欄)";
            if (rtb == null || string.IsNullOrWhiteSpace(rtb.Text)) return;

            var lines = rtb.Text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                string biko = string.Empty;
                string datePart = line;

                int openIdx = line.IndexOfAny(new[] { '(', '（' });
                if (openIdx >= 0)
                {
                    int closeIdx = line.LastIndexOfAny(new[] { ')', '）' });
                    biko = closeIdx > openIdx
                        ? line.Substring(openIdx + 1, closeIdx - openIdx - 1).Trim()
                        : line.Substring(openIdx + 1).Trim();
                    datePart = line.Substring(0, openIdx).Trim();
                }

                string normalizedDate = datePart.Replace('-', '/');

                if (normalizedDate.Length <= 5 && normalizedDate.Contains("/"))
                    normalizedDate = string.Format("{0:D4}/{1}", year, normalizedDate);

                DateTime dt;
                bool validFormat = DateTime.TryParseExact(
                    normalizedDate,
                    new[] { "yyyy/MM/dd", "yyyy/M/d" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out dt);

                if (!validFormat)
                {
                    errors.Add($"[{boxLabel}] {i + 1}行目: \"{datePart}\" は存在しない日付です（例: {year}/{month:D2}/01）。");
                    continue;
                }

                if (dt.Year != year || dt.Month != month)
                {
                    errors.Add($"[{boxLabel}] {i + 1}行目: \"{dt:yyyy/MM/dd}\" は表示中の年月（{year}/{month:D2}）と異なります。");
                    continue;
                }

                string key = dt.ToString("yyyy/MM/dd");

                // Ô Thứ 7 chỉ nhận ngày là Thứ 7; ô 日/祝日 không giới hạn thứ
                if (targetPattern == "2" && dt.DayOfWeek != DayOfWeek.Saturday)
                {
                    errors.Add($"[{boxLabel}] {i + 1}行目: \"{key}\" は土曜日ではありません。");
                    continue;
                }

                if (parsed.ContainsKey(key))
                {
                    errors.Add($"[{boxLabel}] 日付 {key} が同じ欄内で重複しています。");
                    continue;
                }

                parsed[key] = biko;
            }
        }

        private bool ValidateAllBeforeSave(
            out Dictionary<string, string> holidays,
            out Dictionary<string, string> saturdays,
            out string errorMessage)
        {
            var allErrors = new List<string>();

            ParseBox(nichishuku, "0", out holidays, out var err2);
            ParseBox(doyobi, "2", out saturdays, out var err1);

            allErrors.AddRange(err2);
            allErrors.AddRange(err1);

            var overlap = holidays.Keys.Intersect(saturdays.Keys).OrderBy(x => x).ToList();
            foreach (var dupDate in overlap)
            {
                allErrors.Add($"日付 {dupDate} が「日/祝日」と「土曜日」の両方で重複しています。");
            }

            if (allErrors.Count > 0)
            {
                errorMessage = string.Join(Environment.NewLine, allErrors);
                return false;
            }

            errorMessage = string.Empty;
            return true;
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
            if (!ValidateAllBeforeSave(out var holidays, out var saturdays, out var errorMessage))
            {
                MessageBox.Show("入力内容にエラーがあります：\n\n" + errorMessage, "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(year + "年" + month + "月のカレンダーを保存しますか？", "保存確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                foreach (var key in monthPatterns.Keys.ToList())
                {
                    monthPatterns[key] = "1";
                    monthBikos[key] = string.Empty;
                }

                foreach (var kv in holidays)
                {
                    monthPatterns[kv.Key] = "0";
                    monthBikos[kv.Key] = kv.Value;
                }

                foreach (var kv in saturdays)
                {
                    monthPatterns[kv.Key] = "2";
                    monthBikos[kv.Key] = kv.Value;
                }

                foreach (var kv in monthPatterns.OrderBy(x => x.Key))
                {
                    string calDate = kv.Key;
                    string calPattern = kv.Value;
                    string calBiko = monthBikos.ContainsKey(calDate) ? monthBikos[calDate] : string.Empty;

                    int affected;
                    if (MST.mst_calender.ExistsByDate(calDate))
                    {
                        affected = MST.mst_calender.UpdateCalendar(calDate, calPattern, calBiko);
                    }
                    else
                    {
                        affected = MST.mst_calender.InsertCalendar(calDate, calPattern);
                        if (affected > 0 && !string.IsNullOrEmpty(calBiko))
                        {
                            affected = MST.mst_calender.UpdateCalendar(calDate, calPattern, calBiko);
                        }
                    }

                    if (affected <= 0)
                        throw new Exception("保存に失敗しました: " + calDate);
                }

                SyncTextBoxesFromPatterns();
                RefreshCalendarColors();

                MessageBox.Show("保存しました。", "保存完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("保存エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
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

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}