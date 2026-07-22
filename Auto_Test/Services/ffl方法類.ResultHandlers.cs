using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using static Auto_Test.基礎設施.winapi;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.JudgeTestResult)]
        public async Task<string> JudgeTestResult(SaveFile SF, CancellationTokenSource cts)
        {
            const int maxAttempts = 3;
            const int retryDelay = 300;
            try
            {
                if (cts.IsCancellationRequested)
                    return "取消判斷結果,Break;";
                if (SF.kj控件信息字典["ok"].CK窗口.LM類名.IsnullorEmpty())
                    return "無效步驟,Failed";
                if (SF.kj控件信息字典["ok"].CK窗口.BT標題.IsnullorEmpty())
                    return "無效步驟,Failed";
            }
            catch (Exception sdf)
            {
                return sdf.Message + "Failed";
            }
            IntPtr fck父窗口 = IntPtr.Zero;
            for (int attempt = 0; attempt < maxAttempts; attempt++)
            {
                fck父窗口 = winapi.getcheckwindow(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名);
                if (fck父窗口 != IntPtr.Zero) break;
                if (attempt < maxAttempts - 1)
                {
                    await Task.Delay(retryDelay, cts.Token);
                }
            }
            if (fck父窗口 != IntPtr.Zero)
            {
                winapi.topwindow(fck父窗口);
            }
            if (fck父窗口 == IntPtr.Zero)
            {
                return SF.bt標題 + ":无窗口,Failed";
            }
            if (!winapi.IsWindow(fck父窗口))
            {
                return SF.bt標題 + "不是有效窗口,Failed";
            }
            try
            {
                const int maxLoopAttempts = 350;
                int loopCount = 0;
                while (!cts.IsCancellationRequested && loopCount < maxLoopAttempts)
                {
                    if (!winapi.IsWindow(fck父窗口))
                        return SF.bt標題 + "窗口关闭---Failed";
                    if (!winapi.IsWindowVisible(fck父窗口))
                        return SF.bt標題 + "窗口不可见,Failed";
                    await Task.Delay(retryDelay, cts.Token);
                    string ys = hd獲得顏色(fck父窗口, SF.kj控件信息字典["ok"].HSWZ滑鼠位置.X, SF.kj控件信息字典["ok"].HSWZ滑鼠位置.Y);
                    if (ys.Contains(TestResultStrings.Break))
                        return "窗口取色錯誤,Break";
                    if (SF.kj控件信息字典["ok"].HSWZ滑鼠位置顏色 == ys)
                    {
                        return SF.bt標題 + $"{ys},Check Pass";
                    }
                    if (SF.kj控件信息字典.Count > 1)
                    {
                        foreach (var item in SF.kj控件信息字典)
                        {
                            if (item.Key != "ok")
                            {
                                if (item.Value.HSWZ滑鼠位置顏色 == ys)
                                {
                                    return SF.bt標題 + "Failed_NG";
                                }
                            }
                        }
                    }
                    loopCount++;
                }
                if (loopCount >= maxLoopAttempts)
                {
                    return SF.bt標題 + "超時,Failed";
                }
            }
            catch (Exception ex)
            {
                return ex.Message + "Failed";
            }
            return "Cancel Break;";
        }

        [JobHandler(JobType.JudgeSFOK)]
        public async Task<string> JudgeSFOK(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消判斷結果,Break;";
            int retrycount = 0;
            try
            {
                DirectoryInfo diESR = new DirectoryInfo(SF.EMESReturnPath);
                while (!cts.IsCancellationRequested && retrycount < 50)
                {
                    await Task.Delay(200, cts.Token);
                    FileInfo[] fir = diESR.GetFiles("*.txt");
                    if (fir.Length != 0)
                        return "SF Pass";
                    retrycount++;
                }
            }
            catch (Exception ex)
            {
                return ex.Message + "Failed";
            }
            if (retrycount >= 50)
                return "等待拋值超時,Failed";
            return "Cancel Break;";
        }

        [JobHandler(JobType.SFisDone)]
        public async Task<string> SFisDone(SaveFile SF, CancellationTokenSource cts)
        {
            try
            {
                if (cts.IsCancellationRequested)
                    return "取消判斷結果,Break;";
                int retrycount = 0;
                DirectoryInfo diES = new DirectoryInfo(SF.EMESPath);
                DirectoryInfo diESR = new DirectoryInfo(SF.EMESReturnPath);
                int delay = 50;
                while (!cts.IsCancellationRequested && retrycount < 15)
                {
                    FileInfo[] fi = diES.GetFiles("*.txt");
                    FileInfo[] fir = diESR.GetFiles("*.txt");
                    if (fi.Length == 0 && fir.Length == 0)
                        return "SF Pass";
                    retrycount++;
                    await Task.Delay(delay, cts.Token);
                }
                if (retrycount >= 15)
                    return "超時, Failed";
            }
            catch (Exception xs)
            {
                return xs.Message + ",Failed";
            }
            return "Cancel Break;";
        }
    }
}
