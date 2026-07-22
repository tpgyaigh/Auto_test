using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Newtonsoft.Json;
namespace Auto_Test.自動化
{
    public class InputRecorder
    {
        #region Win32 API 声明 (完全解决歧义问题)
        private const int WH_KEYBOARD_LL = 13;
        private const int WH_MOUSE_LL = 14;
        private const int WM_KEYDOWN = 0x0100;
        private const int WM_KEYUP = 0x0101;
        private const int WM_MOUSEMOVE = 0x0200;
        private const int WM_LBUTTONDOWN = 0x0201;
        private const int WM_LBUTTONUP = 0x0202;
        private const int WM_RBUTTONDOWN = 0x0204;
        private const int WM_RBUTTONUP = 0x0205;
        private const int WM_MBUTTONDOWN = 0x0207;
        private const int WM_MBUTTONUP = 0x0208;
        private const int WM_MOUSEWHEEL = 0x020A;
        private const int INPUT_MOUSE = 0;
        private const int INPUT_KEYBOARD = 1;
        private const int KEYEVENTF_KEYUP = 0x0002;
        [StructLayout(LayoutKind.Sequential)]
        private struct KBDLLHOOKSTRUCT
        {
            public int vkCode;
            public int scanCode;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public int mouseData;
            public int flags;
            public int time;
            public IntPtr dwExtraInfo;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct POINT
        {
            public int x;
            public int y;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct INPUT
        {
            public int type;
            public INPUTUNION u;
        }
        [StructLayout(LayoutKind.Explicit)]
        private struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
            [FieldOffset(0)] public KEYBDINPUT ki;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public int mouseData;
            public int dwFlags;
            public int time;
            public IntPtr dwExtraInfo;
        }
        [StructLayout(LayoutKind.Sequential)]
        private struct KEYBDINPUT
        {
            public short wVk;
            public short wScan;
            public int dwFlags;
            public int time;
            public IntPtr dwExtraInfo;
        }
        private delegate IntPtr LowLevelKeyboardProc(int nCode, IntPtr wParam, IntPtr lParam);
        private delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true, EntryPoint = "SetWindowsHookEx")]
        private static extern IntPtr SetKeyboardHook(int idHook, LowLevelKeyboardProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true, EntryPoint = "SetWindowsHookEx")]
        private static extern IntPtr SetMouseHook(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        private static extern IntPtr GetModuleHandle(string lpModuleName);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);
        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);
        [DllImport("user32.dll")]
        private static extern void mouse_event(uint dwFlags, uint dx, uint dy, uint dwData, UIntPtr dwExtraInfo);
        #endregion
        #region 事件记录结构
        public enum InputEventType
        {
            KeyDown,
            KeyUp,
            MouseMove,
            MouseDown,
            MouseUp,
            MouseWheel
        }
        public class InputEvent
        {
            public InputEventType EventType { get; set; }
            public long Timestamp { get; set; }
            public Keys KeyCode { get; set; }
            public int MouseX { get; set; }
            public int MouseY { get; set; }
            public MouseButtons MouseButton { get; set; }
            public int WheelDelta { get; set; }
        }
        #endregion
        public List<InputEvent> _recordedEvents = new List<InputEvent>();
        private IntPtr _keyboardHookId = IntPtr.Zero;
        private IntPtr _mouseHookId = IntPtr.Zero;
        private Stopwatch _stopwatch = new Stopwatch();
        private bool _isRecording = false;
        private bool _isPlaying = false;
        #region 录制功能
        public void StartRecording()
        {
            if (_isRecording) return;
            _recordedEvents.Clear();
            _stopwatch.Restart();
            _isRecording = true;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                _keyboardHookId = SetKeyboardHook(
                    WH_KEYBOARD_LL,
                    KeyboardHookProc,
                    GetModuleHandle(curModule.ModuleName),
                    0);
            }
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                _mouseHookId = SetMouseHook(
                    WH_MOUSE_LL,
                    MouseHookProc,
                    GetModuleHandle(curModule.ModuleName),
                    0);
            }
        }
        public void StopRecording()
        {
            if (!_isRecording) return;
            UnhookWindowsHookEx(_keyboardHookId);
            UnhookWindowsHookEx(_mouseHookId);
            _stopwatch.Stop();
            _isRecording = false;
        }
        private IntPtr KeyboardHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                KBDLLHOOKSTRUCT kbInfo = (KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT));
                Keys key = (Keys)kbInfo.vkCode;
                if (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_KEYUP)
                {
                    InputEventType eventType = wParam == (IntPtr)WM_KEYDOWN ? InputEventType.KeyDown : InputEventType.KeyUp;
                    if(key!=Keys.F4)
                    _recordedEvents.Add(new InputEvent
                    {
                        EventType = eventType,
                        Timestamp = _stopwatch.ElapsedMilliseconds,
                        KeyCode = key
                    });
                }
            }
            return CallNextHookEx(_keyboardHookId, nCode, wParam, lParam);
        }
        private IntPtr MouseHookProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                MSLLHOOKSTRUCT mouseInfo = (MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(MSLLHOOKSTRUCT));
                int x = mouseInfo.pt.x;
                int y = mouseInfo.pt.y;
                switch ((int)wParam)
                {
                    case WM_MOUSEMOVE:
                        _recordedEvents.Add(new InputEvent
                        {
                            EventType = InputEventType.MouseMove,
                            Timestamp = _stopwatch.ElapsedMilliseconds,
                            MouseX = x,
                            MouseY = y
                        });
                        break;
                    case WM_LBUTTONDOWN:
                    case WM_RBUTTONDOWN:
                    case WM_MBUTTONDOWN:
                        MouseButtons button = GetMouseButton(wParam);
                        _recordedEvents.Add(new InputEvent
                        {
                            EventType = InputEventType.MouseDown,
                            Timestamp = _stopwatch.ElapsedMilliseconds,
                            MouseX = x,
                            MouseY = y,
                            MouseButton = button
                        });
                        break;
                    case WM_LBUTTONUP:
                    case WM_RBUTTONUP:
                    case WM_MBUTTONUP:
                        button = GetMouseButton(wParam);
                        _recordedEvents.Add(new InputEvent
                        {
                            EventType = InputEventType.MouseUp,
                            Timestamp = _stopwatch.ElapsedMilliseconds,
                            MouseX = x,
                            MouseY = y,
                            MouseButton = button
                        });
                        break;
                    case WM_MOUSEWHEEL:
                        int delta = (short)((mouseInfo.mouseData >> 16) & 0xffff);
                        _recordedEvents.Add(new InputEvent
                        {
                            EventType = InputEventType.MouseWheel,
                            Timestamp = _stopwatch.ElapsedMilliseconds,
                            MouseX = x,
                            MouseY = y,
                            WheelDelta = delta
                        });
                        break;
                }
            }
            return CallNextHookEx(_mouseHookId, nCode, wParam, lParam);
        }
        private MouseButtons GetMouseButton(IntPtr wParam)
        {
            switch ((int)wParam)
            {
                case WM_LBUTTONDOWN:
                case WM_LBUTTONUP:
                    return MouseButtons.Left;
                case WM_RBUTTONDOWN:
                case WM_RBUTTONUP:
                    return MouseButtons.Right;
                case WM_MBUTTONDOWN:
                case WM_MBUTTONUP:
                    return MouseButtons.Middle;
                default:
                    return MouseButtons.None;
            }
        }
        #endregion
        #region 回放功能
        public void Playback()
        {
            if (_isPlaying || _recordedEvents.Count == 0) return;
            _isPlaying = true;
            Stopwatch playbackTimer = new Stopwatch();
            playbackTimer.Start();
            try
            {
                long lastTimestamp = 0;
                foreach (var e in _recordedEvents)
                {
                    long elapsed = playbackTimer.ElapsedMilliseconds;
                    long waitTime = e.Timestamp - lastTimestamp;
                    if (waitTime > 0)
                    {
                        Thread.Sleep((int)waitTime);
                    }
                    lastTimestamp = e.Timestamp;
                    switch (e.EventType)
                    {
                        case InputEventType.KeyDown:
                            SimulateKeyDown(e.KeyCode);
                            break;
                        case InputEventType.KeyUp:
                            SimulateKeyUp(e.KeyCode);
                            break;
                        case InputEventType.MouseMove:
                            SetCursorPos(e.MouseX, e.MouseY);
                            break;
                        case InputEventType.MouseDown:
                            SetCursorPos(e.MouseX, e.MouseY);
                            SimulateMouseDown(e.MouseButton);
                            break;
                        case InputEventType.MouseUp:
                            SetCursorPos(e.MouseX, e.MouseY);
                            SimulateMouseUp(e.MouseButton);
                            break;
                        case InputEventType.MouseWheel:
                            SetCursorPos(e.MouseX, e.MouseY);
                            SimulateMouseWheel(e.WheelDelta);
                            break;
                    }
                }
            }
            finally
            {
                playbackTimer.Stop();
                _isPlaying = false;
            }
        }
        private void SimulateKeyDown(Keys key)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = (short)key;
            inputs[0].u.ki.dwFlags = 0;
            SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
        }
        private void SimulateKeyUp(Keys key)
        {
            INPUT[] inputs = new INPUT[1];
            inputs[0].type = INPUT_KEYBOARD;
            inputs[0].u.ki.wVk = (short)key;
            inputs[0].u.ki.dwFlags = KEYEVENTF_KEYUP;
            SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
        }
        private void SimulateMouseDown(MouseButtons button)
        {
            uint flag = 0;
            switch (button)
            {
                case MouseButtons.Left: flag = 0x0002; break;
                case MouseButtons.Right: flag = 0x0008; break;
                case MouseButtons.Middle: flag = 0x0020; break;
            }
            mouse_event(flag, 0, 0, 0, UIntPtr.Zero);
        }
        private void SimulateMouseUp(MouseButtons button)
        {
            uint flag = 0;
            switch (button)
            {
                case MouseButtons.Left: flag = 0x0004; break;
                case MouseButtons.Right: flag = 0x0010; break;
                case MouseButtons.Middle: flag = 0x0040; break;
            }
            mouse_event(flag, 0, 0, 0, UIntPtr.Zero);
        }
        private void SimulateMouseWheel(int delta)
        {
            mouse_event(0x0800, 0, 0, (uint)delta, UIntPtr.Zero);
        }
        #endregion
        #region 存储和加载
        public void SaveRecording(string filePath)
        {
            try
            {
                string json = JsonConvert.SerializeObject(_recordedEvents, Formatting.Indented);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存录制失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        public void LoadRecording(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                    throw new FileNotFoundException("录制文件不存在", filePath);
                string json = File.ReadAllText(filePath);
                _recordedEvents = JsonConvert.DeserializeObject<List<InputEvent>>(json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载录制失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _recordedEvents = new List<InputEvent>();
            }
        }
        #endregion
        #region 状态和清理
        public bool IsRecording => _isRecording;
        public bool IsPlaying => _isPlaying;
        public int RecordedEventsCount => _recordedEvents?.Count ?? 0;
        public void ClearRecording()
        {
            _recordedEvents?.Clear();
        }
        #endregion
    }
}
