using System;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.HighUPass)]
        public async Task<string> HighUPass(SaveFile fl, CancellationTokenSource cts)
        {
            if (fl.bz步驟信息.jdq繼電器序號 == 999)
                return "無效繼電器序號,Failed;";
            if (!IsConnected)
                return "串口未連接Failed";
            _comHelper1.PrepareForWait("0_0#");
            await WriteToSerial("Quevol");
            var result = _comHelper1.WaitForResponse(3000, "0_0#");
            if (result.Signaled && _comHelper1.ResponseReceived)
            {
                if (_comHelper1.ReceivedData.Length >= 4)
                {
                    int _num = _comHelper1.ReceivedData.IndexOf("_");
                    string sbstr = _comHelper1.ReceivedData.Substring(_num + 1, _comHelper1.ReceivedData.Length - _num - 2);
                    if (!sbstr.IsnullorEmpty())
                    {
                        if (double.TryParse(sbstr, out double vol))
                        {
                            if (vol > 1.5 && vol < 3.4)
                            {
                                return "高電平Pass".Gettext();
                            }
                        }
                    }
                }
                return "高電平NG,Failed".Gettext();
            }
            return "高電平NG,Failed".Gettext();
        }

        [JobHandler(JobType.LowUPass)]
        public async Task<string> LowUPass(SaveFile fl, CancellationTokenSource cts)
        {
            if (fl.bz步驟信息.jdq繼電器序號 == 999)
                return "無效繼電器序號,Failed;";
            if (!IsConnected)
                return "串口未連接Failed";
            _comHelper1.PrepareForWait("0_4444#");
            await WriteToSerial("Quevol");
            var result = _comHelper1.WaitForResponse(3000, "0_4444#");
            if (result.Signaled && _comHelper1.ResponseReceived)
            {
                if (_comHelper1.ReceivedData.Length >= 4 && _comHelper1.ReceivedData.IndexOf("#") > 0)
                {
                    int _num = _comHelper1.ReceivedData.IndexOf("_");
                    string sbstr = _comHelper1.ReceivedData.Substring(_num + 1, _comHelper1.ReceivedData.Length - _num - 2);
                    if (!sbstr.IsnullorEmpty())
                    {
                        if (double.TryParse(sbstr, out double vol))
                        {
                            if (vol <= 1.5)
                            {
                                return "低電平Pass".Gettext();
                            }
                        }
                    }
                }
                return "低電平NG,Failed".Gettext();
            }
            return "低電平NG,Failed".Gettext();
        }

        [JobHandler(JobType.Relay_Action)]
        public async Task<string> Relay_Action(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消繼電器動作,Break;";
            if (SF.bz步驟信息.jdq繼電器序號 == 999)
                return "無效繼電器序號,Failed;";
            if (!IsConnected)
            {
                return "串口未連接Failed";
            }
            string des = SF.bz步驟信息.斷開繼電器 ? "斷開" : "閉合";
            try
            {
                await Task.Delay(100, cts.Token);
                if (SF.bz步驟信息.jdq繼電器序號 != 999)
                {
                    if (SF.bz步驟信息.斷開繼電器 == true)
                    {
                        if (IsConnected)
                            await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 0");
                        else
                            return "串口未連接Failed";
                    }
                    else
                    {
                        if (IsConnected)
                            await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 1");
                        else
                            return "串口未連接Failed";
                    }
                }
                await Task.Delay(100, cts.Token);
            }
            catch (Exception sdf)
            {
                return sdf.Message + ",Failed;";
            }
            return (SF.bz步驟信息.jdq繼電器序號).ToString() + $"號繼電器{des}Pass";
        }

        [JobHandler(JobType.SerialOrder)]
        public async Task<string> SerialOrder(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            if (IsConnected)
            {
                _comHelper1.PrepareForWait("0_4444#");
                await WriteToSerial(SF.串口命令);
            }
            else
                return "串口未連接Failed";
            var result = _comHelper1.WaitForResponse(2000, "0_4444#");
            if (result.Signaled && _comHelper1.ResponseReceived)
            {
                if (_comHelper1.ReceivedData == SF.串口返回)
                    return "返回:" + _comHelper1.ReceivedData + ",Pass";
                else
                    return "返回:" + _comHelper1.ReceivedData + ",Failed;";
            }
            return "串口未回復,Failed".Gettext();
        }

        [JobHandler(JobType.CheckCoverisOpen)]
        public async Task<string> CheckCoverisOpen(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消串口命令,Break;";
            const int maxRetries = 10;
            int retryCount = 0;
            
            while (!cts.IsCancellationRequested && retryCount < maxRetries)
            {
                if (IsConnected)
                {
                    _comHelper1.PrepareForWait("0_4444#");
                    await WriteToSerial("Quesw");
                }
                else
                    return "串口未連接Failed";

                var result = _comHelper1.WaitForResponse(2000, "0_4444#");
                if (result.Signaled && _comHelper1.ResponseReceived)
                {
                    if (_comHelper1.ReceivedData == SF.串口返回)
                        return "返回:" + _comHelper1.ReceivedData + ",Pass";
                    else
                        return "返回:" + _comHelper1.ReceivedData + ",Failed;";
                }
                
                retryCount++;
                if (retryCount < maxRetries)
                    await Task.Delay(200, cts.Token);
            }
            return "串口未回復,Failed".Gettext();
        }
    }
}
