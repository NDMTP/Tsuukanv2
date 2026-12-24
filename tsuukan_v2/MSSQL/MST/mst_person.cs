using DBLib.MSSQL;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tsuukan_v2.MSSQL.MST.OBJ
{
    public class mst_person : dbBase<mst_person>
    {
        public string psn_ID;
        public string psn_name;
        public int psn_score;
        public string psn_biko;

        public mst_person() { Init(null); }
        public mst_person(DataRow row) { Init(row); }
        public mst_person(string _prog_id, DateTime _sysDate, DataRow row = null)
        {
            Init(row);
            prog_id = _prog_id;
            sysDate = _sysDate;
        }
        private void Init(DataRow row)
        {
            setKeys(new List<string> { "psn_ID" });
            setFields(row);
        }
    }
}

namespace tsuukan_v2.MSSQL.MST
{
    public class mst_person
    {
        public static OBJ.mst_person SelectByKey(string psn_ID) => new OBJ.mst_person().SELECT(psn_ID);
        public static List<OBJ.mst_person> SELECT_ALL() => new OBJ.mst_person().SELECT_ALL();

        public static bool ExistsById(string psn_ID)
        {
            var query = new StringBuilder();
            query.AppendLine("SELECT COUNT(*)");
            query.AppendLine(" FROM mst_person");
            query.AppendLine(" WHERE psn_ID = @psn_ID");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@psn_ID", psn_ID)
            };

            int count = Convert.ToInt32(SQLServer.Instance.ExecuteScalar(query.ToString(), prm));
            return count > 0;
        }

        public static int InsertPerson(OBJ.mst_person data)
        {
            var query = new StringBuilder();
            query.AppendLine("INSERT INTO mst_person");
            query.Append(" (psn_ID");
            query.Append(", psn_name");
            query.AppendLine(", psn_score, psn_biko)");
            query.Append(" VALUES (@psn_ID, @psn_name");
            query.AppendLine(", @psn_score, @psn_biko)");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@psn_ID", data.psn_ID ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_name", data.psn_name ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_score", data.psn_score),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_biko", string.IsNullOrEmpty(data.psn_biko) ? (object)DBNull.Value : data.psn_biko)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }

        public static int UpdatePerson(OBJ.mst_person data)
        {
            var query = new StringBuilder();
            query.AppendLine("UPDATE mst_person");
            query.Append(" SET psn_name = @psn_name");
            query.Append(", psn_score = @psn_score");
            query.AppendLine(", psn_biko = @psn_biko");
            query.AppendLine(" WHERE psn_ID = @psn_ID");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@psn_ID", data.psn_ID ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_name", data.psn_name ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_score", data.psn_score),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_biko", string.IsNullOrEmpty(data.psn_biko) ? (object)DBNull.Value : data.psn_biko)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }
        public static int UpdatePersonWithId(string oldPsnId, OBJ.mst_person data)
        {
            var query = new StringBuilder();
            query.AppendLine("UPDATE mst_person");
            query.Append(" SET psn_ID = @new_psn_ID");
            query.Append(", psn_name = @psn_name");
            query.Append(", psn_score = @psn_score");
            query.AppendLine(", psn_biko = @psn_biko");
            query.AppendLine(" WHERE psn_ID = @old_psn_ID");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@new_psn_ID", data.psn_ID ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_name", data.psn_name ?? string.Empty),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_score", data.psn_score),
                new SmtLib.DataBaseObjects.SqlParameter("@psn_biko", string.IsNullOrEmpty(data.psn_biko) ? (object)DBNull.Value : data.psn_biko),
                new SmtLib.DataBaseObjects.SqlParameter("@old_psn_ID", oldPsnId ?? string.Empty)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }

        public static int DeletePerson(string psn_ID)
        {
            var query = new StringBuilder();
            query.AppendLine("DELETE FROM mst_person");
            query.AppendLine(" WHERE psn_ID = @psn_ID");

            var prm = new[]
            {
                new SmtLib.DataBaseObjects.SqlParameter("@psn_ID", psn_ID)
            };

            return SQLServer.Instance.ExecuteNonQuery(query.ToString(), prm);
        }
    }
}