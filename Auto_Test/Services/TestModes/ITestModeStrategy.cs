using System.Collections.Immutable;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services.TestModes
{
    public interface ITestModeStrategy
    {
        bool ShouldRepeat { get; }
        Task<TestStepResult> HandleJudgeTestResultStepAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestExecutor testExecutor,
            ILogger logger,
            CancellationToken cancellationToken);
    }
}
