
using Serilog;
using System.IO;
using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using ILogger = Serilog.ILogger;
namespace Auto_Test.基礎設施
{
    public static class Logger
    {
        private static ILogger _instance;
        private static CancellationTokenSource _cts = new CancellationTokenSource();
        private static Task _backgroundTask;
        public static string LogDirectory = Path.Combine(
     AppDomain.CurrentDomain.BaseDirectory,
     "Logs");
        public static bool DebugMode { get; set; } = false;
        private static readonly BlockingCollection<LogEntry> _logQueue = new BlockingCollection<LogEntry>();
        static Logger()
        {
            InitializeLogger();
        }
        private static void InitializeLogger()
        {
            _instance = new LoggerConfiguration()
               .MinimumLevel.Debug()
               .WriteTo.File(
                   path: Path.Combine(LogDirectory, "app.log"),
                   rollOnFileSizeLimit: true,
                   fileSizeLimitBytes: 1 * 1024 * 1024,
                   rollingInterval: RollingInterval.Day,
                   retainedFileCountLimit: 30,
                   shared: true)
               .CreateLogger();
            _backgroundTask = Task.Run(() => ProcessLogQueueAsync(_cts.Token));
        }
        public static void ClearCurrentLog()
        {
            // 1. 停止背景序列處理
            _cts.Cancel();
            _cts.Dispose();

            // 2. 等待背景任務確實結束（最多 3 秒）
            try
            {
                _backgroundTask?.Wait(3000);
            }
            catch { }

            // 3. 清空序列中殘留的日誌
            while (_logQueue.TryTake(out _)) { }

            // 4. 關閉 Serilog（強制 flush 並釋放檔案）
            (_instance as IDisposable)?.Dispose();

            // 5. 刪除所有 app 相關日誌檔（app.log + app滾動日期.log），再建立新空檔案
            try
            {
                if (Directory.Exists(LogDirectory))
                {
                    foreach (string f in Directory.GetFiles(LogDirectory, "app*.log"))
                    {
                        try { File.Delete(f); } catch { }
                    }
                }
              
            }
            catch { }

            // 6. 重新建立 Logger 和背景任務
            _cts = new CancellationTokenSource();
            InitializeLogger();
        }
        private static Task ProcessLogQueueAsync(CancellationToken cancellationToken)
        {
            try
            {
                foreach (var entry in _logQueue.GetConsumingEnumerable(cancellationToken))
                {
                    // 過濾邏輯已提前到 Info() 方法中，此處直接寫入
                    switch (entry.Level)
                    {
                        case LogLevel.Info:
                            _instance.Information(entry.Message);
                            break;
                        case LogLevel.Debug:
                            _instance.Debug(entry.Message);
                            break;
                        case LogLevel.Warn:
                            _instance.Warning(entry.Message);
                            break;
                        case LogLevel.Error:
                            _instance.Error(entry.Exception, entry.Message);
                            break;
                    }
                }
            }
            catch (OperationCanceledException)
            {
            }
            return Task.CompletedTask;
        }
        public static void Info(string message)
        {
            if (DebugMode && ShouldLogInfo(message))
            {
                _logQueue.Add(new LogEntry { Level = LogLevel.Info, Message = message });
            }
        }
        private static bool ShouldLogInfo(string message)
        {
            return message.Contains("[STEP") ||
                   message.Contains("[TEST") ||
                   message.Contains("[RESET") ||
                   message.Contains("[SERVER") ||
                   message.Contains("[TCP") ||
                   message.Contains("[UI") ||
                   message.Contains("COMPLETE:") ||
                   message.Contains("Handler返回:") ||
                   message.Contains("復判") ||
                   message.Contains("判斷") ||
                   message.Contains("重試") ||
                   message.Contains("PRE-STEP") ||
                   message.Contains("前步骤");
        }
        public static void Debug(string message)
        {
            if (DebugMode)
            {
                _logQueue.Add(new LogEntry { Level = LogLevel.Debug, Message = message });
            }
        }
        public static void Warn(string message)
        {
            if (DebugMode)
            {
                _logQueue.Add(new LogEntry { Level = LogLevel.Warn, Message = message });
            }
        }
        public static void Error(string message, Exception ex = null)
        {
            if (DebugMode)
            {
                _logQueue.Add(new LogEntry { Level = LogLevel.Error, Message = message, Exception = ex });
            }
        }
        private enum LogLevel
        {
            Info,
            Debug,
            Warn,
            Error
        }
        private class LogEntry
        {
            public LogLevel Level { get; set; }
            public string Message { get; set; }
            public Exception Exception { get; set; }
        }
    }
}
