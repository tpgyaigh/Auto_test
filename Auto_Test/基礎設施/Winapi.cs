using Auto_Test;
using Auto_Test.Services;
using Auto_Test.輔助工具;
using Auto_Test.自動化;
using Microsoft.VisualBasic.Devices;
using Auto_Test.Services;
using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
namespace Auto_Test.基礎設施
{
    internal class winapi
    {
        public const int BM_CLICK = 0x00F5;
        public const int GW_CHILD = 5;
        public const int GW_HWNDNEXT = 2;
        public const uint LVM_FIRST = 0x1000;
        public const uint LVM_GETITEMCOUNT = LVM_FIRST + 4;
        public const uint LVM_GETITEMW = LVM_FIRST + 75;
        public const uint MEM_COMMIT = 0x1000;
        public const uint MEM_RELEASE = 0x8000;
        public const uint MEM_RESERVE = 0x2000;
        public const uint PAGE_READWRITE = 4;
        public const int PROCESS_ALL_ACCESS = 0x000F0000 | 0x00100000 | 0xFFF;
        public const uint PROCESS_QUERY_INFORMATION = (0x0400);
        public const uint PROCESS_QUERY_LIMITED_INFORMATION = 0x1000;
        public const uint PROCESS_VM_OPERATION = 0x0008;
        public const uint PROCESS_VM_READ = 0x0010;
        public const uint PROCESS_VM_WRITE = 0x0020;
        public const int VK_RETURN = 0X0D;
        public const int WM_CHAR = 0X102;
        public const int WM_CLOSE = 0x0010;
        public const int WM_GETTEXT = 0x000D;
        public const int WM_GETTEXTLENGTH = 0X000E;
        public const int WM_KEYDOWN = 0X100;
        public const int WM_KEYUP = 0X101;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WH_MOUSE_LL = 14;
        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }
        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }
        public delegate IntPtr HookProc(int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, HookProc lpfn, IntPtr hMod, uint dwThreadId);
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);
        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_SETTEXT = 0x000C;
        public const int WM_SYSCHAR = 0X106;
        public const int WM_SYSKEYDOWN = 0X104;
        public const int WM_SYSKEYUP = 0X105;
        public static readonly int MOUSEEVENTF_ABSOLUTE = 0x8000;
        public static readonly int MOUSEEVENTF_LEFTDOWN = 0x0002;
        public static readonly int MOUSEEVENTF_LEFTUP = 0x0004;
        public static readonly int MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        public static readonly int MOUSEEVENTF_MIDDLEUP = 0x0040;
        public static readonly int MOUSEEVENTF_MOVE = 0x0001;
        public static readonly int MOUSEEVENTF_RIGHTDOWN = 0x0008;
        public static readonly int MOUSEEVENTF_RIGHTUP = 0x0010;
        public static int LVIF_TEXT = 0x0001;
        private const int SW_RESTORE = 9;
        private const int SW_SHOW = 5;
        private static string CmdPath = @"C:\Windows\System32\cmd.exe";
        public delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);
        [Flags()]
        public enum KeyModifiers
        {
            None = 0,
            Alt = 1,
            Ctrl = 2,
            Shift = 4,
            WindowsKey = 8
        }
        public enum SendMessageTimeoutFlags : uint
        {
            SMTO_NORMAL = 0x0000,
            SMTO_BLOCK = 0x0001,
            SMTO_ABORTIFHUNG = 0x0002,
            SMTO_NOTTIMEOUTIFNOTHuNG = 0x0008
        }
        [DllImport("kernel32.dll")]
        public static extern bool AllocConsole();
        [DllImport("gdi32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern bool BitBlt(IntPtr hobject, int nxdest, int nydest, int nwith, int nheight, IntPtr hobjectsouce, int nxsrc, int nyscrc, int dwrop);
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOZORDER = 0x0004;
        public static void MoveWindowToPosition(IntPtr hwnd, int x, int y)
        {
            SetWindowPos(hwnd, IntPtr.Zero, x, y, 0, 0, SWP_NOSIZE | SWP_NOZORDER);
        }
        public static string BringToFront(IntPtr windowHandle)
        {
            try
            {
                if (!winapi.IsWindow(windowHandle))
                {
                    return "無效窗口,Break";
                }
                if (windowHandle == IntPtr.Zero)
                    return "無效窗口,Break";
                if (IsIconic(windowHandle))
                {
                    ShowWindow(windowHandle, SW_RESTORE);
                }
                else
                {
                    ShowWindow(windowHandle, SW_SHOW);
                }
                SetForegroundWindow(windowHandle);
                IntPtr hCurWnd = winapi.GetForegroundWindow();
                int retryCount = 0;
                const int maxRetries = 10;
                while (hCurWnd != windowHandle && retryCount < maxRetries)
                {
                    if (!winapi.IsWindow(windowHandle))
                    {
                        return "無效窗口,Break";
                    }
                    hCurWnd = winapi.GetForegroundWindow();
                    SetForegroundWindow(windowHandle);
                    Thread.Sleep(100);
                    retryCount++;
                }
            }
            catch
            {
                return "置頂發生錯誤,Break";
            }
            return "Pass";
        }
        [DllImport("user32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern uint ClientToScreen(IntPtr hwnd, ref Point pt);
        [DllImport("kernel32.dll")]
        public static extern bool CloseHandle(IntPtr handle);
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleBitmap(
        IntPtr hdc,
        int nWidth,
        int nHeight
        );
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateDC(
       string lpszDriver,
       string lpszDevice,
       string lpszOutput,
       IntPtr lpInitData
       );
        [DllImport("gdi32.dll")]
        public static extern int DeleteDC(IntPtr hdc);
        [DllImport("gdi32.dll")]
        public static extern IntPtr DeleteObject(IntPtr hObject);
        [DllImport("gdi32.dll")]
        public static extern IntPtr Ellipse(
IntPtr hdc,
int x1,
int y1,
int x2,
int y2
);
        [DllImport(@"usbdll.dll", EntryPoint = "EnumerateHostControllers", CharSet = CharSet.Auto, CallingConvention = CallingConvention.Cdecl)]
        public static extern IntPtr EnumerateHostControllers(ref ulong a);
        public static void enummywindow(IntPtr Parenthwnd, ref int num, IntPtr targethwnd, ref int targetnum)
        {
            IntPtr child = IntPtr.Zero;
            do
            {
                child = winapi.FindWindowEx(Parenthwnd, child, null, null);
                if (child != IntPtr.Zero)
                {
                    num++;
                    StringBuilder bb = new StringBuilder(22);
                    winapi.SendMessage(child, winapi.WM_GETTEXT, 22, bb);
                    if (child == targethwnd)
                    {
                        targetnum = num;
                        Console.WriteLine(num);
                    }
                    enummywindow(child, ref num, targethwnd, ref targetnum);
                }
            }
            while (child != IntPtr.Zero);
        }
        [DllImport("user32.dll")]
        public static extern bool EnumWindows(EnumWindowsProc enumProc, IntPtr lParam);
        public const uint CWP_ALL = 0x0000;
        public const uint CWP_SKIPINVISIBLE = 0x0001;
        public const uint CWP_SKIPDISABLED = 0x0002;
        public const uint CWP_SKIPTRANSPARENT = 0x0004;
        [DllImport("user32.dll")]
        public static extern IntPtr ChildWindowFromPointEx(IntPtr hwndParent, Point pt, uint uFlags);
        public static void findnumhwnd(IntPtr Phwnd, int num, ref int refnum, ref IntPtr targhwnd)
        {
            if (num == 0)
            {
                targhwnd = Phwnd;
                return;
            }
            IntPtr child = IntPtr.Zero;
            do
            {
                child = winapi.FindWindowEx(Phwnd, child, null, null);
                if (child != IntPtr.Zero)
                {
                    refnum++;
                    if (num == refnum)
                        targhwnd = child;
                    findnumhwnd(child, num, ref refnum, ref targhwnd);
                }
            }
            while (child != IntPtr.Zero);
        }
        public static IntPtr FindnumWindow0324(string progtitle, string classtext, int num, ref int pid)
        {
            IntPtr hwnd = IntPtr.Zero;
            if (!string.IsNullOrEmpty(classtext))
                if (classtext.Equals("#1000"))
                {
                    hwnd = winapi.FindWindowEx(IntPtr.Zero, hwnd, classtext, null);
                    return hwnd;
                }
            string partialClass = classtext;
            if (partialClass.IndexOf(";") > 0)
                partialClass = partialClass.Substring(0, partialClass.IndexOf(";"));
            hwnd = FindWindowByPartialTitleAndClass(progtitle, partialClass);
            IntPtr targhwnd = IntPtr.Zero;
            int refnum = 0;
            if (hwnd == IntPtr.Zero)
                return IntPtr.Zero;
            findnumhwnd(hwnd, num, ref refnum, ref targhwnd);
            return targhwnd;
        }
        [DllImport("user32.DLL")]
        public static extern IntPtr FindWindow(string lpszClass, string lpszWindow);
        [DllImport("user32.DLL")]
        public static extern IntPtr FindWindowEx(IntPtr hwndParent,
            IntPtr hwndChildAfter, string lpszClass, string lpszWindow);
        public static IntPtr FindWindow部分類名標題(string partialTitle, string partialClassName)
        {
            IntPtr result = IntPtr.Zero;
            winapi.EnumWindowsProc enumProc = new winapi.EnumWindowsProc((hwnd, lParam) =>
            {
                StringBuilder className = new StringBuilder(256);
                winapi.GetClassName(hwnd, className, className.Capacity);
                StringBuilder title = new StringBuilder(256);
                winapi.GetWindowText(hwnd, title, title.Capacity);
                if (className.ToString().Contains(partialClassName) && title.ToString().Contains(partialTitle))
                {
                    result = hwnd;
                    return false;
                }
                return true;
            });
            winapi.EnumWindows(enumProc, IntPtr.Zero);
            return result;
        }
        [DllImport("kernel32.dll")]
        public static extern bool FreeConsole();
public static IntPtr getcheckwindow(string progtitle, string classtext)
        {
            IntPtr hwnd = IntPtr.Zero;
            hwnd = winapi.FindWindow(classtext, progtitle);
            return hwnd;
        }
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int GetClassName(IntPtr hwnd, StringBuilder buf, int size);
        [DllImport("User32.dll", CharSet = CharSet.Auto)]
        public static extern int GetCursorPos(out Point pt);
        [DllImport("user32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll")]
        public static extern IntPtr GetDesktopWindow();
        [DllImport("gdi32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern int GetDeviceCaps(IntPtr hdc, int typ);
        [DllImport("user32.dll", CharSet = CharSet.Auto, ExactSpelling = true)]
        public static extern IntPtr GetForegroundWindow();
        [DllImport("Psapi.dll", EntryPoint = "GetModuleFileNameEx")]
        public static extern uint GetModuleFileNameEx(IntPtr handle, IntPtr hmodule, [Out] StringBuilder lpfilename, int size);
        [DllImport("psapi.dll")]
        public static extern int EmptyWorkingSet(IntPtr hwProc);
        public static string ClearMemory()
        {
            GC.Collect();
            GC.WaitForPendingFinalizers();
            Process[] processes = Process.GetProcesses();
            foreach (Process process in processes)
            {
                try
                {
                    EmptyWorkingSet(process.Handle);
                }
                catch
                {
                }
            }
            ComputerInfo ns = new ComputerInfo();
            double sy = ns.AvailablePhysicalMemory * 1000 / ns.TotalPhysicalMemory;
            double phyneicun = 100 - sy / 10;
            return phyneicun.ToString("F2");
        }
        public static void getnowselectwindow(ref SaveFile wdfor, string type = "ok")
        {
            try
            {
                Point pt;
                if (GetCursorPos(out pt) < 0)
                {
                    throw new Exception("无法获取光标位置");
                }
                if (!wdfor.kj控件信息字典.ContainsKey(type))
                    wdfor.kj控件信息字典.Add(type, new KJXX控件信息());
                IntPtr zck子窗口 = winapi.WindowFromPoint(pt);
                if (zck子窗口 == IntPtr.Zero)
                {
                    throw new Exception("无法获取窗口句柄");
                }
                Debug.WriteLine(DateTime.Now.ToString("mm:ss:fff"));
                wdfor.kj控件信息字典[type] = UIZDGUI自動化工具.BHBB捕獲並保存(false);
                Debug.WriteLine(DateTime.Now.ToString("mm:ss:fff"));
                IntPtr targethwnd = zck子窗口;
                int textLength = (int)winapi.SendMessage(zck子窗口, winapi.WM_GETTEXTLENGTH, 0, null);
                StringBuilder sb = new StringBuilder(textLength + 1);
                winapi.SendMessage(zck子窗口, winapi.WM_GETTEXT, sb.Capacity, sb);
                wdfor.kj控件信息字典[type].MC名稱 = sb.ToString();
                sb = new StringBuilder(100);
                winapi.GetClassName(zck子窗口, sb, sb.Capacity);
                wdfor.kj控件信息字典[type].LM類名 = sb.ToString();
                IntPtr fc父窗口 = zck子窗口;
                while (winapi.GetParent(fc父窗口) != IntPtr.Zero)
                {
                    fc父窗口 = winapi.GetParent(fc父窗口);
                }
                Rect parentwindowrect;
                getwindowrect(fc父窗口, out parentwindowrect);
                int xx = pt.X - parentwindowrect.Left;
                int yy = pt.Y - parentwindowrect.Top;
                wdfor.kj控件信息字典[type].HSWZ滑鼠位置 = new Point() { X = xx, Y = yy };
                StringBuilder buf = new StringBuilder(500);
                winapi.GetClassName(fc父窗口, buf, buf.Capacity);
                wdfor.kj控件信息字典[type].CK窗口.LM類名 = buf.ToString();
                textLength = (int)winapi.SendMessage(fc父窗口, winapi.WM_GETTEXTLENGTH, 0, null);
                buf = new StringBuilder(textLength + 1);
                winapi.SendMessage(fc父窗口, winapi.WM_GETTEXT, buf.Capacity, buf);
                wdfor.kj控件信息字典[type].CK窗口.BT標題 = buf.ToString();
                string nr = winapi.hd獲得顏色(fc父窗口, wdfor.kj控件信息字典[type].HSWZ滑鼠位置.X, wdfor.kj控件信息字典[type].HSWZ滑鼠位置.Y);
                wdfor.kj控件信息字典[type].HSWZ滑鼠位置顏色 = nr;
                IntPtr pid = IntPtr.Zero;
                winapi.GetWindowThreadProcessId(fc父窗口, ref pid);
                wdfor.kj控件信息字典[type].CK窗口.CKLJ窗口路徑 = GetProcessPath(pid);
                int qt = 0;
                int teint = 0;
                enummywindow(fc父窗口, ref qt, targethwnd, ref teint);
                wdfor.kj控件信息字典[type].kjnum = teint;
            }
            catch (Exception e)
            {
                MessageBox.Show($"错误: {e.GetType().Name}\n{e.Message}\n{e.StackTrace}");
            }
        }
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr GetParent(IntPtr hwnd);
        [DllImport("gdi32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern uint GetPixel(int hdc, int x, int y);
        [DllImport("gdi32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern uint GetPixel(IntPtr hdc, int x, int y);
        [DllImport("User32.dll", EntryPoint = "GetWindow")]
        public static extern IntPtr GetWindow(IntPtr hwndParent, int GWmode);
        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowDC(IntPtr hwnd);
        public static void getwindowFromPoint(ref SaveFile wdfor, Point pt)
        {
            try
            {
                IntPtr zck子窗口 = winapi.WindowFromPoint(pt);
                if (zck子窗口 == IntPtr.Zero)
                {
                    throw new Exception("无法获取窗口句柄");
                }
                wdfor.kj控件信息字典["ok"] = UIZDGUI自動化工具.BHBB捕獲並保存(false);
                if (wdfor.kj控件信息字典["ok"] == null)
                    wdfor.kj控件信息字典["ok"] = new KJXX控件信息();
                IntPtr targethwnd = zck子窗口;
                int textLength = (int)winapi.SendMessage(zck子窗口, winapi.WM_GETTEXTLENGTH, 0, null);
                StringBuilder sb = new StringBuilder(textLength + 1);
                winapi.SendMessage(zck子窗口, winapi.WM_GETTEXT, sb.Capacity, sb);
                wdfor.kj控件信息字典["ok"].MC名稱 = sb.ToString();
                sb = new StringBuilder(100);
                winapi.GetClassName(zck子窗口, sb, sb.Capacity);
                wdfor.kj控件信息字典["ok"].LM類名 = sb.ToString();
                IntPtr fc父窗口 = zck子窗口;
                while (winapi.GetParent(fc父窗口) != IntPtr.Zero)
                {
                    fc父窗口 = winapi.GetParent(fc父窗口);
                }
                Rect rerect;
                getwindowrect(fc父窗口, out rerect);
                wdfor.kj控件信息字典["ok"].HSWZ滑鼠位置 = new Point(pt.X - rerect.Left, pt.Y - rerect.Top);
                StringBuilder buf = new StringBuilder(500);
                winapi.GetClassName(fc父窗口, buf, buf.Capacity);
                if (wdfor.kj控件信息字典["ok"].CK窗口 != null)
                    wdfor.kj控件信息字典["ok"].CK窗口.LM類名 = buf.ToString();
                textLength = (int)winapi.SendMessage(fc父窗口, winapi.WM_GETTEXTLENGTH, 0, null);
                buf = new StringBuilder(textLength + 1);
                winapi.SendMessage(fc父窗口, winapi.WM_GETTEXT, buf.Capacity, buf);
                wdfor.kj控件信息字典["ok"].CK窗口.BT標題 = buf.ToString();
                string nr = winapi.hd獲得顏色(fc父窗口, wdfor.kj控件信息字典["ok"].HSWZ滑鼠位置.X, wdfor.kj控件信息字典["ok"].HSWZ滑鼠位置.Y);
                wdfor.kj控件信息字典["ok"].HSWZ滑鼠位置顏色 = nr;
                IntPtr pid = IntPtr.Zero;
                winapi.GetWindowThreadProcessId(fc父窗口, ref pid);
                wdfor.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑 = GetProcessPath(pid);
                int qt = 0;
                int teint = 0;
                enummywindow(fc父窗口, ref qt, targethwnd, ref teint);
                wdfor.kj控件信息字典["ok"].kjnum = teint;
            }
            catch (Exception e)
            {
                MessageBox.Show($"错误: {e.GetType().Name}\n{e.Message}\n{e.StackTrace}");
            }
        }
        [DllImport("user32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        public static extern uint GetWindowModuleFileName(IntPtr hwnd,
                StringBuilder lpszFileName, uint cchFileNameMax);
        public static void getwindowrect(IntPtr hwnd, out Rect crect)
        {
            GetWindowRect(hwnd, out crect);
        }
        [DllImport("User32.dll", CharSet = CharSet.Auto)]
        public static extern int GetWindowText(IntPtr hWnd, StringBuilder text, int nMaxCount);
        [DllImport("user32.dll")]
        public static extern int GetWindowTextLength(IntPtr hWnd);
        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowThreadProcessId(IntPtr hWnd, ref IntPtr dwProcessId);
        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowThreadProcessId(IntPtr hWnd, out int dwProcessId);
        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint dwProcessId);
        public static string hd獲得顏色(IntPtr fck父窗口, int x, int y)
        {
            Color color = new Color();
            try
            {
                if (!winapi.IsWindow(fck父窗口))
                {
                    return "無效窗口,Break";
                }
                string result = BringToFront(fck父窗口);
                if (result.Contains(TestResultStrings.Break))
                    return "錯誤,Break";
                if (!winapi.IsWindow(fck父窗口))
                {
                    return "無效窗口,Break";
                }
                Rect rect = new Rect();
                getwindowrect(fck父窗口, out rect);
                if(rect.Right<0)
                    return "無效窗口,Break";
                Point relactipoint = new Point(rect.Left + x, rect.Top + y);
                Point qsd取色點 = new Point(relactipoint.X, relactipoint.Y);
                IntPtr hdc = winapi.GetDC(IntPtr.Zero);
                uint pixel = GetPixel(hdc, qsd取色點.X, qsd取色點.Y);
                ReleaseDC(IntPtr.Zero, hdc);
                color = Color.FromArgb(
                   (int)(pixel & 0x000000FF),
                   (int)(pixel & 0x0000FF00) >> 8,
                   (int)(pixel & 0x00FF0000) >> 16);
            }
            catch (Exception ex)
            {
                return ex.Message + ",Break";
            }
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }
        public static int GetDpiForWindow(IntPtr hwnd)
        {
            IntPtr hdc = GetDC(hwnd);
            int dpiX = GetDeviceCaps(hdc, LOGPIXELSX);
            ReleaseDC(hwnd, hdc);
            return dpiX;
        }
        private static string GetShowCmdName(int showCmd)
        {
            switch (showCmd)
            {
                case 1: return "SW_SHOWNORMAL";
                case 2: return "SW_SHOWMINIMIZED";
                case 3: return "SW_SHOWMAXIMIZED";
                case 9: return "SW_RESTORE";
                default: return showCmd.ToString();
            }
        }
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool IsWindow(IntPtr hWnd);
        [DllImport("User32.dll", EntryPoint = "IsWindowEnabled")]
        public static extern bool IsWindowEnabled(IntPtr hWnd);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern bool IsWindowVisible(IntPtr hwnd);
        [DllImport("kernel32.dll")]
        public static extern bool IsWow64Process(IntPtr process, out bool if64);
        public static int ListView_GetItemCount(IntPtr AHandle)
        {
            return SendMessage(AHandle, LVM_GETITEMCOUNT, 0, 0);
        }
        public static IntPtr myfindhwnd(string progtitle, string classtext, string exename, int num, ref int pid)
        {
            IntPtr hwnd = IntPtr.Zero;
            if (classtext.Equals("#1000"))
            {
                hwnd = winapi.FindWindowEx(IntPtr.Zero, hwnd, classtext, null);
                return hwnd;
            }
            hwnd = winapi.FindWindowEx(IntPtr.Zero, hwnd, classtext, null);
            while (hwnd != IntPtr.Zero)
            {
                StringBuilder buf = new StringBuilder(500);
                IntPtr res = IntPtr.Zero;
                winapi.SendMessageTimeout(hwnd, winapi.WM_GETTEXT, 500, buf, winapi.SendMessageTimeoutFlags.SMTO_NORMAL, 100, out res);
                if (string.IsNullOrEmpty(buf.ToString()))
                {
                    hwnd = winapi.FindWindowEx(IntPtr.Zero, hwnd, classtext, null);
                    continue;
                }
                int buflenght = buf.ToString().Length;
                bool findtitle = false;
                if (progtitle.IndexOf('\\') > 0)
                {
                    string stdtitle = Path.GetFileName(progtitle);
                    string filename = Path.GetFileName(buf.ToString());
                    if (stdtitle.Equals(filename))
                        findtitle = true;
                }
                if (progtitle.Left(3).Equals("ATE"))
                    findtitle = true;
                else if (buf.ToString().Equals(progtitle))
                    findtitle = true;
                if (findtitle == true)
                {
                    int temp = 0;
                    IntPtr tarhwnd = IntPtr.Zero;
                    findnumhwnd(hwnd, num, ref temp, ref tarhwnd);
                    return tarhwnd;
                }
                hwnd = winapi.FindWindowEx(IntPtr.Zero, hwnd, classtext, null);
            }
            return IntPtr.Zero;
        }
        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess,
            bool bInheritHandle, uint dwProcessId);
        [DllImport("kernel32.dll")]
        public static extern IntPtr OpenProcess(uint dwDesiredAccess,
     bool bInheritHandle, IntPtr dwProcessId);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        public static extern int PostMessage(IntPtr hWnd, uint Msg, int wParam, StringBuilder lParam);
        [DllImport("User32.dll", EntryPoint = "PostMessage")]
        public static extern int PostMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool PrintWindow(
        IntPtr hwnd,
        IntPtr hdcBlt,
        UInt32 nFlags
        );
        [DllImport("kernel32.dll")]
        public static extern bool ReadProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
           IntPtr lpBuffer, int nSize, ref uint vNumberOfBytesRead);
        [DllImport("gdi32.dll")]
        public static extern IntPtr Rectangle(
IntPtr hdc,
int x1,
int y1,
int x2,
int y2
);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(
IntPtr hWnd,
           int id,
           KeyModifiers fsModifiers,
           Keys vk
           );
        [DllImport("user32.dll")]
        public static extern IntPtr ReleaseDC(IntPtr hWnd, IntPtr hDC);
        [DllImport("user32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern int ReleaseDC(int hwnd, int hdc);
        [DllImport(@"DOpen.dll", CharSet = CharSet.None, CallingConvention = CallingConvention.Cdecl)]
        public static extern int RemoveMutant(int a, string b);
        public static void run(string cmd, out string output)
        {
            cmd = cmd.Trim().TrimEnd('&') + "&exit";
            using (Process p = new Process())
            {
                p.StartInfo.FileName = CmdPath;
                p.StartInfo.UseShellExecute = false;
                p.StartInfo.RedirectStandardInput = true;
                p.StartInfo.RedirectStandardOutput = true;
                p.StartInfo.RedirectStandardError = true;
                p.StartInfo.CreateNoWindow = false;
                p.Start();
                p.StandardInput.WriteLine(cmd);
                p.StandardInput.AutoFlush = true;
                output = p.StandardOutput.ReadToEnd();
                p.WaitForExit();
                p.Close();
            }
        }
        [DllImport("user32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern uint ScreenToClient(IntPtr hwnd, ref Point pt);
        [DllImport("gdi32.dll")]
        public static extern IntPtr SelectObject(
        IntPtr hdc,
        IntPtr hgdiobj
        );
        [DllImport("user32.dll")]
        public static extern IntPtr GetLastActivePopup(IntPtr hWnd);
        [DllImport("user32.DLL")]
        public static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, int lParam);
        [DllImport("user32.DLL")]
        public static extern int SendMessage(IntPtr hWnd, uint Msg, int wParam, string lParam);
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, StringBuilder lParam);
        [DllImport("User32.dll", EntryPoint = "SendMessage")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
        [DllImport("User32.dll")]
        public static extern int SendMessageTimeout(IntPtr hWnd, int Msg, int wParam, StringBuilder lParam, SendMessageTimeoutFlags flags, uint timeout, out IntPtr result);
        [DllImport("user32.dll", EntryPoint = "SetActiveWindow")]
        public static extern IntPtr SetActiveWindow(IntPtr hWnd);
        [DllImport("user32.dll", EntryPoint = "SetForegroundWindow")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern int SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int x, int y, int Width, int Height, uint flags);
        [DllImport("shell32.dll")]
        public static extern IntPtr ShellExecute(IntPtr hwnd, string operition, string lpFile, string lpParameters, string directory, int mode);
        [DllImport("gdi32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern bool StretchBlt(IntPtr hobject, int nxdest, int nydest, int nwith, int nheight, IntPtr hobjectsouce, int nxsrc, int nyscrc, int ww, int hh, int dwrop);
        [DllImport("user32.dll")]
        public static extern void SwitchToThisWindow(IntPtr hWnd, bool fAltTab);
        public static void topwindow(IntPtr hwnd)
        {
            if (!winapi.IsWindow(hwnd))
                return;
            BringToFront(hwnd);
            Thread.Sleep(10);
        }
        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(
        IntPtr hWnd,
                   int id
                   );
        [DllImport("kernel32.dll")]
        public static extern IntPtr VirtualAllocEx(IntPtr hProcess, IntPtr lpAddress,
            uint dwSize, uint flAllocationType, uint flProtect);
        [DllImport("kernel32.dll")]
        public static extern bool VirtualFreeEx(IntPtr hProcess, IntPtr lpAddress,
           uint dwSize, uint dwFreeType);
        [DllImport("user32", ExactSpelling = true, CharSet = CharSet.Ansi, SetLastError = true)]
        public static extern int WindowFromPoint(int x, int y);
        [DllImport("User32.dll", CharSet = CharSet.Auto)]
        public static extern IntPtr WindowFromPoint(Point pt);
        [DllImport("kernel32.dll")]
        public static extern bool WriteProcessMemory(IntPtr hProcess, IntPtr lpBaseAddress,
           IntPtr lpBuffer, int nSize, ref uint vNumberOfBytesRead);
        private static IntPtr FindWindowByPartialTitleAndClass(string partialTitle, string partialClassName)
        {
            IntPtr result = IntPtr.Zero;
            winapi.EnumWindowsProc enumProc = new winapi.EnumWindowsProc((hwnd, lParam) =>
            {
                StringBuilder className = new StringBuilder(256);
                winapi.GetClassName(hwnd, className, className.Capacity);
                StringBuilder title = new StringBuilder(256);
                winapi.GetWindowText(hwnd, title, title.Capacity);
                if (className.ToString().Contains(partialClassName) && title.ToString().Contains(partialTitle))
                {
                    result = hwnd;
                    return false;
                }
                return true;
            });
            winapi.EnumWindows(enumProc, IntPtr.Zero);
            return result;
        }
        private static string GetProcessPath(IntPtr pid)
        {
            const int MAX_PATH = 260;
            StringBuilder sb = new StringBuilder(MAX_PATH);
            IntPtr hProcess = IntPtr.Zero;
            try
            {
                int size = sb.Capacity;
                hProcess = winapi.OpenProcess(winapi.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
                if (hProcess != IntPtr.Zero &&
                    QueryFullProcessImageName(hProcess, 0, sb, ref size))
                {
                    return sb.ToString();
                }
                else
                {
                    try
                    {
                        if (hProcess == IntPtr.Zero)
                            hProcess = winapi.OpenProcess(winapi.PROCESS_QUERY_LIMITED_INFORMATION, false, pid);
                        if (winapi.GetModuleFileNameEx(hProcess, IntPtr.Zero, sb, MAX_PATH) > 0)
                        {
                            return sb.ToString();
                        }
                    }
                    catch (EntryPointNotFoundException)
                    {
                    }
                    try
                    {
                        Process process = Process.GetProcessById(pid.ToInt32());
                        return process.MainModule.FileName;
                    }
                    catch (System.ComponentModel.Win32Exception)
                    {
                        return "无法访问64位进程";
                    }
                    catch
                    {
                        return "未知";
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"获取进程路径时出错: {ex.Message}");
                return "错误:" + ex.Message;
            }
            finally
            {
                if (hProcess != IntPtr.Zero)
                    winapi.CloseHandle(hProcess);
            }
        }
        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hwnd, out Rect lpRect);
        [DllImport("user32.dll")]
        public static extern bool GetClientRect(IntPtr hwnd, out Rect lpRect);
        [DllImport("user32.dll")]
        private static extern bool IsIconic(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool IsZoomed(IntPtr hWnd);
        [DllImport("user32.dll")]
        private static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);
        [StructLayout(LayoutKind.Sequential)]
        public struct WINDOWPLACEMENT
        {
            public int length;
            public int flags;
            public int showCmd;
            public Point ptMinPosition;
            public Point ptMaxPosition;
            public Rect rcNormalPosition;
        }
        private const int LOGPIXELSX = 88;
        private const int LOGPIXELSY = 90;
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool QueryFullProcessImageName(IntPtr hProcess, uint dwFlags,
    [Out] StringBuilder lpExeName, ref int lpdwSize);
        public struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }
        #region 导入函数
        [DllImport("user32.dll")]
        public static extern bool AttachThreadInput(
    int idAttach,
    int idAttachTo,
    bool fAttach);
        [System.Runtime.InteropServices.DllImportAttribute("user32.dll", EntryPoint = "keybd_event")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, uint dwExtraInfo);
        [DllImport("user32.dll")]
        public static extern void mouse_event(int flags, uint x, uint y, int data, int dwextrainfo);
        [DllImport("user32.dll")]
        public static extern bool SetCursorPos(int x, int y);
        [DllImport("user32.dll", EntryPoint = "ShowWindow", CharSet = CharSet.Auto)]
        public static extern int ShowWindow(IntPtr hwnd, int nCmdShow);
        #endregion 导入函数
}
}
