using System;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Notifications.UI;
using MediatR;
namespace Auto_Test.Services.TestModes
{
    public abstract class BaseTestModeStrategy : ITestModeStrategy
    {
        protected readonly IMediator _mediator;
        public abstract bool ShouldRepeat { get; }

        protected BaseTestModeStrategy(IMediator mediator)
        {
            _mediator = mediator ?? throw new ArgumentNullException(nameof(mediator));
        }
        public async Task<TestStepResult> HandleJudgeTestResultStepAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestExecutor testExecutor,
            ILogger logger,
            CancellationToken cancellationToken)
        {
            logger.Info($"[STEP {stepIndex:000}] 判斷測試結果");

            // 1. 先直接執行一次（不算在復判次數內）
            var firstResult = await testExecutor.ExecuteStepAsync(step, cancellationToken);
            logger.Info($"[STEP {stepIndex:000}] 第一次結果: {firstResult.Message}");

            // 2. 結果不含 "Fail" → 直接返回
            if (!firstResult.Message.Contains(TestResultStrings.Failed))
            {
                return firstResult;
            }

            // 3. 結果含 "Fail" → 進入復判循環
            if (step.bz步驟信息.cf重複次數 > 0)
            {
                logger.Info($"[STEP {stepIndex:000}] 失敗，進入復判 ({step.bz步驟信息.cf重複次數}次)");
                return await ExecuteJudgeTestResultWithRetryAsync(
                    step, stepIndex, testSteps, options, testExecutor, logger, cancellationToken);
            }

            return firstResult;
        }
        protected async Task<TestStepResult> ExecuteJudgeTestResultWithRetryAsync(
            SaveFile step,
            int stepIndex,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestExecutor testExecutor,
            ILogger logger,
            CancellationToken cancellationToken)
        {
            int retryCount = step.bz步驟信息.cf重複次數;
            int attempt = 0;
            int[] preStepNumbers = step.bz步驟信息.cf需重複的步驟序號;
            bool preStepsContainSelf = preStepNumbers != null && preStepNumbers.Contains(stepIndex + 1);

            while (attempt < retryCount)
            {
                attempt++;
                UpdateDataGridViewSelection(stepIndex, step.bt標題, logger);
                logger.Info($"[STEP {stepIndex:000}] 第 {attempt}/{retryCount} 次復判");
                TestStepResult stepResult = null;

                // 先執行前步驟序列
                if (preStepNumbers != null && preStepNumbers.Length > 0)
                {
                    var (preStepsSuccess, selfResult) = await ExecutePreStepsAsync(
                        preStepNumbers, testSteps, options, testExecutor, logger, cancellationToken, stepIndex);
                    if (!preStepsSuccess)
                    {
                        logger.Warning($"[STEP {stepIndex:000}] 前步骤执行失败，跳过本次重试");
                        continue;
                    }
                    if (preStepsContainSelf && selfResult != null)
                    {
                        stepResult = selfResult;
                    }
                }

                // 執行當前步驟
                if (!preStepsContainSelf || stepResult == null)
                {
                    stepResult = await testExecutor.ExecuteStepAsync(step, cancellationToken);
                }

                // 判斷結果
                if (stepResult != null && !stepResult.Message.Contains(TestResultStrings.Failed))
                {
                    logger.Info($"[STEP {stepIndex:000}] 第 {attempt} 次復判成功: Pass");
                    return stepResult;
                }
                else
                {
                    logger.Warning($"[STEP {stepIndex:000}] 第 {attempt} 次復判失敗: {stepResult?.Message}");
                    // 不等待，直接下一次復判
                }
            }

            logger.Error($"[STEP {stepIndex:000}] 所有 {retryCount} 次復判皆失敗，最終結果: NG");
            return new TestStepResult
            {
                StepIndex = stepIndex,
                IsSuccess = false,
                Message = $"連續 {retryCount} 次復判皆失敗",
                Status = TestResultStatus.Failed
            };
        }
        /// <summary>
        /// 执行前步骤序列
        /// </summary>
        private async Task<(bool preStepsSuccess, TestStepResult selfStepResult)> ExecutePreStepsAsync(
            int[] preStepNumbers,
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            ITestExecutor testExecutor,
            ILogger logger,
            CancellationToken cancellationToken,
            int currentStepIndex = -1)
        {
            TestStepResult selfStepResult = null;
            foreach (int stepNum in preStepNumbers)
            {
                int stepIndex = stepNum ;
                if (stepIndex < 0 || stepIndex >= testSteps.Count)
                {
                    logger.Warning($"前步骤序号 {stepNum} 无效，跳过");
                    continue;
                }
                SaveFile preStep = testSteps[stepIndex];
                bool isSelfStep = (stepIndex == currentStepIndex);
                UpdateDataGridViewSelection(stepIndex, preStep.bt標題, logger);
                TestStepResult preStepResult = await testExecutor.ExecuteStepAsync(preStep, cancellationToken);
                logger.Info($"[STEP {stepIndex:000}] 前步驟 {stepNum} 結果: {preStepResult.Message}");
                if (isSelfStep)
                {
                    selfStepResult = preStepResult;
                    if (!preStepResult.IsSuccess)
                    {
                        logger.Warning($"[STEP {stepIndex:000}] 前步驟 {stepNum} 執行失敗");
                    }
                }
                else
                {
                    if (!preStepResult.IsSuccess)
                    {
                        logger.Error($"[STEP {stepIndex:000}] 前步驟 {stepNum} 失敗: {preStepResult.Message}");
                        return (false, null);
                    }
                }
            }
            return (true, selfStepResult);
        }
        /// <summary>
        /// 發布 DataGridView 選中通知（用於復判過程中即時顯示當前執行步驟）
        /// </summary>
        private void UpdateDataGridViewSelection(int stepIndex, string stepName, ILogger logger)
        {
            try
            {
                _mediator.Publish(new UpdateDataGridViewSelectionNotification
                {
                    StepIndex = stepIndex,
                    StepName = stepName,
                    Source = "復判"
                });
            }
            catch (Exception ex)
            {
                logger?.Warning($"[UI] 發布DataGridView選中通知失敗: {ex.Message}");
            }
        }
    }
}
