using Auto_Test.基礎設施;
using System;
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
    public class LoggerWrapper : ILogger
    {
        public void Debug(string message)
        {
            Logger.Debug(message);
        }
        public void Info(string message)
        {
            Logger.Info(message);
        }
        public void Warning(string message)
        {
            Logger.Warn(message);
        }
        public void Error(string message)
        {
            Logger.Error(message);
        }
        public void Error(string message, Exception exception)
        {
            Logger.Error($"{message}\n異常: {exception.GetType().Name}\n消息: {exception.Message}\n堆棧: {exception.StackTrace}");
        }
        public void Fatal(string message)
        {
            Logger.Error($"[FATAL] {message}");
        }
        public void Fatal(string message, Exception exception)
        {
            Logger.Error($"[FATAL] {message}\n異常: {exception.GetType().Name}\n消息: {exception.Message}\n堆棧: {exception.StackTrace}");
        }
    }
}
