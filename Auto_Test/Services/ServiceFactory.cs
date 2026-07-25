using Auto_Test.Configuration;
using Auto_Test.通訊;
using Auto_Test.自動化;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Reflection;
namespace Auto_Test.Services
{
    public static class ServiceFactory
    {
        private static IServiceProvider _serviceProvider;
        private static object _mainForm;
        private static bool _isDisposed;

        // 通訊服務保留獨立引用以支援 Replace/Recreate 熱切換
        private static ICommunicationService _serialPortService;
        private static ICommunicationService _serialPortService2;
        private static ICommunicationService _tcpService;

        public static void Initialize()
        {
            var services = new ServiceCollection();

            // 基礎服務（單例）— 共用同一個 Logger 實例，避免兩個 Serilog 寫入同一檔案互相覆蓋
            var logger = new LoggerWrapper();
            services.AddSingleton<ILogger>(logger);
            services.AddSingleton<IConfigurationManager>(new ConfigurationManager(logger));
            services.AddSingleton<IAutomationService>(new AutomationService());

            // 通訊服務（獨立管理以支援熱切換）
            _serialPortService = new SerialPortCommunicationService(logger);
            _serialPortService2 = new SerialPortCommunicationService(logger);
            _tcpService = new TcpCommunicationService(logger);
            services.AddSingleton<ICommunicationService>(sp => _serialPortService);

            // MediatR（自動掃描 Handler）
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            _serviceProvider = services.BuildServiceProvider();
            _isDisposed = false;
        }

        public static void InitializeTestServices(DynamicFunctionInvoker functionInvoker)
        {
            if (functionInvoker == null)
                throw new ArgumentNullException(nameof(functionInvoker));

            var logger = GetLogger();
            var testExecutor = new TestExecutor(functionInvoker, logger);
            var recordManager = new TestRecordManager();

            // 使用建構子注入註冊 TestOrchestrator（使用向後相容的建構子）
            // 手動註冊為新的 ServiceCollection 並重建 provider
            var services = new ServiceCollection();
            services.AddSingleton<ILogger>(logger);
            services.AddSingleton<IConfigurationManager>(GetConfigurationManager());
            services.AddSingleton<IAutomationService>(GetAutomationService());
            services.AddSingleton<ICommunicationService>(_serialPortService);
            services.AddSingleton<ITestExecutor>(testExecutor);
            services.AddSingleton<TestRecordManager>(recordManager);
            services.AddSingleton<ITestOrchestrator>(sp =>
                new TestOrchestrator(testExecutor, logger, recordManager, GetMediator()));
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));

            _serviceProvider = services.BuildServiceProvider();
            _isDisposed = false;
        }

        #region Getters
        public static T GetRequiredService<T>() where T : class
        {
            return _serviceProvider?.GetRequiredService<T>()
                ?? throw new InvalidOperationException($"服務 {typeof(T).Name} 未註冊，服務工廠可能未初始化");
        }

        public static ILogger GetLogger()
        {
            return GetRequiredService<ILogger>();
        }

        public static IConfigurationManager GetConfigurationManager()
        {
            return GetRequiredService<IConfigurationManager>();
        }

        public static ICommunicationService GetSerialPortService()
        {
            return _serialPortService ?? throw new InvalidOperationException("串口服務未初始化");
        }

        public static ICommunicationService GetSerialPortService2()
        {
            return _serialPortService2 ?? throw new InvalidOperationException("串口2服務未初始化");
        }

        public static ICommunicationService GetTcpService()
        {
            return _tcpService ?? throw new InvalidOperationException("TCP服務未初始化");
        }

        public static ITestExecutor GetTestExecutor()
        {
            return GetRequiredService<ITestExecutor>();
        }

        public static ITestOrchestrator GetTestOrchestrator()
        {
            return GetRequiredService<ITestOrchestrator>();
        }

        public static IAutomationService GetAutomationService()
        {
            return GetRequiredService<IAutomationService>();
        }

        public static IMediator GetMediator()
        {
            return GetRequiredService<IMediator>();
        }

        public static void SetForm(object form)
        {
            _mainForm = form;
        }

        public static object GetForm()
        {
            return _mainForm;
        }
        #endregion

        #region Replace / Recreate - 支持断开重连
        /// <summary>
        /// 替換串口服務（會 Dispose 舊實例）
        /// </summary>
        public static void ReplaceSerialPortService(ICommunicationService service)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            _serialPortService?.Dispose();
            _serialPortService = service;
        }

        /// <summary>
        /// 替換串口2服務（會 Dispose 舊實例）
        /// </summary>
        public static void ReplaceSerialPortService2(ICommunicationService service)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            _serialPortService2?.Dispose();
            _serialPortService2 = service;
        }

        /// <summary>
        /// 替換TCP服務（會 Dispose 舊實例）
        /// </summary>
        public static void ReplaceTcpService(ICommunicationService service)
        {
            if (service == null) throw new ArgumentNullException(nameof(service));
            _tcpService?.Dispose();
            _tcpService = service;
        }

        /// <summary>
        /// 創建新的串口服務實例並替換（適用於切換串口/重連場景）
        /// </summary>
        public static ICommunicationService RecreateSerialPortService()
        {
            var service = new SerialPortCommunicationService(GetLogger());
            ReplaceSerialPortService(service);
            return service;
        }

        /// <summary>
        /// 創建新的串口2服務實例並替換
        /// </summary>
        public static ICommunicationService RecreateSerialPortService2()
        {
            var service = new SerialPortCommunicationService(GetLogger());
            ReplaceSerialPortService2(service);
            return service;
        }

        /// <summary>
        /// 創建新的TCP服務實例並替換（適用於切換服務器/重連場景）
        /// </summary>
        public static ICommunicationService RecreateTcpService()
        {
            var service = new TcpCommunicationService(GetLogger());
            ReplaceTcpService(service);
            return service;
        }

        /// <summary>
        /// 重置所有通訊服務（創建全新實例）
        /// </summary>
        public static void ResetCommunicationServices()
        {
            RecreateSerialPortService();
            RecreateSerialPortService2();
            RecreateTcpService();
        }
        #endregion

        #region Dispose
        public static void Dispose()
        {
            if (_isDisposed) return;
            _isDisposed = true;
            _serialPortService?.Dispose();
            _serialPortService = null;
            _serialPortService2?.Dispose();
            _serialPortService2 = null;
            _tcpService?.Dispose();
            _tcpService = null;
            _serviceProvider = null;
        }
        #endregion
    }
}
