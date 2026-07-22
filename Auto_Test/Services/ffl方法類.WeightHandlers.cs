using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.輔助工具;
using Auto_Test.基礎設施;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.JudgeWeightIsHave)]
        public async Task<string> JudgeWeightIsHave(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            double wgh = 0;
            int maxRetries = 10;
            int retryCount = 0;
            while ((wgh < SF.重量警戒值 || wgh > SF.規格上限) && !cts.IsCancellationRequested && retryCount < maxRetries)
            {
                await Task.Delay(1000, cts.Token);
                if (cts.IsCancellationRequested)
                    return "取消串口命令,Break;";
                if (IsConnected2)
                {
                    _comHelper2.PrepareForWait();
                    byte[] command = new byte[] { 0x1B, 0x70 };
                    await WriteToSerial2Byte(command, 0, command.Length);
                }
                else
                    return "稱重串口未連接Failed";
                var result = _comHelper2.WaitForResponse(2000);
                if (result.Signaled && _comHelper2.ResponseReceived)
                {
                    wgh = ParseWeight(_comHelper2.ReceivedData);
                    Debug.WriteLine(wgh);
                    if (wgh >= SF.重量警戒值 && wgh <= SF.規格上限)
                        return "返回:重量" + wgh.ToString() + ",Pass";
                }
                else
                {
                    if (IsConnected2)
                    {
                        retryCount++;
                        if (retryCount >= maxRetries)
                            return $"超時重試{maxRetries}次失敗,Failed";
                        continue;
                    }
                    else
                    {
                        return "串口斷開,Failed".Gettext();
                    }
                }
            }
            if (retryCount >= maxRetries)
                return $"超時重試{maxRetries}次失敗,Failed";
            return "取消判斷, Break";
        }

        [JobHandler(JobType.JudgeWeightIsZero)]
        public async Task<string> JudgeWeightIsZero(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            double wgh = 1;
            int maxRetries = 10;
            int retryCount = 0;
            try
            {
                while (wgh != 0 && !cts.IsCancellationRequested && retryCount < maxRetries)
                {
                    await Task.Delay(500, cts.Token);
                    if (cts.IsCancellationRequested)
                        return "取消串口命令,Break;";
                    if (IsConnected2)
                    {
                        _comHelper2.PrepareForWait();
                        byte[] command = new byte[] { 0x1B, 0x70 };
                        await WriteToSerial2Byte(command, 0, command.Length);
                    }
                    else
                        return "稱重串口未連接Failed";
                    var result = _comHelper2.WaitForResponse(2000);
                    if (result.Signaled && _comHelper2.ResponseReceived)
                    {
                        wgh = ParseWeight(_comHelper2.ReceivedData);
                        Debug.WriteLine(wgh);
                        if (Math.Abs(wgh) == 0)
                            return "返回:重量" + wgh.ToString() + ",Pass";
                    }
                    else
                    {
                        if (IsConnected2)
                        {
                            retryCount++;
                            if (retryCount >= maxRetries)
                                return $"超時重試{maxRetries}次失敗,Failed";
                            continue;
                        }
                        else
                            return "串口斷開,Failed";
                    }
                }
                if (retryCount >= maxRetries)
                    return $"超時重試{maxRetries}次失敗,Failed";
            }
            catch (Exception ex)
            {
                return ex.Message + ",Failed";
            }
            return "取消判斷,Break";
        }

        [JobHandler(JobType.SetZero)]
        public async Task<string> SetZero(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            await Task.Delay(200, cts.Token);
            if (IsConnected2)
            {
                byte[] command = new byte[] { 0x1B, 0x74 };
                await WriteToSerial2Byte(command, 0, command.Length);
            }
            else
                return "稱重串口未連接Failed";
            return "歸零,Pass";
        }

        [JobHandler(JobType.GetWeight)]
        public async Task<string> GetWeight(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            bool ifok = false;
            double wgh = 0;
            string weightresult = string.Empty;
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            if (IsConnected2)
            {
                _comHelper2.PrepareForWait();
                byte[] command = new byte[] { 0x1B, 0x70 };
                await WriteToSerial2Byte(command, 0, command.Length);
            }
            else
                return "稱重串口未連接Failed";
            var result = _comHelper2.WaitForResponse(2000);
            if (result.Signaled && _comHelper2.ResponseReceived)
            {
                wgh = ParseWeight(_comHelper2.ReceivedData);
                if (wgh >= SF.規格下限 && wgh < SF.規格上限)
                {
                    ifok = true;
                }
                else
                {
                    ifok = false;
                }
                weightresult = SF.規格下限.ToString() + "," + SF.規格上限.ToString() + "," + wgh.ToString();
            }
            else if (result.Signaled)
            {
                return "串口未回復,Failed".Gettext();
            }
            else
            {
                return "串口未回復,Failed".Gettext();
            }
            if (!SF.tm條碼.IsnullorEmpty())
            {
                if (!SF.EMESReturnPath.IsnullorEmpty())
                {
                    string[] files = Directory.GetFiles(SF.EMESPath);
                    string tm = string.Empty;
                    foreach (string file in files)
                    {
                        File.Delete(file);
                        tm = Path.GetFileNameWithoutExtension(file);
                    }
                    if (files.Length > 0)
                    {
                        string outputFile = System.IO.Path.Combine(SF.EMESReturnPath, $"{tm}.txt");
                        using (StreamWriter sw = File.CreateText(outputFile))
                        {
                            if (ifok)
                                sw.WriteLine("PASS,");
                            else
                                sw.WriteLine("NG,CZ01");
                            sw.WriteLine(weightresult);
                        }
                    }
                }
            }
            if (ifok)
                return "下限:" + SF.規格下限.ToString() + ",上限:" + SF.規格上限.ToString() + ",實際:" + wgh.ToString() + ",   Pass";
            else
                return "下限:" + SF.規格下限.ToString() + ",上限:" + SF.規格上限.ToString() + ",實際:" + wgh.ToString() + ",   Failed";
        }
    }
}
