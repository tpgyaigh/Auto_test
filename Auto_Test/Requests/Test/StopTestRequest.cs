using System;
using System.Threading;
using MediatR;
namespace Auto_Test.Requests.Test
{
    public class StopTestRequest : IRequest<bool>
    {
        public CancellationTokenSource CancellationTokenSource { get; set; }
        public string Reason { get; set; } = "用户停止";
    }
}
