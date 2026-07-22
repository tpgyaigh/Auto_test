using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.通訊;
using Auto_Test.自動化;
using Auto_Test.窗口類;
using DirectShowLib;
using HalconDotNet;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static Auto_Test.基礎設施.winapi;
namespace Auto_Test.Services
{
    internal partial class ffl方法類 : IDisposable
    {
        private readonly ICommunicationService _communicationService;
        private readonly ICommunicationService _communicationService2;
        private readonly CommunicationHelper _comHelper1 = new CommunicationHelper();
        private readonly CommunicationHelper _comHelper2 = new CommunicationHelper();
        public event EventHandler<string> zx執行進度Evenhandle;
        public event EventHandler<string> EdgeTriggerReceived;
        private volatile int _edgeTriggerArmed = 1;
        private bool _disposed = false;
        public ffl方法類(ICommunicationService communicationService)
        {
            _communicationService = communicationService ?? throw new ArgumentNullException(nameof(communicationService));
            _communicationService2 = null;
            _communicationService.MessageReceived += OnMessageReceived;
        }
        public ffl方法類(ICommunicationService communicationService, ICommunicationService communicationService2)
        {
            _communicationService = communicationService ?? throw new ArgumentNullException(nameof(communicationService));
            _communicationService2 = communicationService2;
            _communicationService.MessageReceived += OnMessageReceived;
            if (_communicationService2 != null)
            {
                _communicationService2.MessageReceived += OnMessageReceived2;
            }
        }
        private void OnMessageReceived2(object sender, string message)
        {
            if (_disposed) return;
            _comHelper2.ReceivedData = message;
            _comHelper2.ResponseReceived = true;
            _comHelper2.SignalReceived();
        }
        private void OnMessageReceived(object sender, string message)
        {
            if (_disposed) return;
            _comHelper1.ReceivedData = message;
            _comHelper1.ResponseReceived = true;
            _comHelper1.SignalReceived();
            if (message != null && message.Contains("$EDGE,0,0;"))
            {
                if (Interlocked.Exchange(ref _edgeTriggerArmed, 0) == 1)
                {
                    EdgeTriggerReceived?.Invoke(this, message);
                }
            }
        }
        private bool IsConnected
        {
            get
            {
                return _communicationService.IsConnected;
            }
        }
        private bool IsConnected2
        {
            get
            {
                return _communicationService2 != null && _communicationService2.IsConnected;
            }
        }
        public void ResetEdgeTrigger()
        {
            Interlocked.Exchange(ref _edgeTriggerArmed, 1);
        }
        private double ParseWeight(string weightString)
        {
            string numberPart = weightString.Replace("g", "").Replace("+", "").Replace("-", "").Trim();
            if (double.TryParse(numberPart, out double weight))
            {
                return weight;
            }
            return 0;
        }
        private async Task WriteToSerial(string data)
        {
            await _communicationService.SendAsync(data);
        }
        private async Task WriteToSerial2Byte(byte[] data, int start, int length)
        {
            if (_communicationService2 != null)
            {
                await _communicationService2.SendByteAsync(data, start, length);
            }
        }
        private async Task WriteToSerial2(string data)
        {
            if (_communicationService2 != null)
            {
                await _communicationService2.SendAsync(data);
            }
        }
        public async Task<string> SendToSerialPort2(string data)
        {
            if (!IsConnected2)
                return "串口2未連接Failed";
            try
            {
                await WriteToSerial2(data);
                return "發送成功Pass";
            }
            catch (Exception ex)
            {
                return $"發送失敗: {ex.Message}Failed";
            }
        }
        private async Task<bool> WaitForWindowReady(IntPtr tarhw, CancellationTokenSource cts, int timeoutMs = 3000)
        {
            if (tarhw == IntPtr.Zero)
                return false;
            var startTime = DateTime.Now;
            try
            {
                int delay = 50;
                while (true)
                {
                    if ((DateTime.Now - startTime).TotalMilliseconds > timeoutMs)
                    {
                        return false;
                    }
                    if (cts.IsCancellationRequested)
                        return false;
                    if (winapi.IsWindowEnabled(tarhw) && winapi.IsWindowVisible(tarhw))
                    {
                        return true;
                    }
                    await Task.Delay(delay, cts.Token);
                    delay = Math.Min(delay * 2, 100);
                }
            }
            catch (OperationCanceledException)
            {
                return false;
            }
            catch (Exception ex)
            {
                Logger.Error($"等待窗口就绪时发生异常: {ex.Message}");
                return false;
            }
        }
        private void zx_program(object sender, string e)
        {
            zx執行進度Evenhandle?.Invoke(this, e);
        }
        [DllImport("user32.dll")]
        static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")]
        static extern int GetSystemMetrics(int nIndex);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool IsWindow(IntPtr hWnd);
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);
        [StructLayout(LayoutKind.Sequential)]
        struct INPUT
        {
            public uint type;
            public MOUSEINPUT mi;
        }
        [StructLayout(LayoutKind.Sequential)]
        struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
            public Rectangle ToRectangle()
            {
                return new Rectangle(Left, Top, Right - Left, Bottom - Top);
            }
        }
        const int BM_CLICK = 0x00F5;
        const int WM_LBUTTONDOWN = 0x0201;
        const int WM_LBUTTONUP = 0x0202;
        const int MK_LBUTTON = 0x0001;
        const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        const uint MOUSEEVENTF_LEFTUP = 0x0004;
        const uint MOUSEEVENTF_ABSOLUTE = 0x8000;
        const uint INPUT_MOUSE = 0;
        #region IDisposable 实现
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }
        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _communicationService.MessageReceived -= OnMessageReceived;
                    if (_communicationService2 != null)
                    {
                        _communicationService2.MessageReceived -= OnMessageReceived2;
                    }
                    _comHelper1.Dispose();
                    _comHelper2.Dispose();
                }
                _disposed = true;
            }
        }
        ~ffl方法類()
        {
            Dispose(false);
        }
        #endregion
        public string EnableOrDisableCamera(string cameraName, bool enable)
        {
            return DeviceManager.EnableOrDisableCamera(cameraName, enable);
        }
    }
}
