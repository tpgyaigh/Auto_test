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

            // 從字串尾部解析狀態：取最後一個非空片段（以逗號/分號分隔）
            // ffl 方法類慣例返回 "... ,Pass", "... ,Failed", "... ,Break;", "... ,Cancel"
            string suffix = GetLastToken(resultStr);
            if (string.IsNullOrEmpty(suffix))
                return TestResultStatus.Failed;

            if (string.Equals(suffix, TestResultStrings.Pass, StringComparison.OrdinalIgnoreCase))
                return TestResultStatus.Pass;
            if (string.Equals(suffix, TestResultStrings.Break, StringComparison.OrdinalIgnoreCase))
                return TestResultStatus.Break;
            if (string.Equals(suffix, TestResultStrings.Cancel, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(suffix, TestResultStrings.Cancelled, StringComparison.OrdinalIgnoreCase))
                return TestResultStatus.Cancelled;

            return TestResultStatus.Failed;
        }

        /// <summary>
        /// 從原始結果字串中提取狀態關鍵字（最後一個非空片段）
        /// </summary>
        internal static string GetLastToken(string resultStr)
        {
            if (string.IsNullOrEmpty(resultStr))
                return string.Empty;

            // 移除尾部空白、分號
            string trimmed = resultStr.TrimEnd().TrimEnd(';', '，', ',').TrimEnd();
            int lastComma = trimmed.LastIndexOfAny(new[] { ',', '，' });
            if (lastComma >= 0 && lastComma < trimmed.Length - 1)
            {
                return trimmed.Substring(lastComma + 1).Trim();
            }
            return trimmed; // 無分隔符時整串視為狀態
        }

        /// <summary>
        /// 從原始結果字串中提取純訊息（去掉尾部狀態片段）
        /// </summary>
        internal static string StripStatusSuffix(string resultStr)
        {
            if (string.IsNullOrEmpty(resultStr))
                return resultStr;

            string trimmed = resultStr.TrimEnd().TrimEnd(';', '，', ',').TrimEnd();
            int lastComma = trimmed.LastIndexOfAny(new[] { ',', '，' });
            if (lastComma >= 0)
            {
                return trimmed.Substring(0, lastComma).Trim();
            }
            return trimmed;
        }
    }
}
