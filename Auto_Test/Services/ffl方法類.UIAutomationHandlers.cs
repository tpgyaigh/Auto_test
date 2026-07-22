using Auto_Test.基礎設施;
using Auto_Test.窗口類;
using Auto_Test.自動化;
using Auto_Test.輔助工具;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using static Auto_Test.基礎設施.winapi;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.RecordKeyMouse)]
        public string RecordKeyMouse(SaveFile fl, CancellationTokenSource cts)
        {
            InputRecorder ir = new InputRecorder();
            ir._recordedEvents = fl.js鍵鼠錄製list;
            ir.Playback();
            FloatingBubble.Show("回放結束", null, false, 2000);
            return "回放完成,Pass".Gettext();
        }

        [JobHandler(JobType.FindArea)]
        public async Task<string> FindArea(SaveFile SF, CancellationTokenSource cts)
        {
            try
            {
                if (cts.IsCancellationRequested)
                    return "取消點擊,Break;";
                zx_program(this, "開始查找區域");
                string result = await Task.Run(() =>
                   {
                       bool findpic = UIZDGUI自動化工具.FindPic(SF, cts);
                       if (!findpic)
                           return "未找到區域,Failed";
                       else
                           return "找到區域,Pass";
                   });
                return result;
            }
            catch (Exception x)
            {
                return x.Message + ",Failed";
            }
        }

        [JobHandler(JobType.PressButton)]
        public async Task<string> PressButton(SaveFile SF, CancellationTokenSource cts)
        {
            try
            {
                if (cts.IsCancellationRequested)
                    return "取消點擊,Break;";
                if (string.IsNullOrEmpty(SF.kj控件信息字典["ok"].CK窗口.LM類名))
                    return SF.bt標題 + "無窗口類名Failed";
                IntPtr tarhw = IntPtr.Zero;
                int pid = 0;
                int delay = 500;
                int maxRetries = 8;
                int retryCount = 0;
                while (retryCount < maxRetries && tarhw == IntPtr.Zero)
                {
                    if (cts.IsCancellationRequested)
                        return SF.bt標題 + "Failed";
                    tarhw = winapi.FindnumWindow0324(
                        SF.kj控件信息字典["ok"].CK窗口.BT標題,
                        SF.kj控件信息字典["ok"].CK窗口.LM類名,
                        SF.kj控件信息字典["ok"].kjnum,
                        ref pid);
                    if (tarhw != IntPtr.Zero)
                        break;
                    if (retryCount == 2 && tarhw == IntPtr.Zero)
                    {
                        string path = Path.GetDirectoryName(SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑);
                        if (!File.Exists(SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑))
                            return SF.bt標題 + "窗口和程序文件不存在Failed";
                        winapi.ShellExecute(IntPtr.Zero, "open", SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑, "", path, 5);
                        if (!SF.窗口完成圖片.IsnullorEmpty())
                        {
                            bool findpic = UIZDGUI自動化工具.FindPic(SF, cts);
                            string result = findpic ? "找到區域,Pass" : "被點擊按鈕的窗口啟動失敗,Failed";
                            if (result.Contains(TestResultStrings.Pass))
                            {
                                zx_program(this, "窗口初始化完畢");
                                break;
                            }
                        }
                        else
                            await Task.Delay(2000);
                    }
                    else
                    {
                        await Task.Delay(delay, cts.Token);
                        delay = Math.Max(delay / 2, 100);
                    }
                    retryCount++;
                }
                if (tarhw == IntPtr.Zero)
                {
                    return SF.bt標題 + "Can not Find Button ,Failed";
                }
                IntPtr phwnd = winapi.GetParent(tarhw);
                while (winapi.GetParent(phwnd) != IntPtr.Zero)
                    phwnd = winapi.GetParent(phwnd);
                if (phwnd == IntPtr.Zero)
                    phwnd = tarhw;
                winapi.topwindow(phwnd);
                IntPtr iptr = winapi.GetForegroundWindow();
                if (iptr != phwnd)
                {
                    return "點擊按鈕:".Gettext() + " 失敗,Failed".Gettext();
                }
                bool isWindowReady = await WaitForWindowReady(tarhw, cts);
                if (!isWindowReady)
                {
                    return "窗口未就绪,Failed";
                }
                if (!SF.窗口完成圖片.IsnullorEmpty())
                {
                    bool findpic = UIZDGUI自動化工具.FindPic(SF, cts);
                    string result = findpic ? "找到區域,Pass" : "被點擊按鈕的窗口啟動失敗,Failed";
                    if (result.Contains(TestResultStrings.Pass))
                    {
                        zx_program(this, "窗口初始化完畢");

                    }
                    else
                        return "Button Not Show Failed";
                }
                Rect rect = new Rect();
                getwindowrect(phwnd, out rect);
                System.Drawing.Point noldpt;
                GetCursorPos(out noldpt);
                winapi.SetCursorPos(rect.Left + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.X, rect.Top + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.Y);
                await Task.Delay(200, cts.Token);
                if (SF.kj控件信息字典.ContainsKey("ng"))
                {
                    bool presssuccess = false;
                    for (int i = 0; i < 2; i++)
                    {
                        await Task.Delay(10, cts.Token);
                        mouse_event(0X0002, (uint)(rect.Left + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.X), (uint)(rect.Top + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.Y), 0, 0);
                        await Task.Delay(15, cts.Token);
                        mouse_event(0X0004, (uint)(rect.Left + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.X), (uint)(rect.Top + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.Y), 0, 0);
                        await Task.Delay(10, cts.Token);
                        string ys = hd獲得顏色(phwnd, SF.kj控件信息字典["ng"].HSWZ滑鼠位置.X, SF.kj控件信息字典["ng"].HSWZ滑鼠位置.Y);
                        if (ys.Contains(TestResultStrings.Break))
                            return "窗口取色錯誤,Failed";
                        int j = 0;
                        while (j < 10)
                        {
                            if (ys == SF.kj控件信息字典["ng"].HSWZ滑鼠位置顏色)
                            {
                                await Task.Delay(30, cts.Token);
                                ys = hd獲得顏色(phwnd, SF.kj控件信息字典["ng"].HSWZ滑鼠位置.X, SF.kj控件信息字典["ng"].HSWZ滑鼠位置.Y);
                            }
                            else
                            {
                                presssuccess = true;
                                break;
                            }
                            j++;
                        }
                        if (presssuccess == true)
                            break;
                    }
                    SetCursorPos(noldpt.X, noldpt.Y);
                    if (presssuccess)
                        return "點擊成功,Pass";
                    else
                        return "點擊失敗,Failed";
                }
                else
                {
                    await Task.Delay(10, cts.Token);
                    mouse_event(0X0002, (uint)(rect.Left + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.X), (uint)(rect.Top + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.Y), 0, 0);
                    await Task.Delay(15, cts.Token);
                    mouse_event(0X0004, (uint)(rect.Left + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.X), (uint)(rect.Top + SF.kj控件信息字典["ok"].HSWZ滑鼠位置.Y), 0, 0);
                    await Task.Delay(10, cts.Token);
                    SetCursorPos(noldpt.X, noldpt.Y);
                }
                return "點擊完成,Pass".Gettext();
            }
            catch (Exception ex)
            {
                return ex.Message + ",Failed";
            }
        }

        [JobHandler(JobType.PressArea)]
        public async Task<string> PressArea(SaveFile SF, CancellationTokenSource cts)
        {
            string backs = string.Empty;
            try
            {
                if (cts.IsCancellationRequested)
                    return "取消點擊區域,Break;";
                if (string.IsNullOrEmpty(SF.kj控件信息字典["ok"].CK窗口.LM類名))
                    return SF.bt標題 + "無窗口類名Failed";
                IntPtr zcc = IntPtr.Zero;
                zcc = winapi.FindWindow部分類名標題(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名);
                IntPtr tarhw = IntPtr.Zero;
                int pid = 0;
                tarhw = winapi.FindnumWindow0324(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名, SF.kj控件信息字典["ok"].kjnum, ref pid);
                int jc = 0;
                while (jc < 3 && tarhw == IntPtr.Zero)
                {
                    tarhw = winapi.FindnumWindow0324(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名, SF.kj控件信息字典["ok"].kjnum, ref pid);
                    await Task.Delay(100, cts.Token);
                    if (cts.IsCancellationRequested)
                        return SF.bt標題 + "Failed";
                    Logger.Info("###尋找按鈕次數:" + jc.ToString());
                    jc++;
                }
                if (tarhw == IntPtr.Zero)
                {
                    string path = Path.GetDirectoryName(SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑);
                    if (!File.Exists(SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑))
                        return SF.bt標題 + "窗口和程序文件不存在Failed";
                    winapi.ShellExecute(IntPtr.Zero, "open", SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑, "", path, 5);
                    if (cts.IsCancellationRequested)
                        return SF.bt標題 + "Failed";
                    await Task.Delay(1500, cts.Token);
                }
                jc = 0;
                while (jc < 6 && tarhw == IntPtr.Zero)
                {
                    tarhw = winapi.FindnumWindow0324(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名, SF.kj控件信息字典["ok"].kjnum, ref pid);
                    if (cts.IsCancellationRequested)
                        return SF.bt標題 + "Failed";
                    if (tarhw == IntPtr.Zero)
                        await Task.Delay(500, cts.Token);
                    jc++;
                }
                if (tarhw == IntPtr.Zero)
                {
                    return SF.bt標題 + "Can not Find Button ,Failed";
                }
                IntPtr phwnd = winapi.GetParent(tarhw);
                while (winapi.GetParent(phwnd) != IntPtr.Zero)
                    phwnd = winapi.GetParent(phwnd);
                if (phwnd == IntPtr.Zero)
                    phwnd = tarhw;
                winapi.BringToFront(phwnd);
                await Task.Delay(200, cts.Token);
                if (string.IsNullOrEmpty(SF.kj控件信息字典["ok"].JTLJ截圖Base64))
                    return SF.bt標題 + "無圖像Failed;";
                int i = 0;
                while (i++ < 3)
                {
                    backs = UIZDGUI自動化工具.DJKJ點擊控件信息(SF.kj控件信息字典["ok"]);
                    if (backs.IsnullorEmpty() || backs.Contains(TestResultStrings.Failed))
                    {
                        await Task.Delay(200, cts.Token);
                        continue;
                    }
                    else
                    {
                        break;
                    }
                }
                if (backs.IsnullorEmpty() || backs.Contains(TestResultStrings.Failed))
                    return "點擊失敗,Failed";
            }
            catch (Exception ex)
            {
                return ex.Message + ",Failed";
            }
            return backs + " 完成,Pass".Gettext();
        }
    }
}
