using Auto_Test.Notifications.UI;
using Auto_Test.Services;
using Auto_Test.窗口類;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Auto_Test.Handlers.UI
{
    public abstract class BaseFormNotificationHandler
    {
        protected abstract void ExecuteOnForm(Form1 form);

        public Task Handle(CancellationToken cancellationToken)
        {
            try
            {
                object formObj = ServiceFactory.GetForm();
                if (formObj is Form1 form && form.IsHandleCreated)
                {
                    if (form.InvokeRequired)
                    {
                        form.BeginInvoke(new Action(() =>
                        {
                            try
                            {
                                ExecuteOnForm(form);
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Debug.WriteLine($"執行UI操作錯誤: {ex.Message}");
                            }
                        }));
                    }
                    else
                    {
                        ExecuteOnForm(form);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"獲取Form實例錯誤: {ex.Message}");
            }
            return Task.CompletedTask;
        }
    }

    public class UpdateResultLabelNotificationHandler : INotificationHandler<UpdateResultLabelNotification>
    {
        public Task Handle(UpdateResultLabelNotification notification, CancellationToken cancellationToken)
        {
            return new UpdateResultLabelHandler(notification).Handle(cancellationToken);
        }

        private class UpdateResultLabelHandler : BaseFormNotificationHandler
        {
            private readonly UpdateResultLabelNotification _notification;

            public UpdateResultLabelHandler(UpdateResultLabelNotification notification)
            {
                _notification = notification;
            }

            protected override void ExecuteOnForm(Form1 form)
            {
                if (form.ResultLabel == null) return;

                form.ResultLabel.Text = _notification.Message;
                switch (_notification.LabelType)
                {
                    case ResultLabelType.Pass:
                        form.ResultLabel.ForeColor = System.Drawing.Color.Green;
                        break;
                    case ResultLabelType.Fail:
                        form.ResultLabel.ForeColor = System.Drawing.Color.Red;
                        break;
                    case ResultLabelType.Warning:
                        form.ResultLabel.ForeColor = System.Drawing.Color.Orange;
                        break;
                    default:
                        form.ResultLabel.ForeColor = System.Drawing.Color.Black;
                        break;
                }
            }
        }
    }

    public class UpdateTestProgressNotificationHandler : INotificationHandler<UpdateTestProgressNotification>
    {
        public Task Handle(UpdateTestProgressNotification notification, CancellationToken cancellationToken)
        {
            return new UpdateTestProgressHandler(notification).Handle(cancellationToken);
        }

        private class UpdateTestProgressHandler : BaseFormNotificationHandler
        {
            private readonly UpdateTestProgressNotification _notification;

            public UpdateTestProgressHandler(UpdateTestProgressNotification notification)
            {
                _notification = notification;
            }

            protected override void ExecuteOnForm(Form1 form)
        {
            form._lastStepRunTime = DateTime.Now;
            if (_notification.StepIndex >= 0 && _notification.StepIndex < form.DataGridView1?.Rows.Count)
            {
                if (_notification.StepIndex > 0)
                {
                    form.EnsureRowVisible(form.DataGridView1, _notification.StepIndex - 1);
                }
                form.DataGridView1.Rows[_notification.StepIndex].Selected = true;
                form.DataGridView1.CurrentCell = form.DataGridView1.Rows[_notification.StepIndex].Cells[1];
                form.EnsureRowVisible(form.DataGridView1, _notification.StepIndex);
                form.ResultLabel.Text = $"TO:{_notification.StepIndex}:{_notification.StepName}";
                System.Diagnostics.Debug.WriteLine($"[UI] DataGridView selected row: {_notification.StepIndex}, StepName: {_notification.StepName}");
            }
            else
            {
                System.Diagnostics.Debug.WriteLine($"[UI] StepIndex {_notification.StepIndex} out of range, DataGridView rows: {form.DataGridView1?.Rows.Count}");
            }
        }
        }
    }

    public class ShowAlertNotificationHandler : INotificationHandler<ShowAlertNotification>
    {
        public Task Handle(ShowAlertNotification notification, CancellationToken cancellationToken)
        {
            return new ShowAlertHandler().Handle(cancellationToken);
        }

        private class ShowAlertHandler : BaseFormNotificationHandler
        {
            protected override async void ExecuteOnForm(Form1 form)
            {
                await form.HandleAlertAsync();
            }
        }
    }

    public class ShowTestCompleteDialogNotificationHandler : INotificationHandler<ShowTestCompleteDialogNotification>
    {
        public Task Handle(ShowTestCompleteDialogNotification notification, CancellationToken cancellationToken)
        {
            return new ShowTestCompleteDialogHandler().Handle(cancellationToken);
        }

        private class ShowTestCompleteDialogHandler : BaseFormNotificationHandler
        {
            protected override async void ExecuteOnForm(Form1 form)
            {
                await form.HandleTestCompleteDialogAsync();
            }
        }
    }

    public class UpdateDataGridViewSelectionNotificationHandler : INotificationHandler<UpdateDataGridViewSelectionNotification>
    {
        public Task Handle(UpdateDataGridViewSelectionNotification notification, CancellationToken cancellationToken)
        {
            return new UpdateDataGridViewSelectionHandler(notification).Handle(cancellationToken);
        }

        private class UpdateDataGridViewSelectionHandler : BaseFormNotificationHandler
        {
            private readonly UpdateDataGridViewSelectionNotification _notification;

            public UpdateDataGridViewSelectionHandler(UpdateDataGridViewSelectionNotification notification)
            {
                _notification = notification;
            }

            protected override void ExecuteOnForm(Form1 form)
            {
                if (_notification.StepIndex >= 0 && _notification.StepIndex < form.DataGridView1?.Rows.Count)
                {
                    form.DataGridView1.Rows[_notification.StepIndex].Selected = true;
                    form.DataGridView1.CurrentCell = form.DataGridView1.Rows[_notification.StepIndex].Cells[1];
                    form.EnsureRowVisible(form.DataGridView1, _notification.StepIndex);
                    form.ResultLabel.Text = $"{_notification.Source}:{_notification.StepIndex}:{_notification.StepName}";
                    System.Diagnostics.Debug.WriteLine($"[UI-{_notification.Source}] DataGridView selected row: {_notification.StepIndex}, StepName: {_notification.StepName}");
                }
            }
        }
    }
}
