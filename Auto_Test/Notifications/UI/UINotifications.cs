using MediatR;
using System;

namespace Auto_Test.Notifications.UI
{
    public class UpdateResultLabelNotification : INotification
    {
        public string Message { get; set; }
        public ResultLabelType LabelType { get; set; }
    }

    public class UpdateTestProgressNotification : INotification
    {
        public int StepIndex { get; set; }
        public string StepName { get; set; }
    }

    public class UpdateDataGridViewSelectionNotification : INotification
    {
        public int StepIndex { get; set; }
        public string StepName { get; set; }
        public string Source { get; set; } = "復判";
    }

    public class ShowAlertNotification : INotification
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public AlertSeverity Severity { get; set; }
    }

    public class ShowTestCompleteDialogNotification : INotification
    {
        public bool IsSuccess { get; set; }
        public TimeSpan Duration { get; set; }
    }

    public enum ResultLabelType
    {
        Normal,
        Pass,
        Fail,
        Warning
    }

    public enum AlertSeverity
    {
        Info,
        Warning,
        Error
    }
}
