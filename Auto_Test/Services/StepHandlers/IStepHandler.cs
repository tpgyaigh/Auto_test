using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Services.TestModes;
namespace Auto_Test.Services.StepHandlers
{
    public class StepHandlerResult
    {
        public TestStepResult TestResult { get; set; }
        public int? NewStepIndex { get; set; }
        public bool IsTerminalStep { get; set; }
        public string CapturedSN { get; set; }
        public bool ShouldUpdateSN { get; set; }
        public bool ShouldRunToJiepi { get; set; }
        public bool HandledByStrategy { get; set; }
    }
    public interface IStepHandler
    {
        Task<StepHandlerResult> HandleAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken);
        bool ShouldHandle(JobType jobType);
    }
}
