using System;
using System.Diagnostics;
using System.Management;
namespace Auto_Test.基礎設施
{
    internal static class DeviceManager
    {
        public static string EnableOrDisableCamera(string cameraName, bool enable)
        {
            try
            {
                bool result = EnableOrDisableDevice(cameraName, enable);
                if (result)
                {
                    return $"摄像头 {cameraName} {(enable ? "启用" : "禁用")} 成功";
                }
                else
                {
                    return $"摄像头 {cameraName} {(enable ? "启用" : "禁用")} 失败";
                }
            }
            catch (Exception ex)
            {
                return $"操作失败: {ex.Message}Failed";
            }
        }
        #region 新的设备管理实现
        private static bool EnableOrDisableDevice(string deviceName, bool enable)
        {
            try
            {
                Debug.WriteLine($"尝试{(enable ? "启用" : "禁用")}设备: {deviceName}");
                if (TryEnableOrDisableDeviceByWMI(deviceName, enable))
                {
                    return true;
                }
                Debug.WriteLine("WMI方法失败，尝试PowerShell方法");
                return TryEnableOrDisableDeviceByPowerShell(deviceName, enable);
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"设备操作异常: {ex.Message}");
                return false;
            }
        }
        private static bool TryEnableOrDisableDeviceByWMI(string deviceName, bool enable)
        {
            try
            {
                string query = "SELECT * FROM Win32_PnPEntity WHERE " +
                    "PNPClass = 'Image' OR " +
                    "PNPClass = 'Camera' OR " +
                    "PNPClass = 'USB' OR " +
                    "Description LIKE '%Camera%' OR " +
                    "Description LIKE '%Webcam%' OR " +
                    "Description LIKE '%视频%' OR " +
                    "FriendlyName LIKE '%Camera%' OR " +
                    "FriendlyName LIKE '%Webcam%' OR " +
                    "FriendlyName LIKE '%视频%'";
                using (var searcher = new ManagementObjectSearcher(query))
                {
                    foreach (ManagementObject device in searcher.Get())
                    {
                        string name = device["Name"]?.ToString() ?? "";
                        string friendlyName = device["FriendlyName"]?.ToString() ?? "";
                        string description = device["Description"]?.ToString() ?? "";
                        string pnpClass = device["PNPClass"]?.ToString() ?? "";
                        if (name.IndexOf(deviceName, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            friendlyName.IndexOf(deviceName, StringComparison.OrdinalIgnoreCase) >= 0 ||
                            description.IndexOf(deviceName, StringComparison.OrdinalIgnoreCase) >= 0)
                        {
                            Debug.WriteLine($"WMI找到设备: {name} (PNPClass: {pnpClass})");
                            try
                            {
                                ManagementBaseObject inParams = device.GetMethodParameters("Enable");
                                if (inParams != null)
                                {
                                    inParams["Enable"] = enable;
                                    ManagementBaseObject outParams = device.InvokeMethod("Enable", inParams, null);
                                    if (outParams != null)
                                    {
                                        uint result = (uint)outParams["ReturnValue"];
                                        Debug.WriteLine($"WMI操作结果: {result}");
                                        if (result == 0)
                                            return true;
                                        else
                                            Debug.WriteLine($"Enable方法返回错误码: {result}");
                                    }
                                    else
                                    {
                                        Debug.WriteLine("调用Enable方法失败");
                                    }
                                }
                                else
                                {
                                    Debug.WriteLine("设备不支持Enable方法");
                                }
                            }
                            catch (Exception ex)
                            {
                                Debug.WriteLine($"尝试Enable方法时出错: {ex.Message}");
                            }
                        }
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"WMI异常: {ex.Message}");
                return false;
            }
        }
        private static bool TryEnableOrDisableDeviceByPowerShell(string deviceName, bool enable)
        {
            try
            {
                string action = enable ? "Enable" : "Disable";
                string psCommand = $@"
                    $device = Get-PnpDevice | Where-Object {{ $_.FriendlyName -like '*{deviceName}*' }}
                    if ($device) {{
                        $result = {action}-PnpDevice -InstanceId $device.InstanceId -ErrorAction Stop
                        Write-Output 'Success'
                    }} else {{
                        Write-Output 'DeviceNotFound'
                    }}
                ";
                Debug.WriteLine("执行PowerShell命令...");
                System.Diagnostics.Process process = new System.Diagnostics.Process();
                process.StartInfo.FileName = "powershell.exe";
                process.StartInfo.Arguments = $"-Command \"{psCommand}\"";
                process.StartInfo.UseShellExecute = false;
                process.StartInfo.RedirectStandardOutput = true;
                process.StartInfo.RedirectStandardError = true;
                process.StartInfo.CreateNoWindow = true;
                process.StartInfo.Verb = "runas";
                process.Start();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();
                process.WaitForExit();
                Debug.WriteLine($"PowerShell输出: {output}");
                if (!string.IsNullOrEmpty(error))
                {
                    Debug.WriteLine($"PowerShell错误: {error}");
                }
                if (output.Contains("Success"))
                {
                    Debug.WriteLine($"设备{(enable ? "启用" : "禁用")}成功");
                    return true;
                }
                else if (output.Contains("DeviceNotFound"))
                {
                    Debug.WriteLine("未找到目标设备");
                    return false;
                }
                else
                {
                    Debug.WriteLine("操作失败");
                    return false;
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"PowerShell异常: {ex.Message}");
                return false;
            }
        }
        #endregion
    }
}
