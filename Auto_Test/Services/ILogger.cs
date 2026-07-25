using Serilog;
using System;
using System.IO;
namespace Auto_Test.Services
{
    public interface ILogger
    {
        void Debug(string message);
        void Info(string message);
        void Warning(string message);
        void Error(string message);
        void Error(string message, Exception exception);
        void Fatal(string message);
        void Fatal(string message, Exception exception);
    }
    public class LoggerWrapper : ILogger, IDisposable
    {
        private Serilog.ILogger _logger;
        private readonly string _logPath;
        private bool _disposed;

        public LoggerWrapper()
        {
            string logDir = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Logs");
            Directory.CreateDirectory(logDir);
            _logPath = Path.Combine(logDir, "app.log");

            _logger = CreateSerilogLogger();
        }

        /// <summary>
        /// 用於直接注入 Serilog ILogger 實例（DI 場景）
        /// </summary>
        public LoggerWrapper(Serilog.ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _logPath = null;
        }

        private Serilog.ILogger CreateSerilogLogger()
        {
            return new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.File(
                    path: _logPath,
                    rollOnFileSizeLimit: true,
                    fileSizeLimitBytes: 1 * 1024 * 1024,
                    rollingInterval: RollingInterval.Day,
                    retainedFileCountLimit: 30,
                    shared: true,
                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
                .CreateLogger();
        }

        /// <summary>
        /// 關閉目前日誌檔案（供「清空日誌」使用）
        /// 先關閉再刪除檔案，最後手動呼叫 ReopenFile 恢復寫入
        /// </summary>
        public void CloseFile()
        {
            if (_disposed) return;
            if (_logPath == null) return;

            (_logger as IDisposable)?.Dispose();
            _logger = null;
        }

        /// <summary>
        /// 重新開啟日誌檔案（供「清空日誌」使用）
        /// 必須在 CloseFile + 刪除檔案後呼叫
        /// </summary>
        public void ReopenFile()
        {
            if (_disposed) return;
            if (_logPath == null) return;

            if (_logger != null)
            {
                (_logger as IDisposable)?.Dispose();
            }

            _logger = CreateSerilogLogger();
        }

        public void Debug(string message)
        {
            _logger.Debug("{Message}", message);
        }

        public void Info(string message)
        {
            _logger.Information("{Message}", message);
        }

        public void Warning(string message)
        {
            _logger.Warning("{Message}", message);
        }

        public void Error(string message)
        {
            _logger.Error("{Message}", message);
        }

        public void Error(string message, Exception exception)
        {
            _logger.Error(exception, "{Message}", message);
        }

        public void Fatal(string message)
        {
            _logger.Fatal("{Message}", message);
        }

        public void Fatal(string message, Exception exception)
        {
            _logger.Fatal(exception, "{Message}", message);
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _disposed = true;
                (_logger as IDisposable)?.Dispose();
            }
        }
    }
}
