using System;
using System.Collections.Generic;
using System.Data;
using System.IO; // [BỔ SUNG] Code cũ có dùng Path.GetFileName nhưng thiếu using System.IO.
using System.Linq;
using System.Windows.Forms;
using MST = tsuukan_v2.MSSQL.MST; // [BỔ SUNG] Alias gọi tầng DB giống frmdairinin.
using OBJ = tsuukan_v2.MSSQL.MST.OBJ; // [BỔ SUNG] Alias gọi Entity giống frmdairinin.
// [ĐÃ BỎ] System.Data.SqlClient, connStr và mst_tantoTableAdapter / DataSet.

namespace tsuukan_v2.Form
{
    public partial class frmtanto : CtrlLib.MainForm
    {
        // [BỔ SUNG] Gom mảng tên thứ ra 1 chỗ để dùng chung cho ComboBox và hiển thị.
        private static readonly string[] DayNames =
        {
            "日曜日", "月曜日", "火曜日", "水曜日", "木曜日", "金曜日", "土曜日"
        };

        public frmtanto()
        {
            InitializeComponent();
        }

        // [SỬA] Đổi tên từ Form1_Load sang frmtanto_Load; nhớ kiểm tra Designer.cs xem event Load đang trỏ đúng tên chưa.
        private void frmtanto_Load(object sender, EventArgs e)
        {
            LoadDaysToComboBox();
            LoadTantoGrid(); // [BỔ SUNG] Tự đổ dữ liệu lên lưới khi mở form.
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

        // [BỔ SUNG] Tải dữ liệu qua MST.mst_tanto.SELECT_ALL() và sort theo mã thứ (0..6).
        private void LoadTantoGrid()
        {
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
            }
            catch (Exception ex)
            {
                ShowError("データ読み込みエラー：\n" + ex.Message);
            }
        }

        // [BỔ SUNG] Gom validate + dựng OBJ.mst_tanto giống TryBuildPerson bên frmdairinin.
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

        // [BỔ SUNG] Helper thông báo giống frmdairinin để đỡ lặp MessageBox.
        private void ShowWarning(string message, string title) =>
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void ShowError(string message) =>
            MessageBox.Show(message, "エラー", MessageBoxButtons.OK, MessageBoxIcon.Error);

        private void FinishSave(string message, string title)
        {
            LoadTantoGrid();
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // [SỬA] Chuyển từ SqlConnection/TableAdapter sang SelectByKey + InsertTanto.


        // [SỬA] Chuyển sang UpdateTanto + kiểm tra số dòng cập nhật.
        private void btn_update_Click(object sender, EventArgs e)
        {
            if (!TryBuildTanto(out var data)) return;

            if (MessageBox.Show(data.tnt_youbi + " のデータを更新しますか？", "更新確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (MST.mst_tanto.UpdateTanto(data) <= 0)
                {
                    ShowWarning("該当するデータが見つかりません。", "エラー");
                    return;
                }

                FinishSave("データを更新しました。", "更新完了");
            }
            catch (Exception ex)
            {
                ShowError("更新エラー：\n" + ex.Message);
            }
        }

        // [SỬA] Chuyển sang DeleteTanto + kiểm tra số dòng xóa.
        private void btn_delete_Click(object sender, EventArgs e)
        {
            int dayCode = GetDayCode(cbx_day.Text);
            if (dayCode < 0)
            {
                ShowWarning("削除する曜日を選択してください。", "削除エラー");
                return;
            }

            string dayKey = dayCode.ToString();
            string dayName = GetDayName(dayCode);

            if (MessageBox.Show(dayName + " のデータを削除しますか？", "削除確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (MST.mst_tanto.DeleteTanto(dayKey) <= 0)
                {
                    ShowWarning("該当するデータが見つかりません。", "エラー");
                    return;
                }

                FinishSave("データを削除しました。", "削除完了");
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

        // [SỬA] Dùng tên cột thay vì index 0..5 để an toàn hơn nếu thứ tự cột đổi; thêm kiểm tra RowIndex >= 0.
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0) return;

            DataGridViewRow r = dataGridView1.SelectedRows[0];
            if (r == null || r.IsNewRow) return;

            string dayRaw = r.Cells["tnt_dayOfWeek"]?.Value?.ToString() ?? "";
            int code = GetDayCode(dayRaw);
            if (code >= 0)
            {
                cbx_day.Text = GetDayName(code);
            }

            txt_tanto1.Text = r.Cells["tnt_tanto1"]?.Value?.ToString() ?? "";
            txt_tanto2.Text = r.Cells["tnt_tanto2"]?.Value?.ToString() ?? "";
            txt_filename.Text = r.Cells["tnt_mp3"]?.Value?.ToString() ?? "";
            txt_biko.Text = r.Cells["tnt_biko"]?.Value?.ToString() ?? "";
        }


    }
}