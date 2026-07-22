using NAudio.CoreAudioApi;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
namespace Auto_Test
{
    public class SimpleAudioDetector
    {
        /// <summary>
        /// 檢測是否有物理麥克風
        /// </summary>
        public static bool HasPhysicalMicrophone()
        {
            try
            {
                var waveIn = new WaveInEvent
                {
                    DeviceNumber = 0,
                    WaveFormat = new WaveFormat(16000, 16, 1)
                };
                float maxLevel = 0;
                // 监听音频数据，计算音量
                waveIn.DataAvailable += (s, e) =>
                {
                    float level = CalculateLevel(e.Buffer, e.BytesRecorded);
                    if (level > maxLevel) maxLevel = level;
                };
                waveIn.StartRecording();
                Console.WriteLine("正在检测麦克风供电与功能...");
                // 采样 1 秒
                Thread.Sleep(1000);
                waveIn.StopRecording();
                waveIn.Dispose();
                // 这里就是你要的最终结果
                if (maxLevel > 0.002) // 有底噪 = 有电、正常
                {
                    Console.WriteLine("✅ 麦克风已供电、功能正常");
                    Console.WriteLine($"最大电平: {maxLevel:F4}");
                    return true;
                }
                else
                {
                    Console.WriteLine("❌ 麦克风无供电 / 未插上 / 损坏");
                    return false;
                }
            }
            catch
            {
                Console.WriteLine("❌ 麦克风无法打开");
                return false;
            }
}
        static float CalculateLevel(byte[] buffer, int bytesRecorded)
        {
            int max = 0;
            for (int i = 0; i < bytesRecorded; i += 2)
            {
                short sample = (short)(buffer[i] | (buffer[i + 1] << 8));
                if (Math.Abs(sample) > max)
                    max = Math.Abs(sample);
            }
            return max / 32768f; // 归一化 0~1
        }
        /// <summary>
        /// 獲取所有物理麥克風
        /// </summary>
        public static List<string> GetPhysicalMicrophoneNames()
        {
            var result = new List<string>();
            try
            {
                var enumerator = new MMDeviceEnumerator();
                var devices = enumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.All);
                foreach (var device in devices)
                {
                    if (IsPhysicalDevice(device))
                    {
                        result.Add($"{device.FriendlyName} ({device.State})");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"檢測錯誤: {ex.Message}");
            }
            return result;
        }
        private static bool IsPhysicalDevice(MMDevice device)
        {
            // 只檢查啟用的設備
            if (device.State != DeviceState.Active)
                return false;
            string deviceName = device.FriendlyName.ToLower();
            // 排除虛擬設備
            string[] virtualKeywords =
            {
            "virtual audio", "vb-audio", "voicemeeter",
            "cable", "loopback", "stereo mix", "what you hear"
        };
            foreach (var keyword in virtualKeywords)
            {
                if (deviceName.Contains(keyword))
                    return false;
            }
            return true;
        }
    }
}