using Auto_Test.Services;
using MediatR;
using System;

namespace Auto_Test.Notifications.Test
{
    public class TestStepProgressNotification : INotification
    {
        public int StepIndex { get; set; }
        public int TotalSteps { get; set; }
        public string StepName { get; set; }
        public StepStatus Status { get; set; }
        public TestStepResult Result { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class TestCompletedNotification : INotification
    {
        public TestSuiteResult Result { get; set; }
        public DateTime CompletedTime { get; set; }
        public TimeSpan Duration { get; set; }
    }
}
