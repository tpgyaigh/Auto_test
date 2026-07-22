using MediatR;

namespace Auto_Test.Services.TestModes
{
    public class AutoModeStrategy : BaseTestModeStrategy
    {
        public override bool ShouldRepeat => false;
        public AutoModeStrategy(IMediator mediator) : base(mediator)
        {
        }
    }
}
