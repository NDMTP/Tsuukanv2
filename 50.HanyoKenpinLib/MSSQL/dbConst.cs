using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DBLib.MSSQL
{
    public class dbConst
    {
        public static string user_code;

        /// <summary> ユーザーコードの共通フィールドがあるかどうか </summary>
        public const bool FieldNm_IsUserCode = true;

        /// <summary> 共通フィールド「登録プログラムID」 </summary>
        public const string FieldNm_InsertProgramID = "cre_prog_id";
        /// <summary> 共通フィールド「登録ユーザーコード」 </summary>
        public const string FieldNm_InsertUserCode  = "cre_user_id";
        /// <summary> 共通フィールド「登録日時」 </summary>
        public const string FieldNm_InsertDatetime  = "cre_datetime";
        /// <summary> 共通フィールド「更新プログラムID」 </summary>
        public const string FieldNm_UpdateProgramID = "upd_prog_id";
        /// <summary> 共通フィールド「更新ユーザーコード」 </summary>
        public const string FieldNm_UpdateUserCode  = "upd_user_id";
        /// <summary> 共通フィールド「更新日時」 </summary>
        public const string FieldNm_UpdateDatetime  = "upd_datetime";

    }
}
