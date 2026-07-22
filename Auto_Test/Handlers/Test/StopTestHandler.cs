using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Auto_Test.Requests.Test;
using Auto_Test.Services;
namespace Auto_Test.Handlers.Test
{
    public class StopTestHandler : IRequestHandler<StopTestRequest, bool>
    {
        private ILogger _logger;
        public StopTestHandler()
        {
            _logger = ServiceFactory.GetLogger();
        }
        public async Task<bool> Handle(StopTestRequest request, CancellationToken cancellationToken)
        {
            if (request.CancellationTokenSource == null)
            {
                _logger.Warning("[TEST] 没有CancellationTokenSource可以停止");
                return false;
            }
            _logger.Info($"[TEST] 停止测试，原因: {request.Reason}");
            try
            {
                request.CancellationTokenSource.Cancel();
                await Task.Delay(100, cancellationToken); // 短暂等待确保取消完成
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error($"[TEST] 停止测试时发生错误: {ex.Message}");
                return false;
            }
        }
    }
}
