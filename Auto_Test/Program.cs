using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using MediatR;
using Auto_Test.基礎設施;
using Auto_Test.Configuration;
using Auto_Test.Services;
using Auto_Test.窗口類;
namespace Auto_Test
{
    internal static class Program
    {
        public static MySettingStruct GlobeSetting;
        static bool createdNew;
        /// <summary>
        /// 應用程式的主要進入點。
        /// </summary>
[STAThread]
        static void Main()
        {
            try
            {
TaskScheduler.UnobservedTaskException += TaskScheduler_UnobservedTaskException;
AppDomain.CurrentDomain.UnhandledException += new System.UnhandledExceptionEventHandler(CurrentDomain_UnhandledException);
GlobeSetting = ConfigManager.LoadConfig();
            Mutex mutex = null;
            try
            {
                mutex = new Mutex(true, @"Global\Auto_Test", out createdNew);
                if (createdNew)
                {
                    Application.EnableVisualStyles();
                    Application.SetCompatibleTextRenderingDefault(false);
                    // 初始化 ServiceFactory
                    ServiceFactory.Initialize();
                    // 获取 Mediator 并启动主窗体
                    var mediator = ServiceFactory.GetMediator();
                    Application.Run(new Form1(mediator));
                }
                else
                {
                    WriteLog("嘗試激活已存在的實例...");
                    ActivateExistingInstance();
                    WriteLog("實例激活完成");
                    Thread.Sleep(1000);
                    MessageBox.Show("程序已經在運行了！".Gettext(), "提示".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    WriteLog("顯示提示框並退出新實例");
                    Application.Exit();
                }
            }
            catch (AbandonedMutexException)
            {
                // 前一個實例異常終止，Mutex 被遺棄，仍在當前線程持有
                WriteLog("檢測到遺棄的 Mutex，已重新取得所有權");
                createdNew = true;
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                ServiceFactory.Initialize();
                var mediator = ServiceFactory.GetMediator();
                Application.Run(new Form1(mediator));
            }
            }
            catch (Exception ex)
            {
                WriteLog($"Main 方法發生未捕獲的異常: {ex.GetType().Name} - {ex.Message}");
                WriteLog($"堆疊追蹤: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    WriteLog($"內部異常: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
                MessageBox.Show($"程序啟動失敗:\n{ex.GetType().Name}: {ex.Message}\n\n詳細信息請查看日誌文件",
                    "嚴重錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                WriteLog("=== 程序啟動結束 ===");
            }
        }
        private static void WriteLog(string message)
        {
            try
            {
                string logDir = Path.Combine(Application.StartupPath, "Logs");
                if (!Directory.Exists(logDir))
                    Directory.CreateDirectory(logDir);
                string logFile = Path.Combine(logDir, "app.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INIT] {message}\n";
                File.AppendAllText(logFile, logMessage, Encoding.UTF8);
            }
            catch { }
        }
        private static void ActivateExistingInstance()
        {
            Process current = Process.GetCurrentProcess();
            foreach (Process process in Process.GetProcessesByName(current.ProcessName))
            {
                if (process.Id != current.Id)
                {
                    IntPtr handle = process.MainWindowHandle;
                    if (handle != IntPtr.Zero)
                    {
                        winapi.BringToFront(handle);
                    }
                    break;
                }
            }
        }
        static void TaskScheduler_UnobservedTaskException(object sender, UnobservedTaskExceptionEventArgs e)
        {
            //task线程内未处理捕获
            MessageBox.Show("Task线程异常：" + e.Exception.Message + GetExceptionLocation(e.Exception));
            e.SetObserved();//设置该异常已察觉（这样处理后就不会引起程序崩溃）
        }
        static void CurrentDomain_UnhandledException(object sender, System.UnhandledExceptionEventArgs e)
        {
            StringBuilder sbEx = new StringBuilder();
            if (e.IsTerminating)
            {
                sbEx.Append("非UI线程发生致命错误");
            }
            sbEx.Append("非UI线程异常：");
            if (e.ExceptionObject is Exception)
            {
                sbEx.Append(((Exception)e.ExceptionObject).Message);
            }
            else
            {
                sbEx.Append(e.ExceptionObject);
            }
            sbEx.AppendLine(GetExceptionLocation(e.ExceptionObject as Exception));
            MessageBox.Show(sbEx.ToString());
        }
        // 辅助方法：获取异常位置详细信息
        private static string GetExceptionLocation(Exception ex)
        {
            // 获取最内层异常
            var innerEx = ex;
            while (innerEx.InnerException != null)
            {
                innerEx = innerEx.InnerException;
            }
            // 获取堆栈跟踪
            var stackTrace = new StackTrace(innerEx, true);
            foreach (StackFrame frame in stackTrace.GetFrames())
            {
                // 获取有代码位置信息的帧
                if (frame.GetFileName() != null)
                {
                    var method = frame.GetMethod();
                    return $"{Path.GetFileName(frame.GetFileName())} line {frame.GetFileLineNumber()} col {frame.GetFileColumnNumber()} in {method.DeclaringType?.Name}.{method.Name}()";
                }
            }
            return "Unknown location";
        }
    }
}
