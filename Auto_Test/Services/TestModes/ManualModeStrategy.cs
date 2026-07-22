using MediatR;

namespace Auto_Test.Services.TestModes
{
    public class ManualModeStrategy : BaseTestModeStrategy
    {
        public override bool ShouldRepeat => true;
        public ManualModeStrategy(IMediator mediator) : base(mediator)
        {
        }
    }
}
