using Auto_Test.Notifications.Test;
using Auto_Test.Notifications.UI;
using Auto_Test.Services.StepHandlers;
using Auto_Test.Services.TestModes;
using Auto_Test.基礎設施;
using Auto_Test.窗口類;
using MediatR;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services
{
    public class TestOrchestrator : ITestOrchestrator
    {
        private readonly ITestExecutor _testExecutor;
        private readonly ILogger _logger;
        private readonly TestRecordManager _recordManager;
        private readonly Dictionary<JobType, IStepHandler> _stepHandlers;
        private readonly NormalStepHandler _normalStepHandler;
        private readonly IMediator _mediator;
        public TestOrchestrator(
            ITestExecutor testExecutor,
            ILogger logger,
            TestRecordManager recordManager,
            Dictionary<JobType, IStepHandler> stepHandlers,
            NormalStepHandler normalStepHandler,
            IMediator mediator = null)
        {
            _testExecutor = testExecutor ?? throw new ArgumentNullException(nameof(testExecutor));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _recordManager = recordManager ?? throw new ArgumentNullException(nameof(recordManager));
            _stepHandlers = stepHandlers ?? throw new ArgumentNullException(nameof(stepHandlers));
            _normalStepHandler = normalStepHandler ?? throw new ArgumentNullException(nameof(normalStepHandler));
            _mediator = mediator;
        }
        public TestOrchestrator(ITestExecutor testExecutor, ILogger logger, TestRecordManager recordManager, IMediator mediator = null)
        {
            _testExecutor = testExecutor ?? throw new ArgumentNullException(nameof(testExecutor));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _recordManager = recordManager ?? throw new ArgumentNullException(nameof(recordManager));
            _mediator = mediator;
            _normalStepHandler = new NormalStepHandler(testExecutor, logger, mediator);
            _stepHandlers = new Dictionary<JobType, IStepHandler>
            {
                { JobType.StepOver, new StepOverHandler(logger) },
                { JobType.JumpToStep, new JumpToStepHandler(logger) },
                { JobType.JudgeTestResult, new JudgeTestResultHandler(testExecutor, logger) }
            };
        }
        public async Task<TestSuiteResult> RunTestSuiteAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            CancellationToken cancellationToken = default)
        {
            if (testSteps == null) throw new ArgumentNullException(nameof(testSteps));
            if (options == null) throw new ArgumentNullException(nameof(options));
            var stopwatch = Stopwatch.StartNew();
            var results = new List<TestStepResult>();
            string serialNumber = options.SerialNumber;
            _logger.Info($"[TEST] 開始 - 模式: {(options.IsManualMode ? "人工作業" : "自動通訊")}");
            string stationName = testSteps.Count > 0 ? GetStationNameFromTestSteps(testSteps) : null;
            _recordManager.StartNewTest(testSteps, options, stationName);
            try
            {
                ITestModeStrategy modeStrategy = options.IsManualMode
                    ? (ITestModeStrategy)new ManualModeStrategy(_mediator)
                    : new AutoModeStrategy(_mediator);
                await RunTestCoreAsync(testSteps, options, results, serialNumber, modeStrategy, cancellationToken);
            }
            catch (OperationCanceledException)
            {
                _logger.Info("[TEST] 測試已取消");
            }
            catch (Exception ex)
            {
                _logger.Error($"[TEST] 測試異常: {ex.Message}");
            }
            stopwatch.Stop();
            var suiteResult = new TestSuiteResult
            {
                IsSuccess = results.All(t => t.IsSuccess),
                SerialNumber = serialNumber,
                StepResults = results,
                Duration = stopwatch.Elapsed,
                TotalSteps = testSteps.Count,
                PassedSteps = results.Count(t => t.IsSuccess),
                FailedSteps = results.Count(t => !t.IsSuccess),
                Message = results.All(t => t.IsSuccess) ? "測試通過" : "測試失敗"
            };
            await _recordManager.CompleteTest(suiteResult);
            _mediator?.Publish(new TestCompletedNotification
            {
                Result = suiteResult,
                CompletedTime = DateTime.Now,
                Duration = suiteResult.Duration
            });
            return suiteResult;
        }
        private async Task RunTestCoreAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            List<TestStepResult> results,
            string serialNumber,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken)
        {
            bool hasJudgeWeightStep = testSteps.Any(t => t.bz步驟信息.bzlx步驟類型.Equals(JobType.JudgeWeightIsZero));
            do
            {
                var judgeResult = ValidateTestSteps(testSteps);
                if (judgeResult.Message != null)
                {
                    _mediator?.Publish(new UpdateResultLabelNotification
                    {
                        Message = $"0:{judgeResult.Message}",
                        LabelType = ResultLabelType.Fail
                    });
                    results.Add(judgeResult);
                    await HandleTestCompletionAsync(testSteps, options, results, cancellationToken);
                    return;
                }
                await ExecuteTestLoopAsync(testSteps, options, results, serialNumber, modeStrategy, cancellationToken);
            } while (modeStrategy.ShouldRepeat &&
                    hasJudgeWeightStep &&
                    !results.Any(t => t.Status.IsBreakStatus()) &&
                    !results.Any(t => t.Status.IsFailedStatus()));
            await HandleTestCompletionAsync(testSteps, options, results, cancellationToken);
        }
        private async Task ExecuteTestLoopAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            List<TestStepResult> results,
            string serialNumber,
            ITestModeStrategy modeStrategy,
            CancellationToken cancellationToken)
        {
            var stopwatch = Stopwatch.StartNew();
            string SN = string.Empty;
            for (int stepIndex = 0; stepIndex < testSteps.Count; stepIndex++)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    _logger.Info($"[STEP {stepIndex:000}] {(options.IsManualMode ? "取消" : "CANCELLED")}: {testSteps[stepIndex].bt標題}");
                    break;
                }
                SaveFile step = testSteps[stepIndex];
                if (step.bz步驟信息.fw復位標識)
                {
                    _logger.Info($"[STEP {stepIndex:000}] 跳過復位步驟: {step.bt標題}");
                    UpdateDataGridViewSelectionDirect(stepIndex, step.bt標題);
                    continue;
                }
                _logger.Info($"[STEP {stepIndex:000}] 開始: {step.bt標題}");
                _mediator?.Publish(new TestStepProgressNotification
                {
                    StepIndex = stepIndex,
                    TotalSteps = testSteps.Count,
                    StepName = step.bt標題,
                    Status = StepStatus.Starting,
                    Timestamp = DateTime.Now
                });
                UpdateDataGridViewSelectionDirect(stepIndex, step.bt標題);
                TestStepResult result;
                bool isStepOver = false;
                int? newStepIndex = null;
                if (_stepHandlers.TryGetValue(step.bz步驟信息.bzlx步驟類型, out var handler))
                {
                    var handlerResult = await handler.HandleAsync(step, stepIndex, testSteps, options, modeStrategy, cancellationToken);
                    result = handlerResult.TestResult;
                    newStepIndex = handlerResult.NewStepIndex;
                    isStepOver = handlerResult.IsTerminalStep;
                }
                else
                {
                    var handlerResult = await _normalStepHandler.HandleAsync(step, stepIndex, testSteps, options, modeStrategy, cancellationToken);
                    result = handlerResult.TestResult;
                    if (handlerResult.ShouldUpdateSN)
                    {
                        if (step.bz步驟信息.bzlx步驟類型 == JobType.OpenCameraforScanning)
                        {
                            SN = step.tm條碼;
                        }
                        else if (step.bz步驟信息.bzlx步驟類型 == JobType.GetWeight)
                        {
                            step.tm條碼 = SN;
                        }
                    }
                    if (handlerResult.ShouldRunToJiepi)
                    {
                        step.tm條碼 = SN;
                        await _normalStepHandler.HandleAsync(step, stepIndex, testSteps, options, modeStrategy, cancellationToken);
                        step.tm條碼 = string.Empty;
                    }
                }
                results.Add(result);
                if (isStepOver)
                {
                    _mediator?.Publish(new TestStepProgressNotification
                    {
                        StepIndex = stepIndex,
                        TotalSteps = testSteps.Count,
                        StepName = step.bt標題,
                        Status = result.IsSuccess ? StepStatus.Passed : StepStatus.Failed,
                        Result = result,
                        Timestamp = DateTime.Now
                    });
                    stepIndex = testSteps.Count;
                    continue;
                }
                if (newStepIndex.HasValue)
                {
                    stepIndex = newStepIndex.Value;
                    UpdateDataGridViewSelectionDirect(stepIndex, testSteps[stepIndex].bt標題);
                }
                _mediator?.Publish(new TestStepProgressNotification
                {
                    StepIndex = stepIndex,
                    TotalSteps = testSteps.Count,
                    StepName = step.bt標題,
                    Status = result.IsSuccess ? StepStatus.Passed : StepStatus.Failed,
                    Result = result,
                    Timestamp = DateTime.Now
                });
                //手動模式
                if (options.IsManualMode)
                {
                    if (result.Status.IsFailedStatus() || result.Message.Contains("NG"))
                    {
                         _logger.Error($"[TEST] 測試失敗於步驟 {stepIndex}");
                        _mediator?.Publish(new UpdateResultLabelNotification
                        {
                            Message = $"{stepIndex}:{result.Message}",
                            LabelType = ResultLabelType.Fail
                        });
                        _logger.Error($"[STEP {stepIndex:000}] 失敗: {step.bt標題} - {result.Message}");
                        _recordManager.RecordStepFailure(stepIndex, step, result.Message);
                        if (step.bz步驟信息.ngNG后下一步 != 999)
                        {

                            stepIndex = step.bz步驟信息.ngNG后下一步-1;
                             _logger.Warning($"[STEP {stepIndex:000}] 跳轉到第 {stepIndex+1} 步");
                           
                            continue;
                        }
                       
                        break;
                    }
                    else if (result.Status.IsBreakStatus())
                    {
                        _logger.Info($"[STEP {stepIndex:000}] 中斷: {result.Message}");
                        _mediator?.Publish(new UpdateResultLabelNotification
                        {
                            Message = $"{stepIndex}:{result.Message}",
                            LabelType = ResultLabelType.Warning
                        });
                        break;
                    }
                }
                //自動模式
                else
                {
                    if (!string.IsNullOrEmpty(options.SerialNumber))
                        serialNumber = options.SerialNumber;
                    if (result.Status.IsFailedStatus() || result.Message.Contains("NG"))
                    {
                         _logger.Error($"[TEST] 測試失敗於步驟 {stepIndex}");
                        _mediator?.Publish(new UpdateResultLabelNotification
                        {
                            Message = $"{stepIndex}:{result.Message}",
                            LabelType = ResultLabelType.Fail
                        });
                        _logger.Info($"[STEP {stepIndex:000}] FAILED: {result.Message}");
                        _recordManager.RecordStepFailure(stepIndex, step, result.Message);
                        if (step.bz步驟信息.ngNG后下一步 != 999)
                        {
                             stepIndex = step.bz步驟信息.ngNG后下一步-1;
                            _logger.Warning($"[STEP {stepIndex:000}] 跳轉到第 {stepIndex+1} 步");
 
                            continue;
                        }
                        if (string.IsNullOrEmpty(serialNumber))
                            serialNumber = "無條碼";
                    
                        break;
                    }
                    else if (result.Status.IsBreakStatus())
                    {
                        _logger.Info($"[STEP {stepIndex:000}] 中斷: {result.Message}");
                        _mediator?.Publish(new UpdateResultLabelNotification
                        {
                            Message = $"{stepIndex}:{result.Message}",
                            LabelType = ResultLabelType.Warning
                        });
                        break;
                    }
                }

                await Task.Delay(options.IsManualMode ? 1 : 0, cancellationToken);
            }

        }
        private TestStepResult ValidateTestSteps(ImmutableList<SaveFile> testSteps)
        {
            int stepCount = 0;
            TestStepResult judgeResult = new TestStepResult();
            var stepOverStep = testSteps.FirstOrDefault(t => t.bz步驟信息.bzlx步驟類型 == JobType.StepOver);
            if (stepOverStep != null)
            {
                //這裡做步驟防呆,如果FW測試不在步驟結束前的6步之內就報錯;
                stepCount = stepOverStep.bz步驟信息.wdxx我的序號 - 6;
                foreach (var item in testSteps)
                {
                    if (item.kj控件信息字典 != null && item.kj控件信息字典.Count > 0)
                    {
                        var firstControl = item.kj控件信息字典.FirstOrDefault().Value;
                        if (firstControl?.CK窗口 != null && firstControl.CK窗口.BT標題 != null)
                        {
                            if (firstControl.CK窗口.BT標題.Contains("DFUChecks"))
                            {
                                int mynum = item.bz步驟信息.wdxx我的序號;
                                if (mynum < stepCount)
                                {
                                    judgeResult = new TestStepResult
                                    {
                                        Message = "FW測試只能放到最後進行測試;Failed",
                                        IsSuccess = false,
                                        Status = TestResultStatus.Failed
                                    };
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                judgeResult = new TestStepResult
                {
                    Message = "步驟需要增加:步驟結束 的步驟;Failed",
                    IsSuccess = false,
                    Status = TestResultStatus.Failed
                };
            }
            return judgeResult;
        }
        private async Task HandleTestCompletionAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            List<TestStepResult> results,
            CancellationToken cancellationToken)
        {
            if (!cancellationToken.IsCancellationRequested &&
                !results.Any(t => t.Status.IsFailedStatus()) &&
                !results.Any(t => t.Status.IsBreakStatus()))
            {
                _logger.Info(options.IsManualMode ? "[TEST] 所有步驟通過" : "[TEST] 自動作業模式 - 所有步驟通過");
                _mediator?.Publish(new ShowTestCompleteDialogNotification
                {
                    IsSuccess = true,
                    Duration = TimeSpan.Zero
                });
            }
            else
            {
                await Task.Delay(200, cancellationToken);

                await RunResetLoopAsync(testSteps, options, cancellationToken);
                _mediator?.Publish(new ShowAlertNotification
                {
                    Title = "測試異常",
                    Message = "測試過程中出現錯誤",
                    Severity = AlertSeverity.Error
                });
            }
        }
        public async Task<string> RunResetLoopAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            CancellationToken cancellationToken = default)
        {
            if (testSteps == null) throw new ArgumentNullException(nameof(testSteps));
            if (options == null) throw new ArgumentNullException(nameof(options));
            _logger.Info("[RESET] 開始復位");
            for (int stepIndex = 0; stepIndex < testSteps.Count; stepIndex++)
            {
                SaveFile step = testSteps[stepIndex];
                if (!step.bz步驟信息.fw復位標識) continue;
                _logger.Info($"[RESET] 執行: {step.bt標題}");
                _mediator?.Publish(new TestStepProgressNotification
                {
                    StepIndex = stepIndex,
                    TotalSteps = testSteps.Count,
                    StepName = step.bt標題,
                    Status = StepStatus.Starting,
                    Timestamp = DateTime.Now
                });
                UpdateDataGridViewSelectionDirect(stepIndex, step.bt標題);
                TestStepResult result = await _testExecutor.ExecuteStepAsync(step, cancellationToken);
                _mediator?.Publish(new UpdateResultLabelNotification
                {
                    Message = result.Message,
                    LabelType = result.IsSuccess ? ResultLabelType.Pass : ResultLabelType.Fail
                });
                _mediator?.Publish(new TestStepProgressNotification
                {
                    StepIndex = stepIndex,
                    TotalSteps = testSteps.Count,
                    StepName = step.bt標題,
                    Status = result.IsSuccess ? StepStatus.Passed : StepStatus.Failed,
                    Result = result,
                    Timestamp = DateTime.Now
                });
            }
            _logger.Info("[RESET] 復位完成");
            return " 復位完成".Gettext();
        }
        private string GetStationNameFromTestSteps(ImmutableList<SaveFile> testSteps)
        {
            try
            {
                if (testSteps.Count > 0)
                {
                    var firstStep = testSteps[0];
                    if (!string.IsNullOrEmpty(firstStep.md程式名字))
                    {
                        return firstStep.md程式名字;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Warning($"获取站别名称失败: {ex.Message}");
            }
            return GetDefaultStationName();
        }
        private string GetDefaultStationName()
        {
            return Environment.MachineName;
        }
        private void UpdateDataGridViewSelectionDirect(int stepIndex, string stepName)
        {
            try
            {
                object formObj = ServiceFactory.GetForm();
              
                if (formObj is Form1 form && form.IsHandleCreated)
                {
                     
                    form.BeginInvoke(new Action(() =>
                    {
                        try
                        {
                            if (stepIndex >= 0 && stepIndex < form.DataGridView1?.Rows.Count)
                            {
                                form.DataGridView1.Rows[stepIndex].Selected = true;
                                form.DataGridView1.CurrentCell = form.DataGridView1.Rows[stepIndex].Cells[1];
                                form.EnsureRowVisible(form.DataGridView1, stepIndex);
                                form.ResultLabel.Text = $"TO:{stepIndex}:{stepName}";
                                _logger.Info($"[UI-Direct] DataGridView selected row: {stepIndex}, StepName: {stepName}");
                            }
                            else
                            {
                                _logger.Warning($"[UI-Direct] StepIndex {stepIndex} out of range, DataGridView rows: {form.DataGridView1?.Rows.Count}");
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.Error($"[UI-Direct] Error: {ex.Message}");
                        }
                    }));
                }
                else
                {
                    _logger.Warning($"[UI-Direct] Form is null or handle not created");
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"[UI-Direct] GetForm error: {ex.Message}");
            }
        }
    }
}
