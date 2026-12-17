using SmtLib;
using SmtLib.DataBaseObjects;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;

namespace DBLib.MSSQL
{
    public class dbBase<T> where T : dbBase<T>, new()
    {

        List<string> _PrimaryKeys;
        string _Identity;
        public List<string> PrimaryKeys { get { return _PrimaryKeys ?? new List<string>(); } }
        public string Identity { get { return _Identity ?? ""; } }
        
        public string prog_id { get; set; }
        public DateTime sysDate { get; set; }
        public string UserCode { get; set; }

        public SqlExecuteCRUD executeCRUD { get; set; }

        /// <summary>
        /// 共通項目のprefixがある場合に使用
        /// </summary>
        public string prefix { get; set; }

        protected void setKeys(string primaryKey, string identity = "") {
            setKeys(new List<string>() { primaryKey }, identity);
        }

        protected void setKeys(List<string> primaryKeys = null, string identity = "") {
            _PrimaryKeys = primaryKeys ?? new List<string>();
            _Identity = identity;
            prefix = "";
        }

        protected void setFields(DataRow row) {

            if (row == null){ return; }

            foreach (var field in GetType().GetFields())
            {
                if (row.Table.Columns.Contains(field.Name))
                {
                    field.SetValue(this, row[field.Name] == DBNull.Value ? null : row[field.Name]);
                }
            }
        }
        

        public List<T> SELECT_ALL(int limit = 0,string order ="")
        {
            var result = new List<T>();
            var query = new StringBuilder();
            Type type = GetType();
            string str_limit = limit > 0 ? $"TOP({limit})" : "";
            string str_order = order != "" ? $" ORDER BY {order} " : "";
           
            query.AppendLine($" SELECT {str_limit} * FROM {type.Name} {str_order}");

            var dt = SQLServer.Instance.ExecuteTable(query.ToString());
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach(DataRow row in dt.Rows)
                {
                    var obj = new T();
                    obj.setFields(row);
                    result.Add(obj);
                }
            }

            return result;
        }

        public T SELECT(params object[] keys)
        {
            if (_PrimaryKeys.Count == 0)
                return null;

            if (keys.Length != _PrimaryKeys.Count)
            {
                throw new ArgumentException();
            }

            var query = new StringBuilder();
            var prm = new List<SqlParameter>();

            Type type = GetType();
            query.AppendLine($" SELECT * FROM {type.Name} ");
            query.AppendLine(" WHERE 1 = 1 ");

            for (int i = 0; i < _PrimaryKeys.Count; i++)
            {
                query.AppendLine($"      AND {_PrimaryKeys[i]} = @{_PrimaryKeys[i]} ");
                prm.Add(new SqlParameter($"@{_PrimaryKeys[i]}", keys[i]));
            }

            var dt = SQLServer.Instance.ExecuteTable(query, prm);
            if (dt != null && dt.Rows.Count > 0)
            {
                var ret = new T();
                ret.setFields(dt.Rows[0]);
                return ret;
            }
            return null;
        }

        /// <summary>
        /// 条件付きSELECT（汎用）。WHERE句とパラメータを指定して複数行を取得する。
        /// </summary>
        /// <param name="whereClause">WHERE句の条件式（例: "NHS_SYUYAKU_CD = @NHS_SYUYAKU_CD AND NHS_SYUYAKU_TODOUFUKEN = @NHS_SYUYAKU_TODOUFUKEN"）。null/空の場合は 1=1 として全件対象。</param>
        /// <param name="prm">パラメータ一覧。null の場合は空で渡す。</param>
        /// <param name="orderBy">ORDER BY 句（例: "NHS_SYUYAKU_CD"）。null/空の場合は並び順なし。</param>
        /// <returns>条件に一致する行のリスト</returns>
        public List<T> SELECT_WHERE(string whereClause, List<SqlParameter> prm, string orderBy = null)
        {
            var query = new StringBuilder();
            Type type = GetType();
            query.AppendLine($" SELECT * FROM {type.Name} ");
            query.AppendLine(" WHERE ");
            query.AppendLine(string.IsNullOrWhiteSpace(whereClause) ? " 1 = 1 " : whereClause);
            if (!string.IsNullOrWhiteSpace(orderBy))
            {
                query.Append(" ORDER BY ").AppendLine(orderBy);
            }

            var dt = SQLServer.Instance.ExecuteTable(query, prm ?? new List<SqlParameter>());
            var result = new List<T>();
            if (dt != null && dt.Rows.Count > 0)
            {
                foreach (DataRow row in dt.Rows)
                {
                    var obj = new T();
                    obj.setFields(row);
                    result.Add(obj);
                }
            }
            return result;
        }

        public int SELECT_MAX_SEQ_NO()
        {
            if (string.IsNullOrEmpty(_Identity))
            {
                return 0;
            }
            Type type = GetType();
            DataTable dt = SQLServer.Instance.ExecuteTable($" SELECT MAX({_Identity}) SEQ FROM {type.Name} ");

            if (dt is null || dt.Rows.Count == 0)
            {
                return 1;
            }
            else
            {
                return ClsConvert.ToInteger(dt.Rows[0][0].ToString());
            }
        }

        public virtual int INSERT(bool isIdentity = false) //isIdentity：Trueは追加したSEQ_IDを返す
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            Type type = GetType();
            var lstField = type.GetFields();
            query.AppendLine($" INSERT INTO {type.Name} ");
            query.Append(" ( ");
            foreach (var field in lstField)
            {
                if (!string.IsNullOrWhiteSpace(Identity) && Identity == field.Name)
                {
                    continue;
                }
                query.Append(field.Name);
                if (!field.Equals(lstField.Last()))
                {
                    query.Append(", ");
                }
            }

            query.Append($" , {prefix}{dbConst.FieldNm_InsertDatetime} ");
            query.Append($" , {prefix}{dbConst.FieldNm_InsertProgramID} ");
            query.Append($" , {prefix}{dbConst.FieldNm_UpdateDatetime} ");
            query.Append($" , {prefix}{dbConst.FieldNm_UpdateProgramID} ");
            if(dbConst.FieldNm_IsUserCode){
#pragma warning disable CS0162 // 到達できないコードが検出されました
                query.Append($" , {prefix}{dbConst.FieldNm_InsertUserCode} ");
                query.Append($" , {prefix}{dbConst.FieldNm_UpdateUserCode} ");
#pragma warning restore CS0162 // 到達できないコードが検出されました
            }

            query.AppendLine(" ) ");
            query.AppendLine(" VALUES ");

            query.Append(" ( ");
            foreach (var field in lstField)
            {
                if (!string.IsNullOrWhiteSpace(Identity) && Identity == field.Name)
                {
                    continue;
                }
                query.Append("@" + field.Name);
                if (!field.Equals(lstField.Last()))
                {
                    query.Append(", ");
                }

                var value = type.GetField(field.Name).GetValue(this);
                //var tp= SqlDbType.VarChar;
                //if(value is string){ 
                //    tp=SqlDbType.NVarChar;
                //}
                //prm.Add(new SqlParameter($"@{field.Name}", value ?? DBNull.Value,tp));
                prm.Add(new SqlParameter($"@{field.Name}", value ?? DBNull.Value));
            }

            query.Append($" , @{prefix}{dbConst.FieldNm_InsertDatetime} ");
            query.Append($" , @{prefix}{dbConst.FieldNm_InsertProgramID} ");
            query.Append($" , @{prefix}{dbConst.FieldNm_UpdateDatetime} ");
            query.Append($" , @{prefix}{dbConst.FieldNm_UpdateProgramID} ");

            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_InsertDatetime}", sysDate));
            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_InsertProgramID}", prog_id));
            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateDatetime}", sysDate));
            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateProgramID}", prog_id));        
            
            if(dbConst.FieldNm_IsUserCode){
#pragma warning disable CS0162 // 到達できないコードが検出されました
                query.Append($" , @{prefix}{dbConst.FieldNm_InsertUserCode} ");
                query.Append($" , @{prefix}{dbConst.FieldNm_UpdateUserCode} ");
                prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_InsertUserCode}", dbConst.user_code));
                prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateUserCode}", dbConst.user_code));
#pragma warning restore CS0162 // 到達できないコードが検出されました
            }


            query.AppendLine(" ) ");

            if (!isIdentity)
            {
                return SQLServer.Instance.ExecuteNonQuery(query, prm);
            }
            else
            {
                int ret = -1;
                query.AppendLine(" SELECT SCOPE_IDENTITY() ");
                var dt = SQLServer.Instance.ExecuteTable(query, prm);
                if (dt == null || dt.Rows.Count == 0 || !int.TryParse(dt.Rows[0].ItemArray[0].ToString(), out ret))
                {
                    ret = -1;
                }
                return ret;
            }
        }

        public virtual int UPDATE(DateTime? update_dt = null, string update_pg = "", string update_uc = "")
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            Type type = GetType();
            var lstField = type.GetFields();

            query.AppendLine($" UPDATE {type.Name} ");
            query.AppendLine(" SET ");

            foreach (var field in lstField)
            {
                if (PrimaryKeys.Contains(field.Name))
                    continue;

                query.Append($"      {field.Name} = @{field.Name}");
                if (!field.Equals(lstField.Last()))
                {
                    query.AppendLine(", ");
                }
                var value = type.GetField(field.Name).GetValue(this);
                prm.Add(new SqlParameter($"@{field.Name}", value ?? DBNull.Value));
            }

            query.Append($" ,{prefix}{dbConst.FieldNm_UpdateDatetime}  = @{prefix}{dbConst.FieldNm_UpdateDatetime} ");
            query.Append($" ,{prefix}{dbConst.FieldNm_UpdateProgramID} = @{prefix}{dbConst.FieldNm_UpdateProgramID} ");

            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateDatetime}",  update_dt == null ? sysDate : update_dt));
            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateProgramID}", string.IsNullOrEmpty(update_pg) ? prog_id : update_pg));        
            
            if(dbConst.FieldNm_IsUserCode){
#pragma warning disable CS0162 // 到達できないコードが検出されました
                query.Append($" ,{prefix}{dbConst.FieldNm_UpdateUserCode} = @{prefix}{dbConst.FieldNm_UpdateUserCode} ");
                prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateUserCode}", string.IsNullOrEmpty(update_uc) ? dbConst.user_code : update_uc));
#pragma warning restore CS0162 // 到達できないコードが検出されました
            }
                        
            query.AppendLine("");
            query.AppendLine(" WHERE ");
            query.AppendLine("  1 = 1 ");

            foreach (string key in PrimaryKeys)
            {
                query.AppendLine($"  AND {key} = @{key} ");
                prm.Add(new SqlParameter($"@{key}", type.GetField(key).GetValue(this)));
            }

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
        }

        /// <summary>
        /// 値セットした項目だけ更新するUPDATE
        /// </summary>
        /// <returns></returns>
        public virtual int UPDATE_ValueNotNullOnly(List<string> lsNullUpd = null)
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            Type type = GetType();
            var lstField = type.GetFields();

            query.AppendLine($" UPDATE {type.Name} ");
            query.AppendLine(" SET ");
            bool bol = false;
            foreach (var field in lstField)
            {
                if (PrimaryKeys.Contains(field.Name))
                    continue;

                var value = type.GetField(field.Name).GetValue(this);
                if (value != null || (lsNullUpd != null && lsNullUpd.Contains(field.Name)))
                {
                    if (bol) { query.AppendLine(", "); }
                    query.Append($"      {field.Name} = @{field.Name}");

                    bol = true;
                    value = value.ToString() == "" ? null : value;

                    prm.Add(new SqlParameter($"@{field.Name}", value ?? DBNull.Value));
                }

            }

            query.Append($" ,{prefix}{dbConst.FieldNm_UpdateDatetime}  = @{prefix}{dbConst.FieldNm_UpdateDatetime} ");
            query.Append($" ,{prefix}{dbConst.FieldNm_UpdateProgramID} = @{prefix}{dbConst.FieldNm_UpdateProgramID} ");

            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateDatetime}",  sysDate ));
            prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateProgramID}",  prog_id ));        
            
            if(dbConst.FieldNm_IsUserCode){
#pragma warning disable CS0162 // 到達できないコードが検出されました
                query.Append($" ,{prefix}{dbConst.FieldNm_UpdateUserCode} = @{prefix}{dbConst.FieldNm_UpdateUserCode} ");
                prm.Add(new SqlParameter($"@{prefix}{dbConst.FieldNm_UpdateUserCode}", dbConst.user_code));
#pragma warning restore CS0162 // 到達できないコードが検出されました
            }

            query.AppendLine("");
            query.AppendLine(" WHERE ");
            query.AppendLine("  1 = 1 ");

            foreach (string key in PrimaryKeys)
            {
                query.AppendLine($"  AND {key} = @{key} ");
                prm.Add(new SqlParameter($"@{key}", type.GetField(key).GetValue(this)));
            }

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
        }

        public virtual int DELETE()
        {
            StringBuilder query = new StringBuilder();
            List<SqlParameter> prm = new List<SqlParameter>();
            Type type = GetType();
            query.AppendLine($" DELETE {type.Name} ");
            query.AppendLine(" WHERE ");
            query.AppendLine("  1 = 1 ");

            foreach (string key in PrimaryKeys)
            {
                query.AppendLine($"  AND {key} = @{key} ");
                prm.Add(new SqlParameter($"@{key}", type.GetField(key).GetValue(this)));
            }

            return SQLServer.Instance.ExecuteNonQuery(query, prm);
        }

        public virtual int DELETEALL()
        {
            Type type = GetType();

            return SQLServer.Instance.ExecuteNonQuery($" DELETE {type.Name} ");
        }

        /// <summary>
        /// IDENTITY値初期化
        /// </summary>
        /// <returns></returns>
        public virtual int IDENTITYRESET()
        {
            Type type = GetType();
            var currentIdentityID = SQLServer.Instance.ExecuteScalar($" SELECT COUNT(*) FROM {type.Name} ");

            return SQLServer.Instance.ExecuteNonQuery($" DBCC CHECKIDENT({type.Name}, reseed, {currentIdentityID}) ");
        }
    }
}
