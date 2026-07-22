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
        private static ILogger _logger;
        private static ICommunicationService _serialPortService;
        private static ICommunicationService _serialPortService2;
        private static ICommunicationService _tcpService;
        private static ITestExecutor _testExecutor;
        private static ITestOrchestrator _testOrchestrator;
        private static IAutomationService _automationService;
        private static IConfigurationManager _configurationManager;
        private static IMediator _mediator;
        private static IServiceProvider _serviceProvider;
        private static object _mainForm;
        private static bool _isDisposed;
        public static void Initialize()
        {
            _logger = new LoggerWrapper();
            _configurationManager = new ConfigurationManager(_logger);
            _serialPortService = new SerialPortCommunicationService(_logger);
            _serialPortService2 = new SerialPortCommunicationService(_logger);
            _tcpService = new TcpCommunicationService(_logger);
            _automationService = new AutomationService();
            // 初始化 MediatR
            var services = new ServiceCollection();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            _serviceProvider = services.BuildServiceProvider();
            _mediator = _serviceProvider.GetRequiredService<IMediator>();
            _isDisposed = false;
        }
        public static void InitializeTestServices(DynamicFunctionInvoker functionInvoker)
        {
            if (functionInvoker == null)
                throw new ArgumentNullException(nameof(functionInvoker));
            _testExecutor = new TestExecutor(functionInvoker, _logger);
            var testRecordManager = new TestRecordManager();
            _testOrchestrator = new TestOrchestrator(_testExecutor, _logger, testRecordManager, _mediator);
        }
        #region Getters
        public static ILogger GetLogger()
        {
            return _logger ?? throw new InvalidOperationException("服務工廠未初始化");
        }
        public static IConfigurationManager GetConfigurationManager()
        {
            return _configurationManager ?? throw new InvalidOperationException("服務工廠未初始化");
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
            return _testExecutor ?? throw new InvalidOperationException("測試服務未初始化");
        }
        public static ITestOrchestrator GetTestOrchestrator()
        {
            return _testOrchestrator ?? throw new InvalidOperationException("測試服務未初始化");
        }
        public static IAutomationService GetAutomationService()
        {
            return _automationService ?? throw new InvalidOperationException("服務工廠未初始化");
        }
        public static IMediator GetMediator()
        {
            return _mediator ?? throw new InvalidOperationException("服務工廠未初始化");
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
            var service = new SerialPortCommunicationService(_logger);
            ReplaceSerialPortService(service);
            return service;
        }
        /// <summary>
        /// 創建新的串口2服務實例並替換
        /// </summary>
        public static ICommunicationService RecreateSerialPortService2()
        {
            var service = new SerialPortCommunicationService(_logger);
            ReplaceSerialPortService2(service);
            return service;
        }
        /// <summary>
        /// 創建新的TCP服務實例並替換（適用於切換服務器/重連場景）
        /// </summary>
        public static ICommunicationService RecreateTcpService()
        {
            var service = new TcpCommunicationService(_logger);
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
