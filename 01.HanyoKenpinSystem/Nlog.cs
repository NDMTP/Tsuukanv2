using System;
using System.Diagnostics;

namespace HanyoKenpinSystem
{

    //Exeに置くファイルだけ他と違うので注意

    /// <summary>GlobalContextの共通機能</summary>
    public sealed class Logs
    {
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        private static NLog.ILogger  _LogLogger = CreateLogger();

        /// <summary>
        /// 規定の Logger を使用して ログ出力を行います。
        /// </summary>
        public static NLog.ILogger  Set
        {
            [DebuggerStepThrough()]
            get
            {
                return _LogLogger;    // sealed variable.
            }
        }

        /// <summary>ログを設置</summary>
        /// <param name="log"></param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        [DebuggerStepThrough()]
        public static NLog.ILogger CreateLogger()
        {
            return NLog.LogManager.GetLogger("LogLogger");
        }
    }

    /// <summary>GlobalContextの共通機能</summary>
    public sealed class SQLLogs
    {
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        private static NLog.ILogger  _LogLogger = CreateLogger();

        /// <summary>
        /// 規定の Logger を使用して ログ出力を行います。
        /// </summary>
        public static NLog.ILogger  Set
        {
            [DebuggerStepThrough()]
            get
            {
                return _LogLogger;    // sealed variable.
            }
        }

        /// <summary>ログを設置</summary>
        /// <param name="log"></param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        [DebuggerStepThrough()]
         public static NLog.ILogger CreateLogger()
        {
            return NLog.LogManager.GetLogger("SQLLogger");
        }
    }
    
}