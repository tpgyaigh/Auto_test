using System;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Services
{
    public enum TestResultStatus
    {
        Pass,
        Failed,
        Break,
        Cancelled
    }
    public interface ITestExecutor
    {
        Task<TestStepResult> ExecuteStepAsync(SaveFile step, CancellationToken cancellationToken = default);
        Task<TestStepResult> ExecuteStepAsync(JobType jobType, SaveFile step, CancellationToken cancellationToken = default);
    }
    public class TestStepResult
    {
        public int StepIndex { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Exception Exception { get; set; }
        public TimeSpan? Duration { get; set; }
        public TestResultStatus Status { get; set; }
        public static TestStepResult Success(string message = "Pass")
        {
            return new TestStepResult { IsSuccess = true, Message = message, Status = TestResultStatus.Pass };
        }
        public static TestStepResult Failure(string message, Exception exception = null)
        {
            return new TestStepResult { IsSuccess = false, Message = message, Exception = exception, Status = TestResultStatus.Failed };
        }
        public static TestStepResult Cancelled()
        {
            return new TestStepResult { IsSuccess = false, Message = "Break", Status = TestResultStatus.Cancelled };
        }
        public static TestStepResult Break(string message = "Break")
        {
            return new TestStepResult { IsSuccess = false, Message = message, Status = TestResultStatus.Break };
        }
    }
}
