using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using MST = tsuukan_v2.MSSQL.MST;
using OBJ = tsuukan_v2.MSSQL.MST.OBJ;

namespace tsuukan_v2.Form
{
    public partial class frmdairinin : CtrlLib.MainForm
    {
        private string _selectedOriginalId = null;
        private bool _isBindingGrid = false;
        private bool _isSanitizingId = false;

        public frmdairinin()
        {
            InitializeComponent();

            // Đảm bảo luôn chặn chữ & số full-width kể cả khi Designer chưa gắn event
            txt_tantoid.KeyPress += txt_tantoid_KeyPress;
            txt_tantoid.TextChanged += txt_tantoid_TextChanged;
            txt_tantoid.ImeMode = ImeMode.Disable;
        }

        private void frmdairinin_Load(object sender, EventArgs e)
        {
            LoadPersonGrid();
        }

        private static bool IsHalfWidthDigitsOnly(string value)
        {
            if (string.IsNullOrEmpty(value)) return false;
            return value.All(c => c >= '0' && c <= '9');
        }

        private void txt_tantoid_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Cho phép phím điều khiển (Backspace, Ctrl+C/V/X...)
            if (char.IsControl(e.KeyChar)) return;

            // Chỉ cho phép số half-width ('0'..'9'), chặn chữ và số full-width (０-９)
            if (e.KeyChar < '0' || e.KeyChar > '9')
            {
                e.Handled = true;
            }
        }

        private void txt_tantoid_TextChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid || _isSanitizingId) return;

            string current = txt_tantoid.Text;
            string filtered = new string(current.Where(c => c >= '0' && c <= '9').ToArray());

            if (current != filtered)
            {
                _isSanitizingId = true;
                try
                {
                    int selStart = txt_tantoid.SelectionStart;
                    txt_tantoid.Text = filtered;
                    txt_tantoid.SelectionStart = Math.Min(selStart, filtered.Length);
                }
                finally
                {
                    _isSanitizingId = false;
                }
            }
        }

        private void LoadPersonGrid(string selectId = null)
        {
            _isBindingGrid = true;
            try
            {
                var rows = (MST.mst_person.SELECT_ALL() ?? new List<OBJ.mst_person>())
                    .OrderBy(x => x.psn_ID)
                    .Select(x => new
                    {
                        x.psn_ID,
                        x.psn_name,
                        x.psn_score,
                        x.psn_biko
                    })
                    .ToList();

                dataGridView1.AutoGenerateColumns = true;
                dataGridView1.DataSource = rows;

                if (!string.IsNullOrEmpty(selectId))
                {
                    foreach (DataGridViewRow row in dataGridView1.Rows)
                    {
                        if (row.IsNewRow) continue;
                        string rowId = row.Cells[0].Value?.ToString() ?? "";
                        if (string.Equals(rowId, selectId, StringComparison.Ordinal))
                        {
                            dataGridView1.CurrentCell = row.Cells[0];
                            row.Selected = true;
                            _selectedOriginalId = rowId;
                            txt_tantoid.Text = rowId;
                            txt_tantomei.Text = row.Cells[1].Value?.ToString() ?? "";
                            txt_score.Text = row.Cells[2].Value?.ToString() ?? "";
                            txt_biko.Text = row.Cells[3].Value?.ToString() ?? "";
                            break;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("データ読み込みエラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isBindingGrid = false;
            }
        }

        private bool TryBuildPerson(out OBJ.mst_person data)
        {
            data = null;

            string id = txt_tantoid.Text.Trim();
            string name = txt_tantomei.Text.Trim();
            string scoreText = txt_score.Text.Trim();
            string biko = txt_biko.Text.Trim();

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("必須項目を入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!IsHalfWidthDigitsOnly(id))
            {
                MessageBox.Show("IDは半角数字のみで入力してください（全角数字・文字不可）。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_tantoid.Focus();
                return false;
            }

            int score = 0;
            if (!string.IsNullOrEmpty(scoreText) && !int.TryParse(scoreText, out score))
            {
                MessageBox.Show("スコアは数値で入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            data = new OBJ.mst_person
            {
                psn_ID = id,
                psn_name = name,
                psn_score = score,
                psn_biko = string.IsNullOrEmpty(biko) ? null : biko
            };
            return true;
        }

        private void ClearInputs()
        {
            _selectedOriginalId = null;
            txt_tantoid.Text = "";
            txt_tantomei.Text = "";
            txt_score.Text = "";
            txt_biko.Text = "";
        }

        private void btn_add_Click(object sender, EventArgs e)
        {
            if (!TryBuildPerson(out var data)) return;

            try
            {
                if (MST.mst_person.ExistsById(data.psn_ID))
                {
                    MessageBox.Show("このIDはすでに登録されています。", "重複エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MST.mst_person.InsertPerson(data) <= 0)
                {
                    MessageBox.Show("登録に失敗しました。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid(data.psn_ID);
                MessageBox.Show("データを登録しました。", "登録完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("登録エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_update_Click(object sender, EventArgs e)
        {
            if (!TryBuildPerson(out var data)) return;

            string oldId = !string.IsNullOrEmpty(_selectedOriginalId)
                ? _selectedOriginalId
                : data.psn_ID;
            string newId = data.psn_ID;
            bool isChangingId = !string.Equals(oldId, newId, StringComparison.Ordinal);

            try
            {
                if (!MST.mst_person.ExistsById(oldId))
                {
                    MessageBox.Show("該当するデータが見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (isChangingId && MST.mst_person.ExistsById(newId))
                {
                    MessageBox.Show("ID：" + newId + " はすでに登録されているため変更できません。", "重複エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string confirmMsg = isChangingId
                    ? "ID：" + oldId + " を " + newId + " に変更して更新しますか？"
                    : "ID：" + newId + " のデータを更新しますか？";

                if (MessageBox.Show(confirmMsg, "更新確認",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                int affected = isChangingId
                    ? MST.mst_person.UpdatePersonWithId(oldId, data)
                    : MST.mst_person.UpdatePerson(data);

                if (affected <= 0)
                {
                    MessageBox.Show("更新に失敗しました。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid(newId);
                MessageBox.Show("データを更新しました。", "更新完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("更新エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_delete_Click(object sender, EventArgs e)
        {
            string id = !string.IsNullOrEmpty(_selectedOriginalId)
                ? _selectedOriginalId
                : txt_tantoid.Text.Trim();

            if (string.IsNullOrEmpty(id))
            {
                MessageBox.Show("削除するデータを選択してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("ID：" + id + " を削除しますか？", "削除確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!MST.mst_person.ExistsById(id) || MST.mst_person.DeletePerson(id) <= 0)
                {
                    MessageBox.Show("該当するデータが見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid();
                ClearInputs();
                MessageBox.Show("データを削除しました。", "削除完了",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("削除エラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_close_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (_isBindingGrid) return;

            var r = dataGridView1.CurrentRow;
            if (r == null || r.IsNewRow) return;

            string id = r.Cells[0].Value?.ToString() ?? "";
            _selectedOriginalId = id;

            txt_tantoid.Text = id;
            txt_tantomei.Text = r.Cells[1].Value?.ToString() ?? "";
            txt_score.Text = r.Cells[2].Value?.ToString() ?? "";
            txt_biko.Text = r.Cells[3].Value?.ToString() ?? "";
        }
    }
}