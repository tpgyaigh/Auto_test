using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Auto_Test.Notifications.Test;
using Auto_Test.Services;
namespace Auto_Test.Handlers.Test
{
    public class TestCompletedNotificationHandler : INotificationHandler<TestCompletedNotification>
    {
        private ILogger _logger;
        public TestCompletedNotificationHandler()
        {
            _logger = ServiceFactory.GetLogger();
        }
        public Task Handle(TestCompletedNotification notification, CancellationToken cancellationToken)
        {
            string resultStatus = notification.Result.IsSuccess ? "成功" : "失败";
            _logger.Info($"[TEST] 測試{resultStatus}，耗時: {notification.Duration.TotalSeconds:F2}秒");
            return Task.CompletedTask;
        }
    }
}
