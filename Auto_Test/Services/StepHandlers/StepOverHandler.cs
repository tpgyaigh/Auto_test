using Auto_Test.Services.TestModes;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services.StepHandlers
{
    public class StepOverHandler : IStepHandler
    {
        private readonly ILogger _logger;
        public StepOverHandler(ILogger logger)
        {
            _logger = logger;
        }
        public bool ShouldHandle(JobType jobType) => jobType == JobType.StepOver;
        public Task<StepHandlerResult> HandleAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken)
        {
            _logger.Info($"[STEP {stepIndex:000}] 完成: 步驟結束標識");
            return Task.FromResult(new StepHandlerResult
            {
                TestResult = new TestStepResult
                {
                    IsSuccess = true,
                    Message = "步驟到達結束標識,Pass",
                    Status = TestResultStatus.Pass
                },
                IsTerminalStep = true
            });
        }
    }
}
