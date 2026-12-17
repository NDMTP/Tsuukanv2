using System;
using System.Diagnostics;

namespace CtrlLib
{
    /// <summary>GlobalContextの共通機能</summary>
    public sealed class Logs
    {
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        private static NLog.ILogger  _LogLogger = NLog.LogManager.GetLogger("");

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
        public static void Init(NLog.ILogger  log)
        {
            if (log is null)
            {
                throw new ArgumentNullException("log");
            }
            _LogLogger = log;
        }
    }

    /// <summary>GlobalContextの共通機能</summary>
    public sealed class SQLLogs
    {
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        private static NLog.ILogger  _LogLogger = NLog.LogManager.GetLogger("");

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
        public static void Init(NLog.ILogger  log)
        {
            if (log is null)
            {
                throw new ArgumentNullException("log");
            }
            _LogLogger = log;
        }
    }
    
}