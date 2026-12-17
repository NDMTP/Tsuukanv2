using CtrlLib;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.IO;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Diagnostics;
using tsuukan_v2.Classes;

namespace tsuukan_v2.Forms
{
    public partial class MainForm : CtrlLib.MainForm
    {
        private const int MAX_TSUUKAN = 5;

        // 担当社員
        private string tanto1;
        private string tanto2;
        private string tantoName1;
        private string tantoName2;

        private string[] yoteiTimes = new string[MAX_TSUUKAN + 1];
        private string[] checkPersons = new string[MAX_TSUUKAN + 1];

        // 実績時間
        private string[] checkTimes = new string[MAX_TSUUKAN + 1];

        // 通函の進行状況
        private int lastTsuukan;
        private int nextTsuukan;

        // アラート設定
        private int alertCount1;
        private int alertCount2;
        private int alertCount3;

        // 現在日時
        private DateTime nowDt;

        // その他
        private int contColor = 0;
        private string mp3Name;
        private System.Windows.Forms.Timer clockTimer;
        private System.Windows.Forms.Timer blinkTimer;
        private bool blinkState = false;
        private Color originalBackColor;
        private bool isAlertSoundPlaying = false;
        private bool hasShownNoCalendarAlert = false;
        private bool hasShownNoPatternAlert = false;

        private const string INI_SECTION_SETTING = "SETTING";
        private bool isRefreshing = false;

        private static readonly string INI_FILE_PATH =
            Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "config.ini");

        private bool hasJisseki = false;
        private bool isButtonMode = false;

        [DllImport("winmm.dll", CharSet = CharSet.Auto)]
        private static extern int mciSendString(string command, string returnValue, int returnLength, IntPtr winHandle);
        private bool oshiraseFlg = false;
        public MainForm()
        {
            nowDt = DateTime.Now;
            InitializeComponent();
            Initialize("TODO", "通函システム");

            alertCount1 = kernel32.IniReadKeyInt(INI_FILE_PATH, INI_SECTION_SETTING, "alert1", -5);
            alertCount2 = kernel32.IniReadKeyInt(INI_FILE_PATH, INI_SECTION_SETTING, "alert2", 0);
            alertCount3 = kernel32.IniReadKeyInt(INI_FILE_PATH, INI_SECTION_SETTING, "alert3", 3);

            originalBackColor = lbl_nextTime.BackColor;

            blinkTimer = new System.Windows.Forms.Timer();
            blinkTimer.Interval = 500;

            blinkTimer.Tick += (sender, e) =>
            {
                blinkState = !blinkState;

                lbl_nextTime.BackColor = blinkState
                    ? Color.Yellow
                    : Color.Red;
            };

            LoadJisseki();
            LoadTanto();
            LoadSchedule();
            screenSet();
            jissekiMode();
            CheckTsuukanTime();

            clockTimer = new System.Windows.Forms.Timer();
            clockTimer.Interval = 5000;
            clockTimer.Tick += (sender, e) =>
            {
                if (isRefreshing) return;
                isRefreshing = true;
                try
                {
                    UpdateDateTime();
                    LoadSchedule();
                    LoadJisseki();
                    screenSet();
                }
                finally
                {
                    isRefreshing = false;
                }
            };

            UpdateDateTime();
            clockTimer.Start();
        }


        private void LoadTanto()
        {
            // 1. Lấy thứ hiện tại
            string dayOfWeek = ((int)nowDt.DayOfWeek).ToString();

            // 2. Lấy thông tin người phụ trách trong mst_tanto
            var tanto = MSSQL.MST.mst_tanto.SelectByKey(dayOfWeek);

            if (tanto == null)
            {
                MessageBox.Show("今日の予定が存在しません。");
                return;
            }

            // 3. Lấy ID và tên file MP3
            tanto1 = tanto.tnt_tanto1;
            tanto2 = tanto.tnt_tanto2;
            mp3Name = tanto.tnt_mp3;

            // 4. Lấy tên người phụ trách thứ nhất
            var person1 =
                MSSQL.MST.mst_person.SelectByKey(tanto1);

            if (person1 != null)
                tantoName1 = person1.psn_name;

            // 5. Lấy tên người phụ trách thứ hai
            var person2 =
                MSSQL.MST.mst_person.SelectByKey(tanto2);

            if (person2 != null)
                tantoName2 = person2.psn_name;
        }
        private void LoadSchedule()
        {
            Array.Clear(yoteiTimes, 0, yoteiTimes.Length);
            lastTsuukan = -1;

            string today = nowDt.ToString("yyyy/MM/dd");
            var calendar = MSSQL.MST.mst_calender.SelectByKey(today);

            if (calendar == null)
            {
                if (!hasShownNoCalendarAlert)
                {
                    hasShownNoCalendarAlert = true;
                    Debug.WriteLine("mst_calendarデータが見つかりません: " + today);
                    // Nếu muốn hiện cảnh báo 1 lần duy nhất khi mở form thì bật dòng dưới:
                    // MessageBox.Show("本日のカレンダーデータが見つかりません。");
                }
                return;
            }

            hasShownNoCalendarAlert = false;

            string patternID = (calendar.cal_pattern ?? "").Trim();
            var pattern = MSSQL.MST.mst_timePattern.SelectByKey(patternID);

            if (pattern == null)
            {
                if (!hasShownNoPatternAlert)
                {
                    hasShownNoPatternAlert = true;
                    Debug.WriteLine("mst_timePatternデータが見つかりません: " + patternID);
                }
                return;
            }

            hasShownNoPatternAlert = false;

            yoteiTimes[0] = pattern.tpt_time1;
            yoteiTimes[1] = pattern.tpt_time2;
            yoteiTimes[2] = pattern.tpt_time3;
            yoteiTimes[3] = pattern.tpt_time4;
            yoteiTimes[4] = pattern.tpt_time5;

            for (int i = 0; i < MAX_TSUUKAN; i++)
            {
                if (!string.IsNullOrWhiteSpace(yoteiTimes[i]))
                {
                    lastTsuukan = i;
                }
            }
        }


        private void LoadJisseki()
        {
            Array.Clear(checkPersons, 0, checkPersons.Length);
            Array.Clear(checkTimes, 0, checkTimes.Length);

            hasJisseki = false;
            nextTsuukan = 0;

            var jissekiList =
                MSSQL.DAT.dat_jisseki.getByDate(nowDt.ToString("yyyy/MM/dd"));

            if (jissekiList == null || jissekiList.Count == 0)
                return;

            hasJisseki = true;

            foreach (var jisseki in jissekiList)
            {
                int index = jisseki.jsk_timing;

                if (index < 0 || index >= MAX_TSUUKAN)
                    continue;

                checkPersons[index] = jisseki.jsk_check_person_name ?? "";
                checkTimes[index] = jisseki.jsk_jikko_time ?? "";
                if (jisseki.jsk_overFlg == "1")
                {
                    checkTimes[index] = "☠" + checkTimes[index];
                }

                nextTsuukan = Math.Max(nextTsuukan, index + 1);
            }
        }
        private void screenSet()
        {
            if(lastTsuukan>=0)
            {
                lbl_jissekiLog_click.Visible = false;

                // 担当者を表示
                lbl_tanto.Text = tantoName1 ?? "";
                lbl_tanto_click.Text = tantoName1 ?? "";

                // 実績確認者を表示
                lbl_check1.Text = checkPersons[0] ?? "";
                lbl_check2.Text = checkPersons[1] ?? "";
                lbl_check3.Text = checkPersons[2] ?? "";
                lbl_check4.Text = checkPersons[3] ?? "";


                // 実績時間を表示
                lbl_checkTime1.Text = checkTimes[0] ?? "";
                lbl_checkTime2.Text = checkTimes[1] ?? "";
                lbl_checkTime3.Text = checkTimes[2] ?? "";
                lbl_checkTime4.Text = checkTimes[3] ?? "";


                // 予定時間を表示
                lbl_time1.Text = yoteiTimes[0] ?? "";
                lbl_time2.Text = yoteiTimes[1] ?? "";
                lbl_time3.Text = yoteiTimes[2] ?? "";
                lbl_time4.Text = yoteiTimes[3] ?? "";
            }
           

            // 本日の通函予定が存在しない場合
            if (lastTsuukan < 0)
            {
                StopBlink();
                lbl_yoteiMessage.Visible = false;
                lbl_nextTime.Font = new Font("Times New Roman", 60.00f, FontStyle.Bold, GraphicsUnit.Point,128);
                lbl_nextTime.Text = "本日は通函の予定はありません。";

                lbl_time1.Text = "";
                lbl_time2.Text = "";
                lbl_time3.Text = "";
                lbl_time4.Text = "";

                lbl_check1.Text = "";
                lbl_check2.Text = "";
                lbl_check3.Text = "";
                lbl_check4.Text = "";

                lbl_checkTime1.Text = "";
                lbl_checkTime2.Text = "";
                lbl_checkTime3.Text = "";
                lbl_checkTime4.Text = "";

                lbl_tanto.Text = "";
                lbl_tanto_click.Text = "";


                jissekiMode();
                return;
            }

            lbl_jissekiLog_click.Visible = false;

            // 担当者を表示
            lbl_tanto.Text = tantoName1 ?? "";
            lbl_tanto_click.Text = tantoName1 ?? "";

            // 実績確認者を表示
            lbl_check1.Text = checkPersons[0] ?? "";
            lbl_check2.Text = checkPersons[1] ?? "";
            lbl_check3.Text = checkPersons[2] ?? "";
            lbl_check4.Text = checkPersons[3] ?? "";

            // 実績時間を表示
            lbl_checkTime1.Text = checkTimes[0] ?? "";
            lbl_checkTime2.Text = checkTimes[1] ?? "";
            lbl_checkTime3.Text = checkTimes[2] ?? "";
            lbl_checkTime4.Text = checkTimes[3] ?? "";

            // 予定時間を表示
            lbl_time1.Text = yoteiTimes[0] ?? "";
            lbl_time2.Text = yoteiTimes[1] ?? "";
            lbl_time3.Text = yoteiTimes[2] ?? "";
            lbl_time4.Text = yoteiTimes[3] ?? "";


            // 次回の通函を取得
            while (nextTsuukan <= lastTsuukan &&
                   string.IsNullOrWhiteSpace(yoteiTimes[nextTsuukan]))
            {
                nextTsuukan++;
            }


            // 本日の通函が終了した場合
            if (nextTsuukan > lastTsuukan)
            {
                StopBlink();
                lbl_yoteiMessage.Visible = false;

                lbl_nextTime.Font = new Font(
                    "Times New Roman",
                    70.25f,
                    FontStyle.Bold,
                    GraphicsUnit.Point,
                    128
                );

                lbl_nextTime.Text = "本日の通函は終了しました。";

                jissekiMode();
                return;
            }


            // 次回の予定時間を表示
            lbl_yoteiMessage.Visible = true;

            lbl_nextTime.Font = new Font(
                "Times New Roman",
                200.25f,
                FontStyle.Bold,
                GraphicsUnit.Point,
                128
            );

            lbl_nextTime.Text = yoteiTimes[nextTsuukan];

            DateTime yoteiTime = DateTime.Parse(
                nowDt.ToString("yyyy/MM/dd") + " " + yoteiTimes[nextTsuukan]
            );


            if (nowDt >= yoteiTime.AddMinutes(alertCount1))
            {
                buttonMode();
            }
            else
            {
                jissekiMode();
            }


            UpdateAlertDisplay();
        }
        
        private void jissekiMode()
        {
            pnl_jisseki.Visible = true;
            pnl_todayTanto.Visible = true;

            lbl_tanto_click.Visible = false;
            lbl_dairiTop.Visible = false;
            lbl_dairiBottom.Visible = false;
            lbl_oshiraseMessage.Visible = false;
            StopBlink();
        }

        private void buttonMode()
        {
            // 実績パネルを非表示
            pnl_jisseki.Visible = false;

            // 担当者パネルを非表示
            pnl_todayTanto.Visible = false;

            lbl_tanto_click.Visible = !string.IsNullOrEmpty(tanto1);
            lbl_dairiTop.Visible = true;
            lbl_dairiBottom.Visible = true;

            lbl_oshiraseMessage.Visible = true;
        }
        

        private void StartBlink()
        {
            if (blinkTimer.Enabled) return;

            blinkState = false;
            blinkTimer.Start();
        }

        private void StopBlink()
        {
            blinkTimer.Stop();
            blinkState = false;

            lbl_nextTime.BackColor = originalBackColor;

            if (isAlertSoundPlaying)
            {
                mciSendString("stop MySound", "", 0, IntPtr.Zero);
                mciSendString("close MySound", "", 0, IntPtr.Zero);
                isAlertSoundPlaying = false;
            }
        }
        private void UpdateAlertDisplay()
        {
            // Không có lịch hoặc đã hoàn thành 通函
            if (lastTsuukan < 0 || nextTsuukan > lastTsuukan)
            {
                StopBlink();
                return;
            }

            if (string.IsNullOrWhiteSpace(yoteiTimes[nextTsuukan]))
            {
                StopBlink();
                return;
            }

            DateTime yoteiTime = DateTime.Parse(
                nowDt.ToString("yyyy/MM/dd") + " " + yoteiTimes[nextTsuukan]
            );

            // Mức 3: Trễ 3 phút - nhấp nháy
            if (nowDt >= yoteiTime.AddMinutes(alertCount3))
            {
                StartBlink();

                if (!isAlertSoundPlaying)
                {
                    beep();
                    isAlertSoundPlaying = true;
                }
            }
            // Mức 2: Đến giờ - màu đỏ
            else if (nowDt >= yoteiTime.AddMinutes(alertCount2))
            {
                StopBlink();
                lbl_nextTime.BackColor = Color.Red;
            }
            // Mức 1: Trước giờ 5 phút - màu vàng
            else if (nowDt >= yoteiTime.AddMinutes(alertCount1))
            {
                StopBlink();
                lbl_nextTime.BackColor = Color.Yellow;
            }
            // Chưa đến thời gian cảnh báo
            else
            {
                StopBlink();
            }
        }
        private void beep()
        {
            //string soundFile = mp3Name;
            //if(soundFile.Length<1)
            //{
            //    soundFile = SmtLib.kernel32.IniReadKeyString();
            //}
        }
        private void CheckTsuukanTime()
        {
            if (lastTsuukan < 0 || nextTsuukan > lastTsuukan)
                return;

            if (string.IsNullOrWhiteSpace(yoteiTimes[nextTsuukan]))
                return;

            DateTime yoteiTime = DateTime.Parse(
                nowDt.ToString("yyyy/MM/dd") + " " + yoteiTimes[nextTsuukan]
            );

            bool shouldShowButton =
                nowDt >= yoteiTime.AddMinutes(alertCount1);

            if (shouldShowButton && !isButtonMode)
            {
                isButtonMode = true;
            }
            else if (!shouldShowButton && isButtonMode)
            {
                isButtonMode = false;
            }
        }
       
        public void InsJisseki(string tantoID, string tantoName)
        {
            if (nextTsuukan > lastTsuukan)
            {
                MessageBox.Show("本日の通函は既に終了しています。");
                return;
            }

            try
            {
                int result = JissekiManager.RegisterJisseki(
                    tantoID,
                    tantoName,
                    nextTsuukan,
                    lastTsuukan,
                    yoteiTimes[nextTsuukan],
                    tanto1,
                    tantoName1,
                    tanto2,
                    tantoName2,
                    alertCount3
                );

                if (result == 0)
                {
                    MessageBox.Show("実績の登録に失敗しました。");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "実績登録時にエラーが発生しました。\n" + ex.Message
                );
            }
        }
        private void UpdateDateTime()
        {
            nowDt = DateTime.Now;

            lbl_DateTimeNow.Text =
                nowDt.ToString("yyyy年MM月dd日(ddd) HH:mm");
        }

        private void lbl_tanto_click_Click(object sender, EventArgs e)
        {
            //stopSound();

            InsJisseki(tanto1, tantoName1);

            blinkTimer.Stop();

            LoadSchedule();
            LoadJisseki();
            screenSet();
        }




        //private async void baseButton1_Click_1(object sender, System.EventArgs e)
        //{


        //    if (flag)
        //    {
        //        pnl_jisseki.Visible = pnl_todayTanto.Visible = false;
        //        await fladeAnimation(lbl_nextTime, 100, 450, 10);
        //        lbl_tanto_click.Visible  = lbl_dairiBottom.Visible = lbl_dairiTop.Visible = true;
        //    }
        //    else
        //    {
        //        lbl_tanto_click.Visible = lbl_dairiTop.Visible = lbl_dairiBottom.Visible = false;
        //        await fladeAnimation(lbl_nextTime, 100, 289, 10);
        //        pnl_jisseki.Visible = pnl_todayTanto.Visible = true;


        //    }
        //    flag = !flag;
        //}

        //public async Task fladeAnimation(Control targetControl, int timeDuring, int targetHeight, int step)
        //{
        //    int current = targetControl.Height;

        //    if (current < targetHeight)
        //    {
        //        while (targetControl.Height < targetHeight)
        //        {
        //            int tick = (int)(
        //                (targetHeight - current) / (timeDuring / step)
        //            );

        //            if (tick < 1) tick = 1;

        //            targetControl.Height += tick;

        //            if (targetControl.Height > targetHeight)
        //                targetControl.Height = targetHeight;

        //            if (targetControl == lbl_nextTime)
        //                UpdateOshirasePosition();

        //            await Task.Delay(step);
        //        }
        //    }
        //    else if (current > targetHeight)
        //    {
        //        while (targetControl.Height > targetHeight)
        //        {
        //            int tick = (int)(
        //                (current - targetHeight) / (timeDuring / step)
        //            );

        //            if (tick < 1) tick = 1;

        //            targetControl.Height -= tick;

        //            if (targetControl.Height < targetHeight)
        //                targetControl.Height = targetHeight;

        //            if (targetControl == lbl_nextTime)
        //                UpdateOshirasePosition();

        //            await Task.Delay(step);
        //        }
        //    }

        //    if (targetControl == lbl_nextTime)
        //        UpdateOshirasePosition();

        //}
        private void lbl_oshiraseMessage_Click(object sender, System.EventArgs e){}

        private void baseButton1_Click(object sender, System.EventArgs e){}

        private void tableLayoutPanel1_Paint(object sender, System.Windows.Forms.PaintEventArgs e){ }

        private void MainForm_Load(object sender, System.EventArgs e){}

        private void lbl_nextTime_Click(object sender, System.EventArgs e){}

        private void label3_Click(object sender, System.EventArgs e){}

        private void pnl_jisseki_Paint(object sender, System.Windows.Forms.PaintEventArgs e) {}

        private void roundedLabel2_Click(object sender, System.EventArgs e){ }
    }
   
    }