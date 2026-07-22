using System;
namespace Auto_Test.Configuration
{
    public class ApplicationSettings
    {
        public CommunicationSettings Communication { get; set; } = new CommunicationSettings();
        public TestSettings Test { get; set; } = new TestSettings();
        public LoggingSettings Logging { get; set; } = new LoggingSettings();
        public UISettings UI { get; set; } = new UISettings();
    }
    public class CommunicationSettings
    {
        public string SerialPortName { get; set; } = "COM1";
        public int SerialPortBaudRate { get; set; } = 115200;
        public string TcpServerAddress { get; set; } = "127.0.0.1";
        public int TcpServerPort { get; set; } = 8080;
        public int ConnectionTimeoutMs { get; set; } = 5000;
    }
    public class TestSettings
    {
        public int DefaultRetryCount { get; set; } = 3;
        public bool StopOnFailure { get; set; } = true;
        public int StepTimeoutSeconds { get; set; } = 30;
        public int RetryDelayMs { get; set; } = 1000;
        public bool EnableParallelExecution { get; set; } = false;
        public int MaxParallelSteps { get; set; } = 3;
    }
    public class LoggingSettings
    {
        public string LogLevel { get; set; } = "Info";
        public bool EnableConsoleLogging { get; set; } = true;
        public bool EnableFileLogging { get; set; } = true;
        public string LogDirectory { get; set; } = "Logs";
        public int MaxLogFileSizeMB { get; set; } = 10;
        public int MaxLogFiles { get; set; } = 5;
        public bool EnableDetailedLogging { get; set; } = false;
    }
    public class UISettings
    {
        public bool EnableAnimations { get; set; } = true;
        public bool EnableSoundEffects { get; set; } = false;
        public int RefreshIntervalMs { get; set; } = 100;
        public bool AutoScrollLog { get; set; } = true;
        public int MaxLogLines { get; set; } = 1000;
    }
}
