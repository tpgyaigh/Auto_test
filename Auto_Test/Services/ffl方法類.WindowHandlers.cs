using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.窗口類;
using static Auto_Test.基礎設施.winapi;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.TopWindow)]
        public string TopWindow(SaveFile fl, CancellationTokenSource cts)
        {
            if (fl.kj控件信息字典["ok"].CK窗口.LM類名.IsnullorEmpty())
                return fl.bt標題 + "無效步驟Failed".Gettext();
            IntPtr tarhw = IntPtr.Zero;
            int pid = 0;
            tarhw = winapi.FindnumWindow0324(fl.kj控件信息字典["ok"].CK窗口.BT標題, fl.kj控件信息字典["ok"].CK窗口.LM類名, fl.kj控件信息字典["ok"].kjnum, ref pid);
            IntPtr phwnd = WindowHelper.GetTopLevelParent(tarhw);
            if (phwnd == IntPtr.Zero)
                return fl.bt標題 + "窗口不存在,Failed".Gettext();
            winapi.BringToFront(phwnd);
            return "已置頂".Gettext() + fl.kj控件信息字典["ok"].CK窗口.BT標題 + ",Pass";
        }

        [JobHandler(JobType.MoveWindow)]
        public string MoveWindow(SaveFile fl, CancellationTokenSource cts)
        {
            if (fl.kj控件信息字典["ok"].CK窗口.LM類名.IsnullorEmpty())
                return fl.bt標題 + "無效步驟Failed".Gettext();
            IntPtr tarhw = winapi.FindWindow(null, fl.kj控件信息字典["ok"].CK窗口.BT標題);
            IntPtr phwnd = WindowHelper.GetTopLevelParent(tarhw);
            if (phwnd == IntPtr.Zero)
                return fl.bt標題 + "窗口不存在,Failed".Gettext();
            winapi.BringToFront(phwnd);
            winapi.MoveWindowToPosition(phwnd, fl.kj控件信息字典["ok"].BJ邊界.X, fl.kj控件信息字典["ok"].BJ邊界.Y);
            return "已移動".Gettext() + fl.kj控件信息字典["ok"].CK窗口.BT標題 + ",Pass";
        }

        [JobHandler(JobType.CloseWindow)]
        public async Task<string> CloseWindow(SaveFile fl, CancellationTokenSource cts)
        {
            if (fl.kj控件信息字典["ok"].CK窗口.LM類名.IsnullorEmpty())
                return "無效步驟Failed";
            IntPtr tarhw = IntPtr.Zero;
            int ctimes = 0;
            while (tarhw == IntPtr.Zero && ctimes++ < 5 && !cts.IsCancellationRequested)
            {               
                tarhw = winapi.FindWindow(fl.kj控件信息字典["ok"].LM類名, fl.kj控件信息字典["ok"].MC名稱);
                await Task.Delay(100, cts.Token);
            }
            if (cts.IsCancellationRequested)
                return "取消查找窗口,Break;";
            if (tarhw == IntPtr.Zero)
                return "未找到窗口,Failed";
            winapi.SendMessage(tarhw, winapi.WM_CLOSE, 0, 0);
            return tarhw.ToString() + "Close   Pass";
        }

        [JobHandler(JobType.FindWindow)]
        public async Task<string> FindWindow(SaveFile SF, CancellationTokenSource cts)
        {
            IntPtr tarhw = IntPtr.Zero;
            string subtitle = SF.kj控件信息字典["ok"].MC名稱;
            try
            {
                const int maxRetries = 100;
                int retryCount = 0;
                while (tarhw == IntPtr.Zero && !cts.IsCancellationRequested && retryCount < maxRetries)
                {
                    tarhw = winapi.FindWindow(SF.kj控件信息字典["ok"].LM類名, null);
                    if (tarhw != IntPtr.Zero)
                    {
                        StringBuilder sbs = new StringBuilder(100);
                        winapi.SendMessage(tarhw, winapi.WM_GETTEXT, 100, sbs);
                        if (sbs.ToString().Contains(subtitle))
                            return "Find it ,Pass";
                        else
                        {
                            tarhw = winapi.FindWindowEx(IntPtr.Zero, tarhw, SF.kj控件信息字典["ok"].LM類名, null);
                            while (tarhw != IntPtr.Zero)
                            {
                                winapi.SendMessage(tarhw, winapi.WM_GETTEXT, 100, sbs);
                                if (sbs.ToString().Equals(subtitle))
                                    return "Find it ,Pass";
                                tarhw = winapi.FindWindowEx(IntPtr.Zero, tarhw, SF.kj控件信息字典["ok"].LM類名, null);
                            }
                        }
                    }
                    retryCount++;
                    await Task.Delay(200, cts.Token);
                }
                if (retryCount >= maxRetries)
                {
                    return "超時,Failed";
                }
                if (tarhw == IntPtr.Zero)
                    return "中断Break";
                return "Find it";
            }
            catch (Exception)
            {
                return "Cancel ,Break;";
            }
        }
    }
}
