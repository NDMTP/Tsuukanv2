using DBLib.MSSQL;
using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;
using static SmtLib.FormatMessage;

namespace tsuukan_v2.MSSQL.DAT.OBJ
{
    public class dat_jisseki : dbBase<dat_jisseki>
    {

        /// <summary> 実績日付 </summary>
        public string jsk_date;
        public short jsk_timing;

        public string jsk_yotei_time;
        public string jsk_tanto1;
        public string jsk_tanto1_name;
        public string jsk_tanto2;
        public string jsk_tanto2_name;
        public string jsk_check_person;
        public string jsk_check_person_name;
        public string jsk_jikko_time;
        public string jsk_overFlg;
        public DateTime jsk_regist_date;


        public dat_jisseki(){ Init(null); }

        public dat_jisseki(DataRow row)
        {
            Init(row);
        }
        public dat_jisseki(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "jsk_date", "jsk_timing" });
            setFields(row);
        }
    }
}

namespace tsuukan_v2.MSSQL.DAT
{
    public class dat_jisseki
    {
        public static OBJ.dat_jisseki SelectByKey(string jsk_date, short jsk_timing) => new OBJ.dat_jisseki().SELECT(jsk_date, jsk_timing);
        public static List<OBJ.dat_jisseki> SELECT_ALL( ) => new OBJ.dat_jisseki().SELECT_ALL();

        public static List<OBJ.dat_jisseki>getByDate(string jsk_date)
        {
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();

            sql.AppendLine("SELECT ");
            sql.AppendLine("  * ");
            sql.AppendLine("FROM ");
            sql.AppendLine("  dat_jisseki ");
            sql.AppendLine("WHERE ");
            sql.AppendLine(" jsk_date = @jsk_date ");
            sql.AppendLine(" ORDER BY ");
            sql.AppendLine("  jsk_timing ");

            prm.Add(new SqlParameter("@jsk_date", jsk_date));
            DataTable dt = SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());

            List<OBJ.dat_jisseki> result = new List<OBJ.dat_jisseki>();

            if (dt == null)
            {
                return result;
            }

            foreach (DataRow row in dt.Rows)
            {
                result.Add(new OBJ.dat_jisseki(row));
            }

            return result;
        }

        public static int Insert(OBJ.dat_jisseki data)
        {
            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();

            sql.AppendLine("INSERT INTO dat_jisseki ");
            sql.AppendLine("( ");
            sql.AppendLine("    jsk_date, ");
            sql.AppendLine("    jsk_timing, ");
            sql.AppendLine("    jsk_yotei_time, ");
            sql.AppendLine("    jsk_tanto1, ");
            sql.AppendLine("    jsk_tanto1_name, ");
            sql.AppendLine("    jsk_tanto2, ");
            sql.AppendLine("    jsk_tanto2_name, ");
            sql.AppendLine("    jsk_check_person, ");
            sql.AppendLine("    jsk_check_person_name, ");
            sql.AppendLine("    jsk_jikko_time, ");
            sql.AppendLine("    jsk_overFlg, ");
            sql.AppendLine("    jsk_regist_date ");
            sql.AppendLine(") ");

            sql.AppendLine("VALUES ");
            sql.AppendLine("( ");
            sql.AppendLine("    @jsk_date, ");
            sql.AppendLine("    @jsk_timing, ");
            sql.AppendLine("    @jsk_yotei_time, ");
            sql.AppendLine("    @jsk_tanto1, ");
            sql.AppendLine("    @jsk_tanto1_name, ");
            sql.AppendLine("    @jsk_tanto2, ");
            sql.AppendLine("    @jsk_tanto2_name, ");
            sql.AppendLine("    @jsk_check_person, ");
            sql.AppendLine("    @jsk_check_person_name, ");
            sql.AppendLine("    @jsk_jikko_time, ");
            sql.AppendLine("    @jsk_overFlg, ");
            sql.AppendLine("    SYSDATETIME() ");
            sql.AppendLine(") ");

            prm.Add(new SqlParameter("@jsk_date", data.jsk_date));
            prm.Add(new SqlParameter("@jsk_timing", data.jsk_timing));
            prm.Add(new SqlParameter("@jsk_yotei_time", data.jsk_yotei_time));
            prm.Add(new SqlParameter("@jsk_tanto1", data.jsk_tanto1));
            prm.Add(new SqlParameter("@jsk_tanto1_name", data.jsk_tanto1_name));
            prm.Add(new SqlParameter("@jsk_tanto2", data.jsk_tanto2));
            prm.Add(new SqlParameter("@jsk_tanto2_name", data.jsk_tanto2_name));
            prm.Add(new SqlParameter("@jsk_check_person", data.jsk_check_person));
            prm.Add(new SqlParameter("@jsk_check_person_name", data.jsk_check_person_name));
            prm.Add(new SqlParameter("@jsk_jikko_time", data.jsk_jikko_time));
            prm.Add(new SqlParameter("@jsk_overFlg", data.jsk_overFlg));

            int result = 0;

            try
            {
                // 1. Bắt đầu transaction
                if (SQLServer.Instance.BeginTransaction() != 0)
                {
                    return -1;
                }

                // 2. Thực hiện INSERT
                result = SQLServer.Instance.ExecuteNonQuery(sql, prm);

                // 3. Kiểm tra số dòng được thêm
                if (result == 1)
                {
                    // Thành công: Commit
                    if (SQLServer.Instance.Commit() != 0)
                    {
                        SQLServer.Instance.Rollback();
                        return -1;
                    }

                    return 1;
                }
                else
                {
                    // Không thêm đúng 1 dòng: Rollback
                    SQLServer.Instance.Rollback();
                    return result;
                }
            }
            catch (Exception)
            {
                // Có lỗi: Rollback
                if (SQLServer.Instance.ExistsTransaction)
                {
                    SQLServer.Instance.Rollback();
                }

                throw;
            }
        }

        public static int getJissekiToday(){

            StringBuilder sql = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            
            sql.AppendLine("SELECT ");
            sql.AppendLine("  * ");
            sql.AppendLine("FROM ");
            sql.AppendLine("  dat_jisseki ");
            sql.AppendLine("WHERE ");
            sql.AppendLine(" jsk_date = @jsk_date ");

            prm.Add(new SqlParameter("@jsk_date", DateTime.Now.ToString("yyyy/MM/dd")));

            DataTable dt = SQLServer.Instance.ExecuteTable(sql.ToString(), prm.ToArray());

            if (dt is null ) {
                return 0;
            } else {
                return dt.Rows.Count;
            }

        }
    }
}