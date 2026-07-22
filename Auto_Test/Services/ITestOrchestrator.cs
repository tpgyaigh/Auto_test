using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test;
namespace Auto_Test.Services
{
    public interface ITestOrchestrator
    {
        Task<TestSuiteResult> RunTestSuiteAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            CancellationToken cancellationToken = default);
        Task<string> RunResetLoopAsync(
            ImmutableList<SaveFile> testSteps,
            TestOrchestrationOptions options,
            CancellationToken cancellationToken = default);
    }
    public class TestOrchestrationOptions
    {
        public bool IsManualMode { get; set; } = false;
        public string SerialNumber { get; set; } = string.Empty;
    }
    public enum StepStatus
    {
        Starting,
        Running,
        Passed,
        Failed,
        Cancelled
    }
    public class TestSuiteResult
    {
        public bool IsSuccess { get; set; }
        public string SerialNumber { get; set; }
        public List<TestStepResult> StepResults { get; set; }
        public TimeSpan Duration { get; set; }
        public int TotalSteps { get; set; }
        public int PassedSteps { get; set; }
        public int FailedSteps { get; set; }
        public string Message { get; set; }
    }
}
