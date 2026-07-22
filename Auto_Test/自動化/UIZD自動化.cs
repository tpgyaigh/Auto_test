using Auto_Test;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.Services;
using Auto_Test.視覺;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Automation;
namespace Auto_Test.自動化
{
    public static class UIZDGUI自動化工具
    {
        [DllImport("user32.dll")] static extern bool GetCursorPos(out Point 滑鼠位置);
        [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point 點);
        [DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr hwnd);
        [DllImport("user32.dll")] static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
        [DllImport("gdi32.dll")] static extern uint GetPixel(IntPtr hdc, int x, int y);
        [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
        [DllImport("user32.dll")] static extern void mouse_event(int dwFlags, int dx, int dy, int cButtons, int dwExtraInfo);
        private const int MOUSEEVENTF_LEFTDOWN = 0x02;
        private const int MOUSEEVENTF_LEFTUP = 0x04;
        public static void BHBB捕獲並保存(string SCLJ輸出路徑, bool BKT包含截圖 = false)
        {
            try
            {
                GetCursorPos(out Point HSWZ滑鼠位置);
                string YS顏色 = HQYS獲取顏色(HSWZ滑鼠位置);
                var MBYS目標元素 = HQWZ獲取位置元素(HSWZ滑鼠位置);
                if (MBYS目標元素 == null)
                {
                    Console.WriteLine("無法獲取目標元素");
                    return;
                }
                var KJXX控件信息 = new KJXX控件信息
                {
                    MC名稱 = MBYS目標元素.Current.Name,
                    KXLX控件類型 = MBYS目標元素.Current.ControlType.ProgrammaticName,
                    LM類名 = MBYS目標元素.Current.ClassName,
                    ZDHID自動化ID = MBYS目標元素.Current.AutomationId,
                    SFQY是否啟用 = MBYS目標元素.Current.IsEnabled,
                    SFKJ是否可見 = !MBYS目標元素.Current.IsOffscreen,
                    BJ邊界 = new Rectangle(
                        (int)MBYS目標元素.Current.BoundingRectangle.Left,
                        (int)MBYS目標元素.Current.BoundingRectangle.Top,
                        (int)MBYS目標元素.Current.BoundingRectangle.Width,
                        (int)MBYS目標元素.Current.BoundingRectangle.Height),
                    HSWZ滑鼠位置 = HSWZ滑鼠位置,
                    HSWZ滑鼠位置顏色 = YS顏色,
                    CK窗口 = HQCK獲取窗口信息(MBYS目標元素),
                    KJLJ控件路徑 = HQKJ獲取控件路徑(MBYS目標元素)
                };
                if (BKT包含截圖)
                {
                    KJXX控件信息.JTLJ截圖Base64 = JQQY截取區域轉Base64(KJXX控件信息.BJ邊界);
                }
                string json內容 = JsonConvert.SerializeObject(KJXX控件信息, Formatting.Indented);
                File.WriteAllText(SCLJ輸出路徑, json內容);
                Console.WriteLine($"信息已保存至: {SCLJ輸出路徑}");
                if (BKT包含截圖)
                {
                    Console.WriteLine($"截图已编码为Base64并存储在JSON中");
                }
            }
            catch (Exception YC異常)
            {
                Console.WriteLine($"操作失敗: {YC異常.Message}");
            }
        }
        public static KJXX控件信息 BHBB捕獲並保存(bool BKT包含截圖 = false)
        {
            try
            {
                GetCursorPos(out Point HSWZ滑鼠位置);
                string YS顏色 = HQYS獲取顏色(HSWZ滑鼠位置);
                var MBYS目標元素 = HQWZ獲取位置元素(HSWZ滑鼠位置);
                if (MBYS目標元素 == null)
                {
                    Console.WriteLine("無法獲取目標元素");
                    return null;
                }
                IntPtr hwndEdit = winapi.WindowFromPoint(HSWZ滑鼠位置);
                IntPtr pa = winapi.GetParent(hwndEdit);
                if (hwndEdit != IntPtr.Zero)
                {
                    MBYS目標元素 = AutomationElement.FromHandle(hwndEdit);
                }
                var KJXX控件信息 = new KJXX控件信息
                {
                    MC名稱 = MBYS目標元素.Current.Name,
                    KXLX控件類型 = MBYS目標元素.Current.ControlType.ProgrammaticName,
                    LM類名 = MBYS目標元素.Current.ClassName,
                    ZDHID自動化ID = MBYS目標元素.Current.AutomationId,
                    SFQY是否啟用 = MBYS目標元素.Current.IsEnabled,
                    SFKJ是否可見 = !MBYS目標元素.Current.IsOffscreen,
                    BJ邊界 = new Rectangle(
                                (int)MBYS目標元素.Current.BoundingRectangle.Left,
                                (int)MBYS目標元素.Current.BoundingRectangle.Top,
                                (int)MBYS目標元素.Current.BoundingRectangle.Width,
                                (int)MBYS目標元素.Current.BoundingRectangle.Height),
                    HSWZ滑鼠位置 = HSWZ滑鼠位置,
                    HSWZ滑鼠位置顏色 = YS顏色,
                    CK窗口 = HQCK獲取窗口信息(MBYS目標元素),
                    KJLJ控件路徑 = HQKJ獲取控件路徑(MBYS目標元素)
                };
                if (BKT包含截圖)
                {
                    KJXX控件信息.JTLJ截圖Base64 = JQQY截取區域轉Base64(KJXX控件信息.BJ邊界);
                }
                return KJXX控件信息;
            }
            catch (Exception YC異常)
            {
                Logger.Info($"操作失敗: {YC異常.Message}");
            }
            return null;
        }
        public static Bitmap JQHY從Base64恢復截圖(string base64String)
        {
            byte[] imageBytes = Convert.FromBase64String(base64String);
            MemoryStream ms = new MemoryStream(imageBytes);
            return new Bitmap(ms);
        }
        private static string JQQY截取區域轉Base64(Rectangle QY區域)
        {
            using (Bitmap WT位圖 = new Bitmap(QY區域.Width, QY區域.Height))
            using (Graphics HT繪圖 = Graphics.FromImage(WT位圖))
            {
                HT繪圖.CopyFromScreen(QY區域.Left, QY區域.Top, 0, 0, WT位圖.Size);
                using (MemoryStream ms = new MemoryStream())
                {
                    WT位圖.Save(ms, ImageFormat.Png);
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }
        public static string DJKJ點擊控件信息(
           KJXX控件信息 kj控件信息,
           double XSD相似度 = 0.9,
           int CS尝试次数 = 3,
           int DK等待时间 = 500)
        {
            if (kj控件信息.JTLJ截圖Base64.IsnullorEmpty())
            {
                return null;
            }
            try
            {
                Bitmap bit = JQHY從Base64恢復截圖(kj控件信息.JTLJ截圖Base64);
                HalconGrayTemplateMatcher smm = new HalconGrayTemplateMatcher();
Point findpoint = new Point(0, 0);
                int i = 0;
                while (findpoint.X == 0 && ++i < 5)
                {
                    smm.CreateGrayTemplate(bit);
                    Bitmap qp = JQP截取全屏();
                    findpoint = smm.FindGrayTemplate(qp);
                    qp.Dispose();
                    smm.ClearTemplate();
                    if (findpoint.X == 0 && findpoint.Y == 0)
                        Thread.Sleep(200);
                    else
                    {
                        DJWD点击位置(findpoint);
                        break;
                    }
                }
                bit.Dispose();
                if (i >= 3)
                    return "Failed";
                return "Press:" + findpoint.ToString() + "  Pass";
            }
            catch (Exception)
            {
                return "Error,Failed";
            }
        }
        public static bool FindPic(SaveFile sf, CancellationTokenSource cts)
        {
            if (sf.窗口完成圖片.IsnullorEmpty())
                return false;
            try
            {
                Bitmap bit = JQHY從Base64恢復截圖(sf.窗口完成圖片);
                HalconGrayTemplateMatcher smm = new HalconGrayTemplateMatcher();
                Point findpoint = new Point(0, 0);
                int i = 0;
                while (findpoint.X == 0 && i++ < 50 && !cts.IsCancellationRequested)
                {
                    smm.CreateGrayTemplate(bit);
                    Bitmap qp = JQP截取全屏();
                    var qq = smm.FindGrayTemplate(qp);
                    qp.Dispose();
                    if (qq.X == 0 && qq.Y == 0)
                    {
                        smm.ClearTemplate();
                        Thread.Sleep(100);
                    }
                    else
                    {
                        bit.Dispose();
                        smm.ClearTemplate();
                        return true;
                    }
                }
                bit.Dispose();
                smm.ClearTemplate();
            }
            catch (Exception)
            {
                return false;
            }
            return false;
        }
        private static Bitmap JQP截取全屏()
        {
            int SW宽度 = (int)System.Windows.SystemParameters.PrimaryScreenWidth;
            int SW高度 = (int)System.Windows.SystemParameters.PrimaryScreenHeight;
            Bitmap QP屏幕 = new Bitmap(SW宽度, SW高度);
            using (Graphics g = Graphics.FromImage(QP屏幕))
            {
                g.CopyFromScreen(0, 0, 0, 0, QP屏幕.Size);
            }
            return QP屏幕;
        }
        private static void DJWD点击位置(Point WZ位置)
        {
            Point pt = new Point();
            GetCursorPos(out pt);
            Thread.Sleep(100);
            SetCursorPos(WZ位置.X, WZ位置.Y);
            mouse_event(MOUSEEVENTF_LEFTDOWN, WZ位置.X, WZ位置.Y, 0, 0);
            System.Threading.Thread.Sleep(50);
            mouse_event(MOUSEEVENTF_LEFTUP, WZ位置.X, WZ位置.Y, 0, 0);
            System.Threading.Thread.Sleep(50);
            SetCursorPos(pt.X, pt.Y);
        }
        public static string HQYS獲取顏色(Point WZ位置)
        {
            IntPtr hdc = GetDC(IntPtr.Zero);
            uint pixel = GetPixel(hdc, WZ位置.X, WZ位置.Y);
            ReleaseDC(IntPtr.Zero, hdc);
            Color color = Color.FromArgb(
                (int)(pixel & 0x000000FF),
                (int)(pixel & 0x0000FF00) >> 8,
                (int)(pixel & 0x00FF0000) >> 16);
            return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
        }
        private static AutomationElement HQWZ獲取位置元素(Point ZB座標)
        {
            try
            {
                IntPtr CKHJ窗口句柄 = WindowFromPoint(ZB座標);
                if (CKHJ窗口句柄 != IntPtr.Zero)
                {
                    return AutomationElement.FromHandle(CKHJ窗口句柄);
                }
                return AutomationElement.FromPoint(new System.Windows.Point(ZB座標.X, ZB座標.Y));
            }
            catch
            {
                return null;
            }
        }
        private static CKXX窗口信息 HQCK獲取窗口信息(AutomationElement YS元素)
        {
            var BLQ遍歷器 = TreeWalker.ControlViewWalker;
            var DQYS當前元素 = YS元素;
            while (DQYS當前元素 != null && DQYS當前元素.Current.ControlType != ControlType.Window)
            {
                DQYS當前元素 = BLQ遍歷器.GetParent(DQYS當前元素);
            }
            if (DQYS當前元素 == null) return null;
            string JCMC進程名稱 = "";
            try
            {
                var JC進程 = Process.GetProcessById(DQYS當前元素.Current.ProcessId);
                JCMC進程名稱 = JC進程.ProcessName;
            }
            catch { }
            return new CKXX窗口信息
            {
                BT標題 = DQYS當前元素.Current.Name,
                LM類名 = DQYS當前元素.Current.ClassName,
                JCID進程ID = DQYS當前元素.Current.ProcessId,
                JCMC進程名稱 = JCMC進程名稱,
                BJ邊界 = new Rectangle(
                    (int)DQYS當前元素.Current.BoundingRectangle.Left,
                    (int)DQYS當前元素.Current.BoundingRectangle.Top,
                    (int)DQYS當前元素.Current.BoundingRectangle.Width,
                    (int)DQYS當前元素.Current.BoundingRectangle.Height)
            };
        }
        private static List<string> HQKJ獲取控件路徑(AutomationElement YS元素)
        {
            var LJLB路徑列表 = new List<string>();
            var BLQ遍歷器 = TreeWalker.ControlViewWalker;
            var DQYS當前元素 = YS元素;
            while (DQYS當前元素 != null)
            {
                string YSMS元素描述 = $"{DQYS當前元素.Current.ControlType.ProgrammaticName}";
                if (!string.IsNullOrEmpty(DQYS當前元素.Current.Name))
                {
                    YSMS元素描述 += $":{DQYS當前元素.Current.Name}";
                }
                else if (!string.IsNullOrEmpty(DQYS當前元素.Current.AutomationId))
                {
                    YSMS元素描述 += $"[{DQYS當前元素.Current.AutomationId}]";
                }
                LJLB路徑列表.Insert(0, YSMS元素描述);
                DQYS當前元素 = BLQ遍歷器.GetParent(DQYS當前元素);
            }
            return LJLB路徑列表;
        }
        public static List<AutomationElement> HQSY獲取所有子控件(AutomationElement FKJC父級控件)
        {
            var ZKJLB子控件列表 = new List<AutomationElement>();
            if (FKJC父級控件 == null) return ZKJLB子控件列表;
            var BLQ遍歷器 = TreeWalker.ControlViewWalker;
            var DQZK當前子控件 = BLQ遍歷器.GetFirstChild(FKJC父級控件);
            while (DQZK當前子控件 != null)
            {
                ZKJLB子控件列表.Add(DQZK當前子控件);
                DQZK當前子控件 = BLQ遍歷器.GetNextSibling(DQZK當前子控件);
            }
            return ZKJLB子控件列表;
        }
        private static void JQQY截取區域(Rectangle QY區域, string BCLJ保存路徑)
        {
            try
            {
                using (var WT位圖 = new Bitmap(QY區域.Width, QY區域.Height))
                using (var HT繪圖 = Graphics.FromImage(WT位圖))
                {
                    HT繪圖.CopyFromScreen(QY區域.Left, QY區域.Top, 0, 0, WT位圖.Size);
                    WT位圖.Save(BCLJ保存路徑, ImageFormat.Png);
                }
            }
            catch (Exception YC異常)
            {
                Console.WriteLine($"截圖失敗: {YC異常.Message}");
            }
        }
        public static void PLBH批量捕獲(int BHCS捕獲次數, string SCMK輸出目錄, bool BKT包含截圖 = false)
        {
            if (!Directory.Exists(SCMK輸出目錄))
            {
                Directory.CreateDirectory(SCMK輸出目錄);
            }
            for (int CS次數 = 1; CS次數 <= BHCS捕獲次數; CS次數++)
            {
                Console.WriteLine($"準備捕獲第{CS次數}個位置，移動滑鼠後按任意鍵...");
                Console.ReadKey(true);
                string SCLJ輸出路徑 = Path.Combine(SCMK輸出目錄, $"快照_{CS次數}.json");
                BHBB捕獲並保存(SCLJ輸出路徑, BKT包含截圖);
            }
        }
        public static bool YZKJ驗證控件可見(AutomationElement KJ控件)
        {
            return KJ控件 != null &&
                   !KJ控件.Current.IsOffscreen &&
                   KJ控件.Current.IsEnabled;
        }
        public static bool DJKJ點擊控件(AutomationElement KJ控件)
        {
            try
            {
                if (KJ控件.TryGetCurrentPattern(InvokePattern.Pattern, out var MS模式))
                {
                    ((InvokePattern)MS模式).Invoke();
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
