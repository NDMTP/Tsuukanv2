using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MST = tsuukan_v2.MSSQL.MST;
using OBJ = tsuukan_v2.MSSQL.MST.OBJ;

namespace tsuukan_v2.Form
{
    public partial class frmtanto : CtrlLib.MainForm
    {
        private static readonly string[] DayNames =
        {
            "日曜日", "月曜日", "火曜日", "水曜日", "木曜日", "金曜日", "土曜日"
        };

        private string _selectedOriginalDay = null;
        private bool _isBindingGrid = false;
        private bool _isSanitizingTanto = false;

        public frmtanto()
        {
            InitializeComponent();

            ConfigureHalfWidthDigitsOnly(txt_tanto1);
            ConfigureHalfWidthDigitsOnly(txt_tanto2);
        }

        private void frmtanto_Load(object sender, EventArgs e)
        {
            LoadDaysToComboBox();
            LoadTantoGrid();
        }

        private void ConfigureHalfWidthDigitsOnly(TextBox tb)
        {
            if (tb == null) return;
            tb.ImeMode = ImeMode.Disable;
            tb.KeyPress += HalfWidthDigits_KeyPress;
            tb.TextChanged += HalfWidthDigits_TextChanged;
        }

        private static bool IsHalfWidthDigitsOnly(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.All(c => c >= '0' && c <= '9');
        }

        private void HalfWidthDigits_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

        private void HalfWidthDigits_TextChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid || _isSanitizingTanto) return;

            var tb = sender as TextBox;
            if (tb == null) return;

            string current = tb.Text;
            string filtered = new string(current.Where(c => c >= '0' && c <= '9').ToArray());

            if (current != filtered)
            {
                _isSanitizingTanto = true;
                try
                {
                    int selStart = tb.SelectionStart;
                    tb.Text = filtered;
                    tb.SelectionStart = Math.Min(selStart, filtered.Length);
                }
                finally
                {
                    _isSanitizingTanto = false;
                }
            }
        }

        private void LoadDaysToComboBox()
        {
            cbx_day.Clear();
            for (int i = 0; i < DayNames.Length; i++)
            {
                cbx_day.AddItem(DayNames[i], i.ToString());
            }
        }

        private int GetDayCode(string text)
        {
            string value = (text ?? string.Empty).Trim();
            int idx = Array.IndexOf(DayNames, value);
            if (idx >= 0) return idx;

            if (int.TryParse(value, out int code) && code >= 0 && code <= 6)
                return code;

            return -1;
        }

        private string GetDayName(int code) =>
            (code >= 0 && code < DayNames.Length) ? DayNames[code] : "";

        private void LoadTantoGrid(string selectDayKey = null)
        {
            _isBindingGrid = true;
            try
            {
                var rows = (MST.mst_tanto.SELECT_ALL() ?? new List<OBJ.mst_tanto>())
                    .OrderBy(x => GetDayCode(x.tnt_dayOfWeek))
                    .ThenBy(x => x.tnt_dayOfWeek)
                    .Select(x => new
                    {
                        x.tnt_dayOfWeek,
                        x.tnt_youbi,
                        x.tnt_tanto1,
                        x.tnt_tanto2,
                        x.tnt_mp3,
                        x.tnt_biko
                    })
                    .ToList();

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = rows;

                if (!string.IsNullOrEmpty(selectDayKey))
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string rowDay = row.Cells["tnt_dayOfWeek"]?.Value?.ToString() ?? "";
                        if (string.Equals(rowDay, selectDayKey, StringComparison.Ordinal))
                        {
                            dataGridView1.CurrentCell = row.Cells["tnt_dayOfWeek"];
                            row.Selected = true;
                            ApplyRowToInputs(row);
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("データ読み込みエラー：\n" + ex.Message);
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private void ApplyRowToInputs(DataGridViewRow r)
        {
            string dayRaw = r.Cells["tnt_dayOfWeek"]?.Value?.ToString() ?? "";
            int code = GetDayCode(dayRaw);
            _selectedOriginalDay = code >= 0 ? code.ToString() : dayRaw;

            if (code >= 0)
            {
                cbx_day.Text = GetDayName(code);
            }

            txt_tanto1.Text = r.Cells["tnt_tanto1"]?.Value?.ToString() ?? "";
            txt_tanto2.Text = r.Cells["tnt_tanto2"]?.Value?.ToString() ?? "";
            txt_filename.Text = r.Cells["tnt_mp3"]?.Value?.ToString() ?? "";
            txt_biko.Text = r.Cells["tnt_biko"]?.Value?.ToString() ?? "";
        }

        private bool TryBuildTanto(out OBJ.mst_tanto data)
        {
            data = null;

            int dayCode = GetDayCode(cbx_day.Text);
            if (dayCode < 0)
            {
                ShowWarning("曜日を選択してください。", "入力エラー");
                return false;
            }

            string tanto1 = txt_tanto1.Text.Trim();
            string tanto2 = txt_tanto2.Text.Trim();
            string mp3 = txt_filename.Text.Trim();
            string biko = txt_biko.Text.Trim();

            if (!string.IsNullOrEmpty(tanto1) && !IsHalfWidthDigitsOnly(tanto1))
            {
                ShowWarning("担当者1は半角数字のみで入力してください（全角数字・文字不可）。", "入力エラー");
                txt_tanto1.Focus();
                return false;
            }

            if (!string.IsNullOrEmpty(tanto2) && !IsHalfWidthDigitsOnly(tanto2))
            {
                ShowWarning("担当者2は半角数字のみで入力してください（全角数字・文字不可）。", "入力エラー");
                txt_tanto2.Focus();
                return false;
            }

            data = new OBJ.mst_tanto
            {
                tnt_dayOfWeek = dayCode.ToString(),
                tnt_youbi = GetDayName(dayCode),
                tnt_tanto1 = string.IsNullOrEmpty(tanto1) ? null : tanto1,
                tnt_tanto2 = string.IsNullOrEmpty(tanto2) ? null : tanto2,
                tnt_mp3 = string.IsNullOrEmpty(mp3) ? null : mp3,
                tnt_biko = string.IsNullOrEmpty(biko) ? null : biko
            };
            return true;
        }

        private void ClearInputs()
        {
            _selectedOriginalDay = null;
            cbx_day.Text = "";
            txt_tanto1.Text = "";
            txt_tanto2.Text = "";
            txt_filename.Text = "";
            txt_biko.Text = "";
        }

        private void ShowWarning(string message, string title) =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void ShowError(string message) =>
            MessageBox.Show(message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void FinishSave(string message, string title, string selectDayKey = null)
        {
            LoadTantoGrid(selectDayKey);
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!TryBuildTanto(out var data)) return;

            try
            {
                if (MST.mst_tanto.ExistsById(data.tnt_dayOfWeek))
                {
                    ShowWarning(data.tnt_youbi + " はすでに登録されています。", "重複エラー");
                    return;
                }

                if (MST.mst_tanto.InsertTanto(data) <= 0)
                {
                    ShowWarning("登録に失敗しました。", "エラー");
                    return;
                }

                FinishSave("データを登録しました。", "登録完了", data.tnt_dayOfWeek);
            }
            catch (Exception ex)
            {
                ShowError("登録エラー：\n" + ex.Message);
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (!TryBuildTanto(out var data)) return;

            string oldDay = !string.IsNullOrEmpty(_selectedOriginalDay)
                ? _selectedOriginalDay
                : data.tnt_dayOfWeek;
            string newDay = data.tnt_dayOfWeek;
            bool isChangingDay = !string.Equals(oldDay, newDay, StringComparison.Ordinal);

            try
            {
                if (!MST.mst_tanto.ExistsById(oldDay))
                {
                    ShowWarning("該当するデータが見つかりません。", "エラー");
                    return;
                }

                if (isChangingDay && MST.mst_tanto.ExistsById(newDay))
                {
                    ShowWarning(data.tnt_youbi + " はすでに登録されているため変更できません。", "重複エラー");
                    return;
                }

                string confirmMsg = isChangingDay
                    ? GetDayName(GetDayCode(oldDay)) + " を " + data.tnt_youbi + " に変更して更新しますか？"
                    : data.tnt_youbi + " のデータを更新しますか？";

                if (MessageBox.Show(confirmMsg, "更新確認",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int affected = isChangingDay
                    ? MST.mst_tanto.UpdateTantoWithDay(oldDay, data)
                    : MST.mst_tanto.UpdateTanto(data);

                if (affected <= 0)
                {
                    ShowWarning("更新に失敗しました。", "エラー");
                    return;
                }

                FinishSave("データを更新しました。", "更新完了", newDay);
            }
            catch (Exception ex)
            {
                ShowError("更新エラー：\n" + ex.Message);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string dayKey = !string.IsNullOrEmpty(_selectedOriginalDay)
                ? _selectedOriginalDay
                : (GetDayCode(cbx_day.Text) >= 0 ? GetDayCode(cbx_day.Text).ToString() : "");

            if (string.IsNullOrEmpty(dayKey))
            {
                ShowWarning("削除する曜日を選択してください。", "削除エラー");
                return;
            }

            string dayName = GetDayName(GetDayCode(dayKey));

            if (MessageBox.Show(dayName + " のデータを削除しますか？", "削除確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!MST.mst_tanto.ExistsById(dayKey) || MST.mst_tanto.DeleteTanto(dayKey) <= 0)
                {
                    ShowWarning("該当するデータが見つかりません。", "エラー");
                    return;
                }

                LoadTantoGrid();
                ClearInputs();
                MessageBox.Show("データを削除しました。", "削除完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("削除エラー：\n" + ex.Message);
            }
        }

        private void btn_close_Click(object sender, EventArgs e) => this.Close();

        private void btn_on_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "音声ファイルの選択";
                ofd.Filter = "音声ファイル (*.mp3;*.wav)|*.mp3;*.wav|すべてのファイル (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txt_filename.Text = @"alertSound\" + Path.GetFileName(ofd.FileName);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid) return;
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow r = dataGridView1.SelectedRows[0];
            if (r == null || r.IsNewRow) return;

            ApplyRowToInputs(r);
        }
    }
}