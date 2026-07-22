using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Auto_Test.Services;
namespace Auto_Test.Configuration
{
    public interface IConfigurationManager
    {
        T Load<T>(string fileName) where T : class, new();
        void Save<T>(T configuration, string fileName);
        string GetConfigurationPath(string fileName);
    }
    public class ConfigurationManager : IConfigurationManager
    {
        private readonly string _configurationDirectory;
        private readonly ILogger _logger;
        public ConfigurationManager(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configurationDirectory = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "Config");
        }
        public T Load<T>(string fileName) where T : class, new()
        {
            string filePath = GetConfigurationPath(fileName);
            if (!File.Exists(filePath))
            {
                _logger.Info($"配置文件不存在，使用默認配置: {fileName}");
                return new T();
            }
            try
            {
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                var config = JsonConvert.DeserializeObject<T>(json);
                _logger.Info($"成功加載配置: {fileName}");
                return config ?? new T();
            }
            catch (Exception ex)
            {
                _logger.Error($"加載配置失敗: {fileName}, 錯誤: {ex.Message}");
                return new T();
            }
        }
        public void Save<T>(T configuration, string fileName)
        {
            if (configuration == null) throw new ArgumentNullException(nameof(configuration));
            string filePath = GetConfigurationPath(fileName);
            try
            {
                string json = JsonConvert.SerializeObject(configuration, Formatting.Indented);
                File.WriteAllText(filePath, json, Encoding.UTF8);
                _logger.Info($"成功保存配置: {fileName}");
            }
            catch (Exception ex)
            {
                _logger.Error($"保存配置失敗: {fileName}, 錯誤: {ex.Message}");
                throw;
            }
        }
        public string GetConfigurationPath(string fileName)
        {
            return Path.Combine(_configurationDirectory, fileName);
        }
    }
}
