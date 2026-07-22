using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Auto_Test.Requests.Test;
using Auto_Test.Services;
using Auto_Test.基礎設施;
namespace Auto_Test.Handlers.Test
{
    public class StartTestHandler : IRequestHandler<StartTestRequest, Auto_Test.Services.TestSuiteResult>
    {
        private ITestOrchestrator _testOrchestrator;
        private ILogger _logger;
        public StartTestHandler()
        {
            _testOrchestrator = ServiceFactory.GetTestOrchestrator();
            _logger = ServiceFactory.GetLogger();
        }
        public async Task<Auto_Test.Services.TestSuiteResult> Handle(StartTestRequest request, CancellationToken cancellationToken)
        {
            if (request.TestSteps == null || request.TestSteps.Count == 0)
            {
                _logger.Warning("[TEST] 没有测试步骤");
                return new Auto_Test.Services.TestSuiteResult();
            }
            _logger.Info("[TEST] 开始执行测试");
            var options = new TestOrchestrationOptions();
            if (Program.GlobeSetting.使用模式.Equals("Manual"))
            {
                options.IsManualMode = true;
            }
            else
            {
                options.IsManualMode = false;
            }
            options.SerialNumber = request.SerialNumber;
            var result = await _testOrchestrator.RunTestSuiteAsync(request.TestSteps, options, cancellationToken);
            return result;
        }
    }
}
