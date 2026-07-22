using Auto_Test.Services.TestModes;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services.StepHandlers
{
    public class JumpToStepHandler : IStepHandler
    {
        private readonly ILogger _logger;
        public JumpToStepHandler(ILogger logger)
        {
            _logger = logger;
        }
        public bool ShouldHandle(JobType jobType) => jobType == JobType.JumpToStep;
        public Task<StepHandlerResult> HandleAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken)
        {
            _logger.Info($"[STEP {stepIndex:000}] 跳轉到: {step.bz步驟信息.跳轉步驟序號}");
            return Task.FromResult(new StepHandlerResult
            {
                TestResult = new TestStepResult
                {
                    IsSuccess = true,
                    Message = $"跳轉:{step.bz步驟信息.跳轉步驟序號},Pass",
                    Status = TestResultStatus.Pass
                },
                NewStepIndex = step.bz步驟信息.跳轉步驟序號 - 1
            });
        }
    }
}
