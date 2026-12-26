using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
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

        // Mặc định mở đúng năm/tháng hiện tại của hệ thống
        private int year = DateTime.Today.Year;
        private int month = DateTime.Today.Month;

        // Mảng 42 ô Label (6 tuần x 7 ngày) tương ứng lưới lịch trên Designer
        private Label[] days;

        // Pattern tổng hợp cho tháng đang xem:
        // "0" = Chủ nhật / 祝日, "1" = Ngày thường, "2" = Thứ 7, "4" = 最終出勤日 (tpt_ID=4)
        private readonly Dictionary<string, string> monthPatterns = new Dictionary<string, string>();
        private readonly Dictionary<string, string> monthBikos = new Dictionary<string, string>();

        // Cache toàn bộ 祝日 (mọi năm) để khi lưu 1 năm không làm mất dữ liệu năm khác
        private readonly Dictionary<string, string> holidayEntries = new Dictionary<string, string>();
        // Cache toàn bộ 最終出勤日 (cal_pattern = "4")
        private readonly Dictionary<string, string> lastWorkdayEntries = new Dictionary<string, string>();

        // Cờ chặn vòng lặp vô hạn khi code tự gán Text cho RichTextBox / ép lại font
        private bool isSyncing = false;
        // Cờ đánh dấu đã tải dữ liệu nền (DB + holiday.txt) ít nhất 1 lần
        private bool hasLoadedAllEntries = false;

        private void frmBase_Load(object sender, EventArgs e)
        {
            // Đồng bộ lại năm/tháng hiện tại lúc form load
            year = DateTime.Today.Year;
            month = DateTime.Today.Month;

            // Ánh xạ đúng thứ tự từ lb_00 -> lb_56 theo lưới lịch
            days = new Label[]
            {
                lb_00, lb_01, lb_02, lb_03, lb_04, lb_05, lb_06,
                lb_10, lb_11, lb_12, lb_13, lb_14, lb_15, lb_16,
                lb_20, lb_21, lb_22, lb_23, lb_24, lb_25, lb_26,
                lb_30, lb_31, lb_32, lb_33, lb_34, lb_35, lb_36,
                lb_40, lb_41, lb_42, lb_43, lb_44, lb_45, lb_46,
                lb_50, lb_51, lb_52, lb_53, lb_54, lb_55, lb_56
            };

            // Thiết lập font/style đồng nhất cho 2 ô nhập liệu
            InitRichTextBoxStyle(nichishuku);
            InitRichTextBoxStyle(rtbLastWorkday); // Ô nhập 最終出勤日

            LoadEntriesFromDbAndIni();
            LoadCalendar(year, month);
        }

        private void LoadEntriesFromDbAndIni()
        {
            holidayEntries.Clear();
            lastWorkdayEntries.Clear();

            try
            {
                var rows = MST.mst_calender.SELECT_ALL() ?? new List<OBJ.mst_calender>();
                foreach (var r in rows)
                {
                    if (string.IsNullOrWhiteSpace(r.cal_date)) continue;

                    // Chuẩn hóa ngày về dạng yyyy/MM/dd để làm key đồng nhất
                    string key = r.cal_date.Trim().Replace('-', '/');
                    string p = (r.cal_pattern ?? "1").Trim();
                    string biko = (r.cal_biko ?? string.Empty).Trim();

                    if (!DateTime.TryParseExact(key, "yyyy/MM/dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                        continue;

                    if (p == "0")
                    {
                        // Bỏ qua Chủ nhật thuần không có ghi chú để không đổ nhầm vào ô 祝日
                        if (dt.DayOfWeek != DayOfWeek.Sunday || !string.IsNullOrEmpty(biko))
                            holidayEntries[key] = biko;
                    }
                    else if (p == "4")
                    {
                        // Chỉ lấy các ngày 最終出勤日 (pattern "4")
                        lastWorkdayEntries[key] = biko;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("カレンダー読み込みエラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Bổ sung ngày lễ từ file ini/holiday.txt nếu DB chưa có
            foreach (var kv in LoadHolidaysFromIni())
            {
                if (!holidayEntries.ContainsKey(kv.Key))
                    holidayEntries[kv.Key] = kv.Value;
            }

            hasLoadedAllEntries = true;
        }

        private Dictionary<string, string> LoadHolidaysFromIni()
        {
            var result = new Dictionary<string, string>();
            try
            {
                string holidayPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ini", "holiday.txt");
                if (!File.Exists(holidayPath)) return result;

                // File holiday.txt của hệ thống Nhật thường dùng Shift_JIS
                foreach (string rawLine in File.ReadAllLines(holidayPath, Encoding.GetEncoding("Shift_JIS")))
                {
                    string line = rawLine.Trim();
                    if (string.IsNullOrEmpty(line)) continue;

                    ParseLine(line, out string datePart, out string biko);
                    string normalized = datePart.Replace('-', '/');
                    if (DateTime.TryParseExact(normalized, new[] { "yyyy/MM/dd", "yyyy/M/d" },
                        CultureInfo.InvariantCulture, DateTimeStyles.None, out var dt))
                    {
                        result[dt.ToString("yyyy/MM/dd")] = biko;
                    }
                }
            }
            catch
            {
                // Không chặn mở form nếu thiếu file hoặc lỗi đọc ini
            }
            return result;
        }

        // Tách phần ngày và phần ghi chú trong ngoặc () hoặc （）
        private static void ParseLine(string line, out string datePart, out string biko)
        {
            biko = string.Empty;
            datePart = line;

            int openIdx = line.IndexOfAny(new[] { '(', '（' });
            if (openIdx >= 0)
            {
                int closeIdx = line.LastIndexOfAny(new[] { ')', '）' });
                biko = closeIdx > openIdx
                    ? line.Substring(openIdx + 1, closeIdx - openIdx - 1).Trim()
                    : line.Substring(openIdx + 1).Trim();
                datePart = line.Substring(0, openIdx).Trim();
            }
        }

        private void LoadCalendar(int y, int m)
        {
            if (!hasLoadedAllEntries)
                LoadEntriesFromDbAndIni();

            lb_year.Text = y + "年";
            lb_month.Text = m + "月";

            // Tính lại pattern cho từng ngày trong tháng đang xem
            RebuildMonthPatternsFromEntries();

            DateTime firstDay = new DateTime(y, m, 1);
            int startPos = (int)firstDay.DayOfWeek; // 0 = Chủ nhật .. 6 = Thứ 7
            int totalDays = DateTime.DaysInMonth(y, m);

            int currentDay = 1;
            for (int i = 0; i < days.Length; i++)
            {
                if (i < startPos || currentDay > totalDays)
                {
                    // Ô trống đầu/cuối tháng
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

            // Đổ dữ liệu năm hiện tại ra 2 RichTextBox rồi tô màu lưới
            SyncTextBoxesFromEntries();
            RefreshCalendarColors();
        }

        private void RebuildMonthPatternsFromEntries()
        {
            monthPatterns.Clear();
            monthBikos.Clear();

            // Bước 1: Khởi tạo mặc định theo thứ (CN="0", T7="2", ngày thường="1")
            int totalDays = DateTime.DaysInMonth(year, month);
            for (int d = 1; d <= totalDays; d++)
            {
                DateTime dt = new DateTime(year, month, d);
                string key = dt.ToString("yyyy/MM/dd");

                if (dt.DayOfWeek == DayOfWeek.Sunday)
                    monthPatterns[key] = "0";
                else if (dt.DayOfWeek == DayOfWeek.Saturday)
                    monthPatterns[key] = "2";
                else
                    monthPatterns[key] = "1";

                monthBikos[key] = string.Empty;
            }

            // Bước 2: Ghi đè 最終出勤日 -> pattern "4"
            foreach (var kv in lastWorkdayEntries)
            {
                if (monthPatterns.ContainsKey(kv.Key))
                {
                    monthPatterns[kv.Key] = "4";
                    monthBikos[kv.Key] = kv.Value;
                }
            }

            // Bước 3: Ghi đè 祝日 -> pattern "0" (ưu tiên cao nhất trên lưới tháng)
            foreach (var kv in holidayEntries)
            {
                if (monthPatterns.ContainsKey(kv.Key))
                {
                    monthPatterns[kv.Key] = "0";
                    monthBikos[kv.Key] = kv.Value;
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

        // Ép toàn bộ đoạn text trong RichTextBox về cùng 1 font/màu, giữ lại vị trí con trỏ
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

        private void SyncTextBoxesFromEntries()
        {
            isSyncing = true;
            try
            {
                string yearPrefix = year.ToString("D4") + "/";

                // Chỉ hiển thị dữ liệu thuộc năm đang chọn trên 2 ô nhập
                var holidayLines = holidayEntries
                    .Where(kv => kv.Key.StartsWith(yearPrefix))
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key, kv.Value));

                var workdayLines = lastWorkdayEntries
                    .Where(kv => kv.Key.StartsWith(yearPrefix))
                    .OrderBy(kv => kv.Key)
                    .Select(kv => FormatLineWithBiko(kv.Key, kv.Value));

                nichishuku.Text = string.Join(Environment.NewLine, holidayLines);
                rtbLastWorkday.Text = string.Join(Environment.NewLine, workdayLines);

                ForceUniformStyle(nichishuku);
                ForceUniformStyle(rtbLastWorkday);
            }
            finally
            {
                isSyncing = false;
            }
        }

        // Thay thế dữ liệu của năm hiện tại trong cache, giữ nguyên các năm khác
        private void ReplaceEntriesForCurrentYear(Dictionary<string, string> targetStore, Dictionary<string, string> parsed)
        {
            string yearPrefix = year.ToString("D4") + "/";
            foreach (var k in targetStore.Keys.Where(x => x.StartsWith(yearPrefix)).ToList())
                targetStore.Remove(k);

            foreach (var kv in parsed)
                targetStore[kv.Key] = kv.Value;
        }

        // Preview màu ngay khi người dùng sửa ô 祝日 (chưa bật MessageBox lỗi để tránh gián đoạn gõ)
        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;

            isSyncing = true;
            try { ForceUniformStyle(nichishuku); }
            finally { isSyncing = false; }

            ParseBox(nichishuku, "祝日", out var parsed, out _);
            ReplaceEntriesForCurrentYear(holidayEntries, parsed);

            RebuildMonthPatternsFromEntries();
            RefreshCalendarColors();
        }

        // Preview màu ngay khi người dùng sửa ô 最終出勤日
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {
            if (isSyncing) return;

            isSyncing = true;
            try { ForceUniformStyle(rtbLastWorkday); }
            finally { isSyncing = false; }

            ParseBox(rtbLastWorkday, "最終出勤日", out var parsed, out _);
            ReplaceEntriesForCurrentYear(lastWorkdayEntries, parsed);

            RebuildMonthPatternsFromEntries();
            RefreshCalendarColors();
        }

        // Parse từng dòng trong RichTextBox, hỗ trợ cả yyyy/MM/dd lẫn MM/dd (tự ghép năm hiện tại)
        private void ParseBox(
            RichTextBox rtb,
            string boxLabel,
            out Dictionary<string, string> parsed,
            out List<string> errors)
        {
            parsed = new Dictionary<string, string>();
            errors = new List<string>();

            if (rtb == null || string.IsNullOrWhiteSpace(rtb.Text)) return;

            var lines = rtb.Text.Split(new[] { "\r\n", "\n", "\r" }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < lines.Length; i++)
            {
                string line = lines[i].Trim();
                if (string.IsNullOrEmpty(line)) continue;

                ParseLine(line, out string datePart, out string biko);

                string normalizedDate = datePart.Replace('-', '/');
                if (normalizedDate.Length <= 5 && normalizedDate.Contains("/"))
                    normalizedDate = string.Format("{0:D4}/{1}", year, normalizedDate);

                if (!DateTime.TryParseExact(
                    normalizedDate,
                    new[] { "yyyy/MM/dd", "yyyy/M/d" },
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime dt))
                {
                    errors.Add($"[{boxLabel}] {i + 1}行目: \"{datePart}\" は存在しない日付です（例: {year}/{month:D2}/01）。");
                    continue;
                }

                string key = dt.ToString("yyyy/MM/dd");
                if (parsed.ContainsKey(key))
                {
                    errors.Add($"[{boxLabel}] 日付 {key} が同じ欄内で重複しています。");
                    continue;
                }

                parsed[key] = biko;
            }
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
                    // Chủ nhật / 祝日: nền đỏ nhạt, chữ đỏ
                    lbl.BackColor = Color.FromArgb(252, 228, 228);
                    lbl.ForeColor = Color.Red;
                }
                else if (lastWorkdayEntries.ContainsKey(key) || p == "4")
                {
                    // 最終出勤日 (pattern "4"): nền vàng nhạt
                    lbl.BackColor = Color.FromArgb(255, 248, 214);
                    lbl.ForeColor = Color.Black;
                }
                else if (dt.DayOfWeek == DayOfWeek.Saturday || p == "2")
                {
                    // Thứ 7 mặc định (pattern "2"): nền xanh dương nhạt
                    lbl.BackColor = Color.FromArgb(233, 246, 254);
                    lbl.ForeColor = Color.Black;
                }
                else
                {
                    // Ngày thường (pattern "1"): nền trắng
                    lbl.BackColor = Color.FromArgb(255, 255, 255);
                    lbl.ForeColor = Color.Black;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate đầy đủ cả 2 ô trước khi lưu
            var allErrors = new List<string>();
            ParseBox(nichishuku, "祝日", out var holidays, out var errHoliday);
            ParseBox(rtbLastWorkday, "最終出勤日", out var workdays, out var errWorkday);

            allErrors.AddRange(errHoliday);
            allErrors.AddRange(errWorkday);

            // Chặn trùng ngày giữa 祝日 và 最終出勤日
            foreach (var dupDate in holidays.Keys.Intersect(workdays.Keys).OrderBy(x => x))
                allErrors.Add($"日付 {dupDate} が「祝日」と「最終出勤日」の両方で重複しています。");

            if (allErrors.Count > 0)
            {
                MessageBox.Show("入力内容にエラーがあります：\n\n" + string.Join(Environment.NewLine, allErrors),
                    "入力エラー", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(year + "年カレンダー（祝日・最終出勤日）を保存しますか？",
                "保存確認", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                ReplaceEntriesForCurrentYear(holidayEntries, holidays);
                ReplaceEntriesForCurrentYear(lastWorkdayEntries, workdays);

                RebuildMonthPatternsFromEntries();

                string yearPrefix = year.ToString("D4") + "/";

                // 1. Lưu toàn bộ 祝日 của năm hiện tại (pattern "0")
                foreach (var kv in holidayEntries.Where(x => x.Key.StartsWith(yearPrefix)).OrderBy(x => x.Key))
                    SaveCalendarRow(kv.Key, "0", kv.Value);

                // 2. Lưu toàn bộ 最終出勤日 của năm hiện tại (pattern "4")
                foreach (var kv in lastWorkdayEntries.Where(x => x.Key.StartsWith(yearPrefix)).OrderBy(x => x.Key))
                    SaveCalendarRow(kv.Key, "4", kv.Value);

                // 3. Lưu các ngày trong tháng đang xem theo pattern đã tính
                foreach (var kv in monthPatterns.OrderBy(x => x.Key))
                {
                    string biko = monthBikos.ContainsKey(kv.Key) ? monthBikos[kv.Key] : string.Empty;
                    SaveCalendarRow(kv.Key, kv.Value, biko);
                }

                SyncTextBoxesFromEntries();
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

        // Upsert 1 dòng vào mst_calender (có thì Update, chưa có thì Insert + Update biko nếu cần)
        private void SaveCalendarRow(string calDate, string calPattern, string calBiko)
        {
            int affected;
            if (MST.mst_calender.ExistsByDate(calDate))
            {
                affected = MST.mst_calender.UpdateCalendar(calDate, calPattern, calBiko);
            }
            else
            {
                affected = MST.mst_calender.InsertCalendar(calDate, calPattern);
                if (affected > 0 && !string.IsNullOrEmpty(calBiko))
                    affected = MST.mst_calender.UpdateCalendar(calDate, calPattern, calBiko);
            }

            if (affected <= 0)
                throw new Exception("保存に失敗しました: " + calDate);
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            month--;
            if (month < 1) { month = 12; year--; }
            LoadCalendar(year, month);
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            month++;
            if (month > 12) { month = 1; year++; }
            LoadCalendar(year, month);
        }

        private void btn_close_Click(object sender, EventArgs e) => this.Close();
    }
}