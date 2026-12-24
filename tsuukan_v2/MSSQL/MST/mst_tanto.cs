using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Security.Principal;
using System.Threading.Tasks;

namespace tsuukan_v2.MSSQL.MST.OBJ
{
    public class mst_tanto : dbBase<mst_tanto>
    {
        public string tnt_dayOfWeek;
        public string tnt_youbi;
        public string tnt_tanto1;
        public string tnt_tanto2;
        public string tnt_mp3;
        public string tnt_biko;

        public mst_tanto()
        {
            Init(null);
        }

        public mst_tanto(DataRow row)
        {
            Init(row);
        }
        public mst_tanto(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);

            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "tnt_dayOfWeek" });
            setFields(row);
        }
    }
    
}

namespace tsuukan_v2.MSSQL.MST
{
    public class mst_tanto
    {
        public static OBJ.mst_tanto SelectByKey(string tnt_dayOfWeek) => new OBJ.mst_tanto().SELECT(tnt_dayOfWeek);
        public static List<OBJ.mst_tanto> SELECT_ALL() => new OBJ.mst_tanto().SELECT_ALL();

        // [BỔ SUNG] Kiểm tra thứ (0..6) đã tồn tại trong mst_tanto chưa trước khi INSERT.
        public static bool ExistsById(string tnt_dayOfWeek)
        {
            var query = new StringBuilder();
            query.AppendLine("SELECT COUNT(*)");
            query.AppendLine(" FROM mst_tanto");
            query.AppendLine(" WHERE tnt_dayOfWeek = @tnt_dayOfWeek");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_dayOfWeek", tnt_dayOfWeek ?? string.Empty)
            };

            int count = Convert.ToInt32(SQLServer.Instance.ExecuteScalar(query.ToString(), prm));
            return count > 0;
        }

        // [BỔ SUNG] Thêm mới 1 dòng mst_tanto qua SQLServer.Instance (tham số hóa để tránh SQL injection).
        public static int InsertTanto(OBJ.mst_tanto data)
        {
            var query = new StringBuilder();
            query.AppendLine("INSERT INTO mst_tanto");
            query.Append(" (tnt_dayOfWeek");
            query.Append(", tnt_youbi");
            query.Append(", tnt_tanto1");
            query.Append(", tnt_tanto2");
            query.Append(", tnt_mp3");
            query.AppendLine(", tnt_biko)");
            query.Append(" VALUES (@tnt_dayOfWeek, @tnt_youbi");
            query.Append(", @tnt_tanto1, @tnt_tanto2");
            query.AppendLine(", @tnt_mp3, @tnt_biko)");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_dayOfWeek", data.tnt_dayOfWeek ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_youbi", data.tnt_youbi ?? string.Empty),
                // [CHÚ Ý] Các cột tùy chọn rỗng thì đẩy DBNull.Value để lưu NULL chuẩn trên SQL Server.
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_tanto1", string.IsNullOrEmpty(data.tnt_tanto1) ? (object)DBNull.Value : data.tnt_tanto1),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_tanto2", string.IsNullOrEmpty(data.tnt_tanto2) ? (object)DBNull.Value : data.tnt_tanto2),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_mp3", string.IsNullOrEmpty(data.tnt_mp3) ? (object)DBNull.Value : data.tnt_mp3),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_biko", string.IsNullOrEmpty(data.tnt_biko) ? (object)DBNull.Value : data.tnt_biko)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }

        // [BỔ SUNG] Cập nhật theo khóa chính tnt_dayOfWeek; trả về số dòng bị ảnh hưởng (0 = không có dòng khớp).
        public static int UpdateTanto(OBJ.mst_tanto data)
        {
            var query = new StringBuilder();
            query.AppendLine("UPDATE mst_tanto");
            query.Append(" SET tnt_youbi = @tnt_youbi");
            query.Append(", tnt_tanto1 = @tnt_tanto1");
            query.Append(", tnt_tanto2 = @tnt_tanto2");
            query.Append(", tnt_mp3 = @tnt_mp3");
            query.AppendLine(", tnt_biko = @tnt_biko");
            query.AppendLine(" WHERE tnt_dayOfWeek = @tnt_dayOfWeek");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_dayOfWeek", data.tnt_dayOfWeek ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_youbi", data.tnt_youbi ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_tanto1", string.IsNullOrEmpty(data.tnt_tanto1) ? (object)DBNull.Value : data.tnt_tanto1),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_tanto2", string.IsNullOrEmpty(data.tnt_tanto2) ? (object)DBNull.Value : data.tnt_tanto2),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_mp3", string.IsNullOrEmpty(data.tnt_mp3) ? (object)DBNull.Value : data.tnt_mp3),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_biko", string.IsNullOrEmpty(data.tnt_biko) ? (object)DBNull.Value : data.tnt_biko)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }
        // Cập nhật cả khóa tnt_dayOfWeek + tnt_youbi theo oldDayOfWeek
        public static int UpdateTantoWithDay(string oldDayOfWeek, OBJ.mst_tanto data)
        {
            var query = new StringBuilder();
            query.AppendLine("UPDATE mst_tanto");
            query.Append(" SET tnt_dayOfWeek = @new_dayOfWeek");
            query.Append(", tnt_youbi = @tnt_youbi");
            query.Append(", tnt_tanto1 = @tnt_tanto1");
            query.Append(", tnt_tanto2 = @tnt_tanto2");
            query.Append(", tnt_mp3 = @tnt_mp3");
            query.AppendLine(", tnt_biko = @tnt_biko");
            query.AppendLine(" WHERE tnt_dayOfWeek = @old_dayOfWeek");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@new_dayOfWeek", data.tnt_dayOfWeek ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_youbi", data.tnt_youbi ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_tanto1", string.IsNullOrEmpty(data.tnt_tanto1) ? (object)DBNull.Value : data.tnt_tanto1),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_tanto2", string.IsNullOrEmpty(data.tnt_tanto2) ? (object)DBNull.Value : data.tnt_tanto2),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_mp3", string.IsNullOrEmpty(data.tnt_mp3) ? (object)DBNull.Value : data.tnt_mp3),
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_biko", string.IsNullOrEmpty(data.tnt_biko) ? (object)DBNull.Value : data.tnt_biko),
                new SmtLib.DataBaseObjects.SqlParameter("@old_dayOfWeek", oldDayOfWeek ?? string.Empty)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }
        // [BỔ SUNG] Xóa theo khóa chính tnt_dayOfWeek.
        public static int DeleteTanto(string tnt_dayOfWeek)
        {
            var query = new StringBuilder();
            query.AppendLine("DELETE FROM mst_tanto");
            query.AppendLine(" WHERE tnt_dayOfWeek = @tnt_dayOfWeek");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@tnt_dayOfWeek", tnt_dayOfWeek ?? string.Empty)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }
    }
}