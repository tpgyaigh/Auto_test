using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using DirectShowLib;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.CheckUSBDriverInstallation)]
        public async Task<string> CheckUSBDriverInstallation(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消檢查USB驅動,Break;";
            try
            {
                const int maxRetries = 100;
                int retryCount = 0;
                while (!cts.IsCancellationRequested && retryCount < maxRetries)
                {
                    DsDevice[] devices = DsDevice.GetDevicesOfCat(DirectShowLib.FilterCategory.VideoInputDevice);
                    foreach (DsDevice device in devices)
                    {
                        try
                        {
                            if (device.Name.Contains(SF.驅動名字))
                            {
                                return "找到USB攝像頭," + device.Name + ",Pass";
                            }
                        }
                        catch (Exception)
                        {
                            continue;
                        }
                    }
                    retryCount++;
                    await Task.Delay(100, cts.Token);
                }
                if (retryCount >= maxRetries)
                {
                    return "未找到指定USB攝像頭,Failed";
                }
                return "Cancel Break;";
            }
            catch (Exception ex)
            {
                return "USB驅動檢查異常:" + ex.Message + ",Failed";
            }
        }

        [JobHandler(JobType.CheckMicrophone)]
        public async Task<string> CheckMicrophone(SaveFile SF, CancellationTokenSource cts)
        {
            try
            {
                await Task.Delay(10, cts.Token);
                if (cts.IsCancellationRequested)
                    return "取消檢查麥克風,Break;";
                var b = SimpleAudioDetector.HasPhysicalMicrophone();
                if (b == true)
                {
                    return "檢測麥克風,Pass";
                }
                else
                {
                    return $"產品接觸不良?,Failed";
                }
            }
            catch (Exception ex)
            {
                return $"檢測麥克風失敗: {ex.Message},NG,Failed";
            }
        }
    }
}
