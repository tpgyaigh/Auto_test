using Auto_Test.基礎設施;
using Auto_Test.Requests.Test;
using Auto_Test.Services;
using Auto_Test.通訊;
using Auto_Test.自動化;
using Auto_Test.輔助工具;
using HalconDotNet;
using MediatR;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Auto_Test.基礎設施.winapi;
using MessageBox = System.Windows.MessageBox;
using Path = System.IO.Path;
namespace Auto_Test.窗口類
{
    public partial class Form1 : Form
    {
        private ImmutableList<SaveFile> Mylist;
        private SaveFile NowWindow = new SaveFile();
        private DynamicFunctionInvoker hs函數調用;
        private CancellationTokenSource cts;
        private bool _isTestRunning = false;
        private HTuple hv_DataCodeHandle1 = new HTuple();
        private 監控文件夾文件 jk監控文件;
        private InputRecorder recorder = new InputRecorder();
        private ffl方法類 multiFunc;
        public static bool RecordKeyboard = false;
        private ILogger _logger;
        private ICommunicationService _serialPortService;
        private ICommunicationService _serialPortService2;
        private ICommunicationService _tcpService;
        private ITestOrchestrator _testOrchestrator;
        private readonly IMediator _mediator;
        // TCP消息队列
        private readonly BlockingCollection<string> _tcpMessageQueue = new BlockingCollection<string>();
        private CancellationTokenSource _queueProcessingCts;
        public Form1(IMediator mediator)
        {
            try
            {
                _mediator = mediator;
                InitializeComponent();
                ResultLabel.Spring = true;
                ActlistCombox.MaxDropDownItems = 20;
                ActlistCombox.DropDownHeight = 420;
                ActlistCombox.ItemHeight = 18;
                this.DoubleBuffered = true;
                cts?.Dispose();
                cts = new CancellationTokenSource();
                Mylist = ImmutableList.Create<SaveFile>();
            }
            catch (Exception ex)
            {
                WriteStartupLog($"Form1 構造函數發生異常: {ex.GetType().Name} - {ex.Message}");
                WriteStartupLog($"堆疊追蹤: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    WriteStartupLog($"內部異常: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
                throw;
            }
        }
        private void InitializeIdleTimer()
        {
            _idleTimer = new System.Windows.Forms.Timer();
            _idleTimer.Interval = 60000;
            _idleTimer.Tick += IdleTimer_Tick;
            _idleTimer.Start();
        }
        // 创建测试回调函数的辅助方法
        private async void IdleTimer_Tick(object sender, EventArgs e)
        {
            TimeSpan elapsed = DateTime.Now - _lastStepRunTime;
            if (elapsed.TotalMinutes >= 3)
            {
                await 亮燈("黃", cts);
                Logger.Info("開始呆滯");
            }
        }
        private static readonly string 日誌目錄 = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory, "Logs");

        private static void WriteStartupLog(string message)
        {
            try
            {
                if (!Directory.Exists(日誌目錄))
                    Directory.CreateDirectory(日誌目錄);
                string logFile = Path.Combine(日誌目錄, "app.log");
                string logMessage = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INIT] {message}\n";
                System.IO.File.AppendAllText(logFile, logMessage, System.Text.Encoding.UTF8);
            }
            catch { }
        }
        public static bool EnsureAdminPrivileges()
        {
            var identity = WindowsIdentity.GetCurrent();
            var principal = new WindowsPrincipal(identity);
            if (!principal.IsInRole(WindowsBuiltInRole.Administrator))
            {
                MessageBox.Show("請以管理員身份運行程序,否則程序功能會有問題".Gettext(), "Error");
                return false;
            }
            return true;
        }
        private string GloabSN = string.Empty;
        private void 初始化COBbobox命令清單()
        {
            var displayList = Extentions.GetJobTypeDisplayList();
            foreach (var item in displayList)
            {
                ActlistCombox.Items.Add(item.Gettext());
            }
        }
        private void 註冊熱鍵()
        {
            //winapi.RegisterHotKey(this.Handle, 247696411, 0, Keys.F5); //注册热键
            winapi.RegisterHotKey(this.Handle, 247696411, KeyModifiers.Ctrl, Keys.G);
            winapi.RegisterHotKey(this.Handle, 247696414, 0, Keys.F4); //注册热键
            winapi.RegisterHotKey(this.Handle, 247696412, 0, Keys.F2); //注册热键
        }
        [System.Security.Permissions.PermissionSet(System.Security.Permissions.SecurityAction.Demand, Name = "FullTrust")]
        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                // The WM_ACTIVATEAPP message occurs when the application
                // becomes the active application or becomes inactive.
                case 0x0312:
                    if (m.WParam.ToInt32() == 247696411)//Control+G kjj
                    {
                    }
                    if (m.WParam.ToInt32() == 247696412)//F2
                    {
                        開始測試_Click(null, null);

                        //cts = new CancellationTokenSource();

                        //IntPtr iwp = winapi.FindWindow(null, "Next");
                        //if (iwp != IntPtr.Zero)
                        //    winapi.SendMessage(iwp, winapi.WM_CLOSE, 0, 0);
                        //// 记录测试开始时间，用于计算空闲时间
                        //_testStartTime = DateTime.Now;
                        //// 使用 MediatR 发送开始测试请求
                        //cts = new CancellationTokenSource();
                        //// 使用 MediatR 发送开始测试请求
                        //var callbacks = CreateTestCallbacks();//點擊開始測試按鈕,含有亮綠燈
                        //var request = new StartTestRequest
                        //{
                        //    TestSteps = Mylist,
                        //    CancellationTokenSource = cts,
                        //    TestStartTime = _testStartTime,
                        //    SerialNumber = GloabSN,
                        //    UpdateUI = callbacks.Item1,
                        //    UpdateResultLabel = callbacks.Item2,
                        //    ShowTestCompleteDialog = callbacks.Item3,
                        //    ShowAlert = callbacks.Item4
                        //};
                        //_mediator.Send(request, cts.Token);
                    }
                    if (m.WParam.ToInt32() == 247696414)//F4
                    {
                        if (ActlistCombox.SelectedItem.ToString().Equals("錄製鍵鼠動作".Gettext()) || RecordKeyboard == true)
                        {
                            if (!recorder.IsRecording)
                            {
                                FloatingBubble.Show("錄製開始");
                                recorder.StartRecording();
                            }
                            else
                            {
                                recorder.StopRecording();
                                NowWindow.js鍵鼠錄製list = recorder._recordedEvents;
                                FloatingBubble.Show("錄製完成".Gettext());
                                RecordKeyboard = false;
                            }
                        }
                    }
                    break;
            }
            base.WndProc(ref m);
        }
        private bool CheckTitleWithFolder(string title)
        {
            try
            {
                // 获取可执行文件所在目录
                var execPath = System.Windows.Forms.Application.ExecutablePath;
                // 统一处理路径分隔符
                var directory = Path.GetDirectoryName(execPath.Replace('\\', '/'));
                if (string.IsNullOrEmpty(directory))
                    return (false);
                // 获取文件夹名称（跨平台方式）
                var folderName = Path.GetFileName(directory.TrimEnd(Path.DirectorySeparatorChar));
                return (string.Equals(title, folderName));
            }
            catch (Exception ex)
            {
                // 添加平台相关错误处理
                if (ex is PlatformNotSupportedException)
                {
                    return (false);
                }
                return (false);
            }
        }
        public static string GetProgramDirectoryName()
        {
            // 获取程序路径
            string programPath = Assembly.GetEntryAssembly().Location;
            // 处理特殊情况的备选方案
            if (string.IsNullOrEmpty(programPath))
            {
                programPath = AppDomain.CurrentDomain.BaseDirectory;
            }
            // 获取目录路径
            string directoryPath = Path.GetDirectoryName(programPath);
            // 确保正确处理根目录
            if (string.IsNullOrEmpty(directoryPath))
            {
                // 备用方法：从完整路径提取
                return Path.GetFileName(Path.GetPathRoot(programPath));
            }
            // 检查是否为根目录
            string rootPath = Path.GetPathRoot(directoryPath);
            if (rootPath.Equals(directoryPath, StringComparison.OrdinalIgnoreCase))
            {
                // 处理根目录：返回驱动器号 (C:)
                return rootPath.TrimEnd('\\');
            }
            // 返回最后一级文件夹名称
            return new DirectoryInfo(directoryPath).Name;
        }
        private Stopwatch sw = new Stopwatch();
        private DateTime _lastTestCompleteTime = DateTime.Now;
        private DateTime _testStartTime;
        private List<SaveFile> templist = new List<SaveFile>();
        private System.Windows.Forms.Timer _idleTimer;
        public DateTime _lastStepRunTime = DateTime.Now;
        /// <summary>
        /// 新協議：最近一次檢測結果（OK / NG）
        /// </summary>
        private string _lastTestResult = string.Empty;
        /// <summary>
        /// 新協議：最近一次檢測的條碼/序號
        /// </summary>
        private string _lastTestSN = string.Empty;
        /// <summary>
        /// 新協議：是否有已完成的檢測結果可供讀取
        /// </summary>
        private bool _hasCompletedResult = false;
        /// <summary>
        /// 同步更新UI，確保UI更新完成後才繼續執行
        /// </summary>
        private void UpdateUISync(Action action)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(action);
            }
            else
            {
                action();
            }
        }
        bool oneceuse = false;

        public async Task HandleAlertAsync()
        {
            開始測試.Enabled = true;
            this.TopMost = true;
            this.TopMost = false;
            await 指示燈("紅", cts);
            await Task.Delay(500);
            multiFunc?.ResetEdgeTrigger();
        }

        public async Task HandleTestCompleteDialogAsync()
        {
            double 運行時間 = sw.Elapsed.TotalSeconds;
            double 空閒時間 = (_testStartTime - _lastTestCompleteTime).TotalSeconds;
            IntPtr iwp = winapi.FindWindow(null, "Next");
            if (iwp != IntPtr.Zero)
                winapi.SendMessage(iwp, winapi.WM_CLOSE, 0, 0);
            NextForm nf = new NextForm(運行時間 - 空閒時間, 空閒時間);
            sw.Restart();
            _lastTestCompleteTime = DateTime.Now;
            開始測試.Enabled = true;
            await 指示燈("綠", cts);
            multiFunc?.ResetEdgeTrigger();
            if (nf.ShowDialog() == DialogResult.OK)
            {
                Logger.Info("[TEST]彈窗開始測試-----".Gettext());
                _testStartTime = DateTime.Now;
                cts?.Dispose();
                cts = new CancellationTokenSource();
                await 指示燈("無", cts);
                var newRequest = new StartTestRequest
                {
                    TestSteps = Mylist,
                    CancellationTokenSource = cts,
                    TestStartTime = _testStartTime,
                    SerialNumber = GloabSN
                };
                _ = _mediator.Send(newRequest, cts.Token);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            winapi.UnregisterHotKey(this.Handle, 247696411);
            winapi.UnregisterHotKey(this.Handle, 247696412);
            winapi.UnregisterHotKey(this.Handle, 247696414);
            if (!cts.IsCancellationRequested)
                cts.Cancel();
            hv_DataCodeHandle1 = null;
            // 断开 TCP 消息订阅
            if (_tcpService != null)
            {
                _tcpService.MessageReceived -= Client_DataReceived;
                _tcpService.ConnectionStateChanged -= Client_ConnectionStateChanged;
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                WriteStartupLog("=== Form1_Load 開始 ===");
                WriteStartupLog("註冊窗口事件處理程序...");
                this.LocationChanged += ZCKZ主窗口_位置改变;
                this.Resize += ZCKZ主窗口_Resize;
                WriteStartupLog("窗口事件處理程序註冊完成");
                WriteStartupLog("開始後台初始化...");
                Task.Run(async () =>
                {
                    await InitializeApplicationAsync();
                });
                WriteStartupLog("=== Form1_Load 完成 ===");
            }
            catch (Exception ex)
            {
                WriteStartupLog($"Form1_Load 發生異常: {ex.GetType().Name} - {ex.Message}");
                WriteStartupLog($"堆疊追蹤: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    WriteStartupLog($"內部異常: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
                throw;
            }
        }
        private async Task InitializeApplicationAsync()
        {
            try
            {
                WriteStartupLog("步驟1: 初始化服務...");
                ServiceFactory.Initialize();
                ServiceFactory.SetForm(this);
                _logger = ServiceFactory.GetLogger();
                _serialPortService = ServiceFactory.GetSerialPortService();
                _serialPortService2 = ServiceFactory.GetSerialPortService2();
                _tcpService = ServiceFactory.GetTcpService();
                WriteStartupLog("步驟1完成: 服務初始化完畢");
                WriteStartupLog("步驟2: 檢查管理員權限...");
                this.BeginInvoke((MethodInvoker)delegate
                {
                    EnsureAdminPrivileges();
                    winapi.BringToFront(this.Handle);
                });
                WriteStartupLog("步驟2完成: 管理員權限檢查完畢");
                WriteStartupLog("步驟3: 初始化語言...");
                _logger.Info("開啟程式".Gettext());
                this.BeginInvoke((MethodInvoker)delegate
                {
                    SystemLanguage.Instance.Init每個控件(this);
                });
                WriteStartupLog("步驟3完成: 語言初始化完畢");
                WriteStartupLog("步驟4: 初始化菜單...");
                this.BeginInvoke((MethodInvoker)delegate
                {
                    初始化菜單(menuStrip);
                    初始化Datagrid(DataGridView1);
                    註冊熱鍵();
                    初始化COBbobox命令清單();
                    ActlistCombox.SelectedIndex = 0;
                });
                WriteStartupLog("步驟4完成: 菜單初始化完畢");
                WriteStartupLog("步驟5: 初始化功能服務...");
                multiFunc?.Dispose();
                multiFunc = new ffl方法類(_serialPortService, _serialPortService2);
                hs函數調用 = new DynamicFunctionInvoker(multiFunc);
                ServiceFactory.InitializeTestServices(hs函數調用);
                _testOrchestrator = ServiceFactory.GetTestOrchestrator();
                hs函數調用.jd報告進度 += bj進度;
                hs函數調用.ReloadMethodDictionary();
                WriteStartupLog("步驟5完成: 功能服務初始化完畢");
                WriteStartupLog("步驟6: 註冊事件處理...");
                multiFunc.EdgeTriggerReceived += (sender, e) =>
                {
                    if (開始測試.Enabled)
                    {
                        if (開始測試.InvokeRequired)
                        {
                            開始測試.Invoke(new Action(() =>
                            {
                                if (開始測試.Enabled)
                                {
                                    開始測試_Click(null, null);
                                }
                            }));
                        }
                        else
                        {
                            開始測試_Click(null, null);
                        }
                    }
                };
                _tcpService.MessageReceived += Client_DataReceived;
                _tcpService.ConnectionStateChanged += Client_ConnectionStateChanged;
                WriteStartupLog("步驟6完成: 事件處理註冊完畢");
                WriteStartupLog("步驟7: 初始化TCP消息隊列...");
                _queueProcessingCts = new CancellationTokenSource();
                _ = Task.Run(() => 處理Tcp消息队列Async(_queueProcessingCts.Token), _queueProcessingCts.Token);
                WriteStartupLog("步驟7完成: TCP消息隊列初始化完畢");
                WriteStartupLog("步驟8: 檢查使用模式...");
                if (!Program.GlobeSetting.使用模式.Equals("Manual"))
                {
                    WriteStartupLog("使用模式: 自動作業");
                    string ip = Program.GlobeSetting.服務器IP;
                    int port = Program.GlobeSetting.服務器端口;
                    WriteStartupLog($"自動連接服務器: {ip}:{port}");
                    Logger.Info($"[SERVER] Auto connecting to {Program.GlobeSetting.服務器IP}:{Program.GlobeSetting.服務器端口}");
                    var isrun = _tcpService.ConnectTcpAsync(Program.GlobeSetting.服務器IP, Program.GlobeSetting.服務器端口);
                    WriteStartupLog("TCP 服務連接請求已發送");
                }
                else
                {
                    WriteStartupLog("使用模式: 人工作業");
                }
                WriteStartupLog("步驟8完成: 使用模式檢查完畢");
                WriteStartupLog("步驟9: 初始化串口...");
                string comport = Program.GlobeSetting.通訊Port;
                string comport2 = Program.GlobeSetting.稱重Port;
                if (!string.IsNullOrEmpty(comport))
                {
                    WriteStartupLog($"初始化串口: {comport}");
                    if (await _serialPortService.ConnectSerialAsync(comport, 115200))
                    {
                        WriteStartupLog($"串口服務連接成功: {comport}");
                    }
                    else
                    {
                        WriteStartupLog($"串口服務連接失敗: {comport}");
                    }
                }
                if (!string.IsNullOrEmpty(comport2))
                {
                    WriteStartupLog($"初始化串口2: {comport2}");
                    if (await _serialPortService2.ConnectSerialAsync(comport2, 9600))
                    {
                        WriteStartupLog($"串口服務2連接成功: {comport2}");
                    }
                    else
                    {
                        WriteStartupLog($"串口服務2連接失敗: {comport2}");
                    }
                }
                WriteStartupLog("步驟9完成: 串口初始化完畢");
                WriteStartupLog("步驟10: 刷新攝像頭列表...");
                try
                {
                    HTuple hv_Information, hv_ValueList;
                    HOperatorSet.InfoFramegrabber("DirectShow", "device", out hv_Information, out hv_ValueList);
                    string[] cameraList = new string[hv_ValueList.Length];
                    for (int i = 0; i < hv_ValueList.Length; i++)
                    {
                        cameraList[i] = hv_ValueList[i].S;
                    }
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        攝像頭combobox.Items.Clear();
                        if (cameraList.Length > 0)
                        {
                            foreach (string camera in cameraList)
                            {
                                攝像頭combobox.Items.Add(camera);
                            }
                            攝像頭combobox.SelectedIndex = 0;
                        }
                    });
                    WriteStartupLog("步驟10完成: 攝像頭列表刷新完畢");
                }
                catch (Exception ex)
                {
                    WriteStartupLog($"刷新攝像頭發生異常: {ex.GetType().Name} - {ex.Message}");
                }
                WriteStartupLog("步驟11: 創建 Data Code 2D Model...");
                try
                {
                    HTuple genParamNames = new HTuple("small_modules_robustness", "module_size_min");
                    HTuple genParamValues = new HTuple("high", 1);
                    HOperatorSet.CreateDataCode2dModel("Data Matrix ECC 200", genParamNames, genParamValues, out hv_DataCodeHandle1);
                    WriteStartupLog("Data Code 2D Model 創建完成");
                    this.BeginInvoke((MethodInvoker)delegate
                    {
                        this.ResultLabel.Text = "Init Done";
                        WriteStartupLog("ResultLabel 已更新為 'Init Done'");
                        hWindowControl1.HalconWindow.SetColor("yellow");
                        hWindowControl1.HalconWindow.SetTposition(10, 10);
                        foreach (var bb in Mylist)
                        {
                            if (bb.bz步驟信息.bzlx步驟類型 == JobType.VisualInspectionBlemish)
                            {
                                jk監控文件 = new 監控文件夾文件("C:/AUTO", bb.EMESReturnPath);
                                bb.hylj黑印路徑.删除此路径下最旧的bmp文件();
                            }
                        }
                        for (var i = 0; i < Mylist.Count; i++)
                        {
                            if (Mylist.ElementAt(i).bz步驟信息.bzlx步驟類型 == JobType.OpenCameraforScanning)
                            {
                                if (hv_DataCodeHandle1 == null)
                                {
                                    MessageBox.Show("創建讀碼句柄錯誤".Gettext());
                                }
                                Mylist.ElementAt(i).hv_handle = hv_DataCodeHandle1;
                                Mylist.ElementAt(i).WindowID = hWindowControl1.HalconID;
                                if (Mylist.ElementAt(i).白碼黑底)
                                {
                                    HOperatorSet.SetDataCode2dParam(hv_DataCodeHandle1, "polarity", "light_on_dark");
                                }
                                if (Mylist.ElementAt(i).抑製反光)
                                {
                                    HOperatorSet.SetDataCode2dParam(hv_DataCodeHandle1, "contrast_tolerance", "high");
                                    HOperatorSet.SetDataCode2dParam(hv_DataCodeHandle1, "default_parameters", "enhanced_recognition");
                                }
                            }
                        }
                    });
                    WriteStartupLog("步驟11完成: Data Code 2D Model 創建完畢");
                }
                catch (Exception ex)
                {
                    WriteStartupLog($"創建 Data Code 2D Model 失敗: {ex.GetType().Name} - {ex.Message}");
                }
                WriteStartupLog("步驟12: 啟動計時器...");
                _lastTestCompleteTime = DateTime.Now;
                sw.Start();
                InitializeIdleTimer();
                WriteStartupLog("步驟12完成: 計時器啟動完畢");
                WriteStartupLog("=== 所有初始化步驟完成 ===");
            }
            catch (Exception ex)
            {
                WriteStartupLog($"初始化應用發生異常: {ex.GetType().Name} - {ex.Message}");
                WriteStartupLog($"堆疊追蹤: {ex.StackTrace}");
                if (ex.InnerException != null)
                {
                    WriteStartupLog($"內部異常: {ex.InnerException.GetType().Name} - {ex.InnerException.Message}");
                }
            }
        }
        #region 子窗口
        private ZCK子窗口 子窗口;
        #endregion 子窗口
        // 释放资源
        // 释放资源
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                try
                {
                    // 取消队列处理并完成添加
                    if (_queueProcessingCts != null && !_queueProcessingCts.IsCancellationRequested)
                    {
                        _queueProcessingCts.Cancel();
                    }
                    if (_tcpMessageQueue != null && !_tcpMessageQueue.IsAddingCompleted)
                    {
                        _tcpMessageQueue.CompleteAdding();
                    }
                    // 释放 ffl辅助类 实例
                    multiFunc?.Dispose();
                    // 释放通信服务（串口、TCP）
                    try { (_serialPortService as IDisposable)?.Dispose(); }
                    catch { }
                    try { (_serialPortService2 as IDisposable)?.Dispose(); }
                    catch { }
                    try { (_tcpService as IDisposable)?.Dispose(); }
                    catch { }
                    // 释放 Token
                    _queueProcessingCts?.Dispose();
                    _tcpMessageQueue?.Dispose();
                    // 释放 CancellationTokenSource
                    // Form1_FormClosing 可能已经 Cancel 过，这里安全释放
                    try { cts?.Cancel(); } catch { }
                    try { cts?.Dispose(); } catch { }
                }
                catch
                {
                    // 关闭时静默处理所有异常，不弹窗
                }
            }
            base.Dispose(disposing);
        }
    }
}
