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
        public frmdairinin()
        {
            InitializeComponent();
        }

        private void frmdairinin_Load(object sender, EventArgs e)
        {
            LoadPersonGrid();
        }

        private void LoadPersonGrid()
        {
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
            }
            catch (Exception ex)
            {
                MessageBox.Show("データ読み込みエラー：\n" + ex.Message, "エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryBuildPerson(out OBJ.mst_person data)
        {
            data = null;

            string id = txt_tantoid.Text.Trim(); //9999
            string name = txt_tantomei.Text.Trim();  //""
            string scoreText = txt_score.Text.Trim(); //0
            string biko = txt_biko.Text.Trim(); //null

            if (string.IsNullOrEmpty(id) || string.IsNullOrEmpty(name))
            {
                MessageBox.Show("必須項目を入力してください。", "入力エラー",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                if (MST.mst_person.SelectByKey(data.psn_ID) != null)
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

                LoadPersonGrid();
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

            if (MessageBox.Show("ID：" + data.psn_ID + " のデータを更新しますか？", "更新確認",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (MST.mst_person.UpdatePerson(data) <= 0)
                {
                    MessageBox.Show("該当するデータが見つかりません。", "エラー",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                LoadPersonGrid();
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
            string id = txt_tantoid.Text.Trim();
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
                if (MST.mst_person.DeletePerson(id) <= 0)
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
            var r = dataGridView1.CurrentRow;
            if (r == null || r.IsNewRow) return;

            txt_tantoid.Text = r.Cells[0].Value?.ToString() ?? "";
            txt_tantomei.Text = r.Cells[1].Value?.ToString() ?? "";
            txt_score.Text = r.Cells[2].Value?.ToString() ?? "";
            txt_biko.Text = r.Cells[3].Value?.ToString() ?? "";
        }
    }
}