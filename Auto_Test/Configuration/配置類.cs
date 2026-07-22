
using Newtonsoft.Json;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Threading;
using System.Windows.Forms;
using Auto_Test.基礎設施;
namespace Auto_Test.Configuration
{
    public class MySettingStruct
    {
        public int WindowWidth { get; set; } = 800;
        public int WindowHeight { get; set; } = 600;
        public static string configDirectory;
        public static string LogDirectory = Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "Logs");
        public string 語種 { set; get; } = "CH";
        public string 使用模式 { set; get; } = "Manual";
        public bool DebugMode { get; set; } = false;
        public string 警示燈Port { set; get; } = "COM2";
        public string 通訊Port { set; get; } = "COM1";
        public string 通訊Port2 { set; get; } = "COM4";
        public string 稱重Port { set; get; } = "COM3";
        public string 服務器IP { set; get; } = "127.0.0.1";
        public int 服務器端口 { set; get; } = 12345;
    }
    public static class ConfigManager
    {
        private static readonly string ConfigPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TestAll",
            "settings.json");
        public static MySettingStruct LoadConfig()
        {
            try
            {
                if (File.Exists(ConfigPath))
                {
                    string json = File.ReadAllText(ConfigPath);
                    var config = JsonConvert.DeserializeObject<MySettingStruct>(json);
                    if (config.使用模式.Equals("Manual Operation", StringComparison.OrdinalIgnoreCase))
                    {
                        config.使用模式 = "Manual";
                        SaveConfig(config);
                    }
                    else if (config.使用模式.Equals("人工作業", StringComparison.OrdinalIgnoreCase))
                    {
                        config.使用模式 = "Manual";
                        SaveConfig(config);
                    }
                    else if (config.使用模式.Equals("自動作業", StringComparison.OrdinalIgnoreCase))
                    {
                        config.使用模式 = "Auto";
                        SaveConfig(config);
                    }
                    else if (config.使用模式.Equals("Automatic Operation", StringComparison.OrdinalIgnoreCase))
                    {
                        config.使用模式 = "Auto";
                        SaveConfig(config);
                    }
                    return config;
                }
            }
            catch (Exception ex)
            {
                Directory.CreateDirectory(MySettingStruct.LogDirectory);
                File.AppendAllText(Path.Combine(MySettingStruct.LogDirectory, "error.log"), $"[{DateTime.Now}] 配置加載失敗: {ex.Message}\n");
            }
            return CreateDefaultConfig();
        }
        public static void SaveConfig(MySettingStruct config)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(ConfigPath));
                string json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(ConfigPath, json);
            }
            catch (Exception ex)
            {
                Directory.CreateDirectory(MySettingStruct.LogDirectory);
                File.AppendAllText(Path.Combine(MySettingStruct.LogDirectory, "error.log"), $"[{DateTime.Now}] 配置保存失敗: {ex.Message}\n");
            }
        }
        private static MySettingStruct CreateDefaultConfig()
        {
            var config = new MySettingStruct();
            SaveConfig(config);
            return config;
        }
    }
    public static class ConfigurationJiaoben
    {
        public static string GetJiaoben脚本名称()
        {
            try
            {
                var config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                AppSettingsSection section = config.AppSettings;
                if (section.Settings["Jiaoben"] != null)
                {
                    return section.Settings["Jiaoben"].Value;
                }
            }
            catch (Exception abc)
            {
                MessageBox.Show("配置文件被损坏!".Gettext() + abc.Message);
                Environment.Exit(1);
            }
            return string.Empty;
        }
        public static string GetJiaoben辨识码()
        {
            try
            {
                var config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
                AppSettingsSection section = config.AppSettings;
                if (section.Settings["Bianshima"] != null)
                {
                    return section.Settings["Bianshima"].Value;
                }
            }
            catch (Exception abc)
            {
                MessageBox.Show("配置文件被损坏!".Gettext() + abc.Message);
                Environment.Exit(1);
            }
            return string.Empty;
        }
        public static void Write脚本名称(string JiaobenName)
        {
            var config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            AppSettingsSection section = config.AppSettings;
            if (section.Settings["Jiaoben"] == null)
            {
                section.Settings.Add("Jiaoben", JiaobenName);
                section.SectionInformation.ForceSave = true;
                config.Save();
            }
            else
            {
                section.Settings["Jiaoben"].Value = JiaobenName;
                section.SectionInformation.ForceSave = true;
                config.Save();
            }
        }
        public static void Write辨识码(string JiaobenName)
        {
            var config = System.Configuration.ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            AppSettingsSection section = config.AppSettings;
            if (section.Settings["Bianshima"] == null)
            {
                section.Settings.Add("Bianshima", JiaobenName);
                section.SectionInformation.ForceSave = true;
                config.Save();
            }
            else
            {
                section.Settings["Bianshima"].Value = JiaobenName;
                section.SectionInformation.ForceSave = true;
                config.Save();
            }
        }
    }
    public class MyBlockingCollection : BlockingCollection<string>
    {
        CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();
        public string myGet(int sec)
        {
            cancellationTokenSource = new CancellationTokenSource(sec * 1000);
            string sn = string.Empty;
            try
            {
                sn = Take(cancellationTokenSource.Token);
            }
            catch (Exception)
            {
            }
            return sn;
        }
    }
}
