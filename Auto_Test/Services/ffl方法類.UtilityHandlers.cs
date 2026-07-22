using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.輔助工具;
using Auto_Test.基礎設施;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.NoAction)]
        public string NoAction(SaveFile fl, CancellationTokenSource cts)
        {
            return "無動作OK";
        }

        [JobHandler(JobType.CZBZ)]
        public string CZBZ(SaveFile fl, CancellationTokenSource cts)
        {
            return "無動作OK";
        }

        [JobHandler(JobType.StepOver)]
        public string StepOver(SaveFile fl, CancellationTokenSource cts)
        {
            return "步驟結束,Pass";
        }

        [JobHandler(JobType.Delay)]
        public async Task<string> Delay(SaveFile SF, CancellationTokenSource cts)
        {
            if (SF.bz步驟信息.ms秒數 <= 0)
                return "無效時間,Failed;";
            try
            {
                await Task.Delay(SF.bz步驟信息.ms秒數, cts.Token);
                return "等待".Gettext() + SF.bz步驟信息.ms秒數 + "毫秒完成".Gettext() + ",Pass";
            }
            catch (Exception)
            {
                return "取消等待,Break";
            }
        }

        [JobHandler(JobType.JumpToStep)]
        public string JumpToStep(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消點擊和判斷結果,Break;";
            return "步驟跳轉,Pass";
        }

        [JobHandler(JobType.ToJiepi)]
        public async Task<string> ToJiepi(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            if (SF.hylj黑印路徑.IsnullorEmpty())
                return "未設置拋值路徑,Break";
            if (SF.tm條碼.IsnullorEmpty())
                return "無條碼,Failed";
            await Task.Delay(1, cts.Token);
            string txtpathname = Path.Combine(SF.hylj黑印路徑, SF.tm條碼 + ".txt");
            using (StreamWriter sw = File.CreateText(txtpathname))
            {
                sw.WriteLine(SF.tm條碼);
            }
            return "拋值完成,Pass";
        }
    }
}
