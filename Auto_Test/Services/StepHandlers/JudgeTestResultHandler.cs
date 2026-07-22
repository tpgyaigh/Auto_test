using Auto_Test.Services.TestModes;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services.StepHandlers
{
    public class JudgeTestResultHandler : IStepHandler
    {
        private readonly ITestExecutor _testExecutor;
        private readonly ILogger _logger;
        public JudgeTestResultHandler(ITestExecutor testExecutor, ILogger logger)
        {
            _testExecutor = testExecutor;
            _logger = logger;
        }
        public bool ShouldHandle(JobType jobType) => jobType == JobType.JudgeTestResult;
        public async Task<StepHandlerResult> HandleAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken)
        {
            var result = await modeStrategy.HandleJudgeTestResultStepAsync(
                step, stepIndex, testSteps, options, _testExecutor, _logger, cancellationToken);
            return new StepHandlerResult
            {
                TestResult = result,
                HandledByStrategy = true
            };
        }
    }
}
