using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace tsuukan_v2.MSSQL.MST.OBJ
{
    public class mst_calender : dbBase<mst_calender>
    {
        public string cal_date;
        public string cal_pattern;

        public string cal_biko;

        public mst_calender()
        {
            Init(null);
        }

        public mst_calender(DataRow row)
        {
            Init(row);
        }
        public mst_calender(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "cal_date"});
            setFields(row);
        }
    }
}
namespace tsuukan_v2.MSSQL.MST
{
    public class mst_calender
    {
        public static OBJ.mst_calender SelectByKey(string cal_date) => new OBJ.mst_calender().SELECT(cal_date);
        public static List<OBJ.mst_calender> SELECT_ALL() => new OBJ.mst_calender().SELECT_ALL();

        public static bool ExistsByDate(string cal_date)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();

            query.AppendLine(" SELECT COUNT(*) as cnt_rows ");
            query.AppendLine(" FROM mst_calender ");
            query.AppendLine(" WHERE cal_date = @cal_date ");

            prm.Add(new SqlParameter("@cal_date", cal_date));

            int count = Convert.ToInt32(
            SQLServer.Instance.ExecuteScalar(query.ToString(), prm.ToArray()));

            return count > 0;
        }

        public static int InsertCalendar(string cal_date, string cal_pattern)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            query.AppendLine(" INSERT INTO mst_calender ");
            query.AppendLine(" (cal_date ");
            query.AppendLine(" ,cal_pattern) ");
            query.AppendLine(" VALUES ");
            query.AppendLine(" (@cal_date ");
            query.AppendLine(" ,@cal_pattern) ");

            prm.Add(new SqlParameter("@cal_date", cal_date));
            prm.Add(new SqlParameter("@cal_pattern", cal_pattern));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
        }

        public static int UpdateCalendar(string cal_date, string cal_pattern, string cal_biko)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();

            query.AppendLine(" UPDATE mst_calender ");
            query.AppendLine(" SET cal_pattern = @cal_pattern ");
            query.AppendLine("    ,cal_biko    = @cal_biko ");
            query.AppendLine(" WHERE cal_date = @cal_date ");

            prm.Add(new SqlParameter("@cal_pattern", cal_pattern));
            prm.Add(new SqlParameter("@cal_biko", cal_biko ?? string.Empty));
            prm.Add(new SqlParameter("@cal_date", cal_date));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
        }
        public static int DeleteBeforeDate(string cal_date)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();

            query.AppendLine(" DELETE FROM mst_calender ");
            query.AppendLine(" WHERE [cal_date] < @cal_date ");

            prm.Add(new SqlParameter("@cal_date", cal_date));

            return SQLServer.Instance.ExecuteNonQuery(query, prm);

        }
        public static void makeTodayCalendar(DateTime nowDt)
        {
            string today = nowDt.ToString("yyyy/MM/dd");
            if(ExistsByDate(today))
            {
                return;
            }
            string holidayPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ini", "holiday.txt");
            string[] holidays = File.ReadAllLines(holidayPath, Encoding.GetEncoding("Shift_JIS"));
            bool holidayFlg = holidays.Any( holiday => holiday.Trim() == today);
            string timePattern;
            if (holidayFlg || nowDt.DayOfWeek == DayOfWeek.Sunday)
            {
                timePattern = "0";
            }
            else if (nowDt.DayOfWeek >= DayOfWeek.Monday &&
                     nowDt.DayOfWeek <= DayOfWeek.Friday)
            {
                timePattern = "1";
            }
            else if (nowDt.DayOfWeek == DayOfWeek.Saturday)
            {
                timePattern = "2";
            }
            else
            {
                timePattern = "9";
            }

            InsertCalendar(today, timePattern);
        }

        public static void makeNextMonthCalendar(DateTime nowDt)
        {
            // 翌月の初日
            DateTime insDate = new DateTime(nowDt.Year, nowDt.Month, 1).AddMonths(1);

            // 翌々月の初日（翌月の最終日を判定するため）
            DateTime toDate = insDate.AddMonths(1);

            // 祝日ファイルの読み込み
            string holidayPath = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "ini",
                "holiday.txt"
            );

            string[] holidays = File.ReadAllLines(
                holidayPath,
                Encoding.GetEncoding("Shift_JIS")
            );

            // 翌月の日付を1日ずつ処理
            while (insDate < toDate)
            {
                string strInsDate = insDate.ToString("yyyy/MM/dd");

                // すでに登録されている日付はスキップ
                if (ExistsByDate(strInsDate))
                {
                    insDate = insDate.AddDays(1);
                    continue;
                }

                // 祝日判定
                bool holidayFlg = holidays.Any(
                    holiday => holiday.Trim() == strInsDate
                );

                string timePattern;

                // 曜日・祝日に応じてパターンを設定
                if (holidayFlg || insDate.DayOfWeek == DayOfWeek.Sunday)
                {
                    timePattern = "0";
                }
                else if (insDate.DayOfWeek >= DayOfWeek.Monday &&
                         insDate.DayOfWeek <= DayOfWeek.Friday)
                {
                    timePattern = "1";
                }
                else if (insDate.DayOfWeek == DayOfWeek.Saturday)
                {
                    timePattern = "2";
                }
                else
                {
                    timePattern = "9";
                }

                // カレンダーを登録
                InsertCalendar(strInsDate, timePattern);

                insDate = insDate.AddDays(1);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public static void DeleteBeforeToday(DateTime nowDt)
        {
            string today = nowDt.ToString("yyyy/MM/dd");

            DeleteBeforeDate(today);
        }
    }
}
