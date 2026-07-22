using Auto_Test.Notifications.Test;
using Auto_Test.Services;
using MediatR;
using System.Threading;
using System.Threading.Tasks;

namespace Auto_Test.Handlers.Test
{
    public class TestStepProgressNotificationHandler : INotificationHandler<TestStepProgressNotification>
    {
        private readonly ILogger _logger;
        public TestStepProgressNotificationHandler()
        {
            _logger = ServiceFactory.GetLogger();
        }
        public Task Handle(TestStepProgressNotification notification, CancellationToken cancellationToken)
        {
            _logger.Info($"[PROGRESS] 步驟 {notification.StepIndex}/{notification.TotalSteps}: {notification.StepName} - {notification.Status}");
            return Task.CompletedTask;
        }
    }
}
