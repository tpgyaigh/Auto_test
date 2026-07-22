using Auto_Test.Notifications.UI;
using Auto_Test.Services.TestModes;
using MediatR;
using System.Collections.Immutable;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services.StepHandlers
{
    public class NormalStepHandler : IStepHandler
    {
        private readonly ITestExecutor _testExecutor;
        private readonly ILogger _logger;
        private readonly IMediator _mediator;
        public NormalStepHandler(ITestExecutor testExecutor, ILogger logger, IMediator mediator = null)
        {
            _testExecutor = testExecutor;
            _logger = logger;
            _mediator = mediator;
        }
        public bool ShouldHandle(JobType jobType) => true;
        public async Task<StepHandlerResult> HandleAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken)
        {
            _logger.Info($"[STEP {stepIndex:000}] 執行: {step.bt標題}");
            TestStepResult result = await _testExecutor.ExecuteStepAsync(step, cancellationToken);
            _logger.Info($"[STEP {stepIndex:000}] 結果: {result.Message}");
            _mediator?.Publish(new UpdateResultLabelNotification
            {
                Message = $"{stepIndex}:{result.Message}",
                LabelType = result.IsSuccess ? ResultLabelType.Pass : ResultLabelType.Fail
            });
            var handlerResult = new StepHandlerResult
            {
                TestResult = result
            };
            if (step.bz步驟信息.bzlx步驟類型 == JobType.OpenCameraforScanning)
            {
                handlerResult.CapturedSN = step.tm條碼;
                handlerResult.ShouldUpdateSN = true;
            }
            else if (step.bz步驟信息.bzlx步驟類型 == JobType.GetWeight)
            {
                handlerResult.ShouldUpdateSN = true;
            }
            else if (step.bz步驟信息.bzlx步驟類型 == JobType.ToJiepi)
            {
                handlerResult.ShouldRunToJiepi = true;
            }
            else if (step.bz步驟信息.bzlx步驟類型 == JobType.InputBarcodeToTextBox)
            {
                _logger.Info($"已輸入條碼: {step.tm條碼}");
                step.tm條碼 = string.Empty;
            }
            return handlerResult;
        }
    }
}
