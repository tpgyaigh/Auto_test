using MediatR;
using System;
using System.Collections.Immutable;
using System.Threading;
using Auto_Test.Services;
namespace Auto_Test.Requests.Test
{
    public class StartTestRequest : IRequest<Auto_Test.Services.TestSuiteResult>
    {
        public ImmutableList<SaveFile> TestSteps { get; set; }
        public CancellationTokenSource CancellationTokenSource { get; set; }
        public DateTime TestStartTime { get; set; }
        public string SerialNumber { get; set; }
    }
}
