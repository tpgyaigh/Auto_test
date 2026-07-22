using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test;
namespace Auto_Test.Services
{
    public class TestExecutor : ITestExecutor
    {
        private readonly DynamicFunctionInvoker _functionInvoker;
        private readonly ILogger _logger;
        public TestExecutor(DynamicFunctionInvoker functionInvoker, ILogger logger)
        {
            _functionInvoker = functionInvoker ?? throw new ArgumentNullException(nameof(functionInvoker));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<TestStepResult> ExecuteStepAsync(SaveFile step, CancellationToken cancellationToken = default)
        {
            if (step == null) throw new ArgumentNullException(nameof(step));
            return await ExecuteStepAsync(step.bz步驟信息.bzlx步驟類型, step, cancellationToken);
        }
        public async Task<TestStepResult> ExecuteStepAsync(JobType jobType, SaveFile step, CancellationToken cancellationToken = default)
        {
            if (step == null) throw new ArgumentNullException(nameof(step));
            var stopwatch = Stopwatch.StartNew();
            try
            {
                var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                object result = await _functionInvoker.InvokeAsync(
                    jobType,
                    cancellationToken,
                    step, cts);
                stopwatch.Stop();
                string resultStr = result?.ToString() ?? string.Empty;
                var status = ParseTestResultStatus(resultStr);
                if (status == TestResultStatus.Pass || status == TestResultStatus.Break)
                {
                    if (status == TestResultStatus.Pass)
                        return TestStepResult.Success(resultStr);
                    else
                        return TestStepResult.Break(resultStr);
                }
                else
                {
                    return TestStepResult.Failure(resultStr);
                }
            }
            catch (OperationCanceledException)
            {
                stopwatch.Stop();
                _logger.Info($"[STEP] 步驟已取消: {jobType}");
                return TestStepResult.Cancelled();
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                _logger.Error($"[STEP] 步驟執行異常: {jobType} - {ex.Message}");
                return TestStepResult.Failure($"異常: {ex.Message}", ex);
            }
        }
        private TestResultStatus ParseTestResultStatus(string resultStr)
        {
            if (string.IsNullOrEmpty(resultStr))
                return TestResultStatus.Failed;
            if (resultStr.Contains(TestResultStrings.Pass))
                return TestResultStatus.Pass;
            if (resultStr.Contains(TestResultStrings.Break))
                return TestResultStatus.Break;
            if (resultStr.Contains(TestResultStrings.Cancel))
                return TestResultStatus.Cancelled;
            return TestResultStatus.Failed;
        }
    }
}
