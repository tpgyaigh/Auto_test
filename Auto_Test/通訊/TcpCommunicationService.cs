using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Services;
namespace Auto_Test.通訊
{
    public class TcpCommunicationService : ICommunicationService
    {
        private const int BUFFER_SIZE = 4096;
        private readonly SemaphoreSlim _sendLock = new SemaphoreSlim(1, 1);
        private readonly ILogger _logger;
        private TcpClient _client;
        private NetworkStream _stream;
        private bool _disposed;
        private CancellationTokenSource _receiveCts;
        public bool IsConnected => _client?.Connected ?? false;
        public bool IsRunning => _client?.Connected ?? false;
        public event EventHandler<string> MessageReceived;
        public event EventHandler<bool> ConnectionStateChanged;
        public TcpCommunicationService(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public async Task<bool> ConnectAsync(string address, int port, int timeoutMs = 5000)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TcpCommunicationService));
            _logger.Info($"開始TCP連接: {address}:{port}, 超時時間: {timeoutMs}ms");
            await DisconnectAsync();
            try
            {
                _client = new TcpClient();
                _receiveCts = new CancellationTokenSource();
                _logger.Debug($"創建TCP客戶端, 開始連接...");
                var connectTask = _client.ConnectAsync(address, port);
                var delayTask = Task.Delay(timeoutMs, _receiveCts.Token);
                var completedTask = await Task.WhenAny(connectTask, delayTask);
                if (completedTask == delayTask)
                {
                    _logger.Warning($"TCP連接超時: {address}:{port}, 超時時間: {timeoutMs}ms");
                    throw new TimeoutException("Connection timed out");
                }
                await connectTask;
                _stream = _client.GetStream();
                _logger.Info($"TCP連接成功: {address}:{port}");
                _ = Task.Run(() => ReceiveMessagesAsync(_receiveCts.Token), _receiveCts.Token);
                ConnectionStateChanged?.Invoke(this, true);
                _logger.Debug($"TCP連接狀態變更: 已連接");
                return true;
            }
            catch (Exception ex)
            {
                ConnectionStateChanged?.Invoke(this, false);
                _logger.Error($"TCP連接失敗: {address}:{port}, 錯誤: {ex.Message}");
                return false;
            }
        }
        public async Task<bool> ConnectTcpAsync(string address, int port, CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TcpCommunicationService));
            _logger.Info($"開始TCP連接(異步): {address}:{port}");
            await DisconnectAsync();
            try
            {
                _client = new TcpClient();
                _receiveCts = new CancellationTokenSource();
                _logger.Debug($"創建TCP客戶端, 開始異步連接...");
                await _client.ConnectAsync(address, port);
                _stream = _client.GetStream();
                _logger.Info($"TCP連接成功(異步): {address}:{port}");
                _ = Task.Run(() => ReceiveMessagesAsync(_receiveCts.Token), _receiveCts.Token);
                ConnectionStateChanged?.Invoke(this, true);
                _logger.Debug($"TCP連接狀態變更: 已連接");
                return true;
            }
            catch (Exception ex)
            {
                ConnectionStateChanged?.Invoke(this, false);
                _logger.Error($"TCP連接失敗(異步): {address}:{port}, 錯誤: {ex.Message}");
                return false;
            }
        }
        public Task<bool> ConnectSerialAsync(string portName, int baudRate, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("TCP 服務不支持串口連接");
        }
        public Task SendByteAsync(byte[] data, int start, int length)
        {
            throw new NotSupportedException("TCP 服務不支持串口連接");
        }
        public Task DisconnectAsync()
        {
            if (_disposed) return Task.CompletedTask;
            _logger.Info("開始斷開TCP連接");
            _receiveCts?.Cancel();
            try
            {
                _stream?.Close();
                _stream?.Dispose();
                _logger.Debug("TCP流已關閉");
            }
            catch (Exception ex)
            {
                _logger.Warning($"關閉TCP流時發生錯誤: {ex.Message}");
            }
            finally
            {
                _stream = null;
            }
            try
            {
                _client?.Close();
                _client?.Dispose();
                _logger.Debug("TCP客戶端已關閉");
            }
            catch (Exception ex)
            {
                _logger.Warning($"關閉TCP客戶端時發生錯誤: {ex.Message}");
            }
            finally
            {
                _client = null;
            }
            _receiveCts?.Dispose();
            _receiveCts = null;
            ConnectionStateChanged?.Invoke(this, false);
            _logger.Info("TCP連接已斷開");
            return Task.CompletedTask;
        }
        public void Disconnect()
        {
            DisconnectAsync().GetAwaiter().GetResult();
        }
        public async Task SendAsync(string data)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TcpCommunicationService));
            if (!IsConnected)
            {
                _logger.Warning("嘗試發送TCP數據但未連接");
                return;
            }
            await _sendLock.WaitAsync();
            try
            {
                if(!data.Equals(光箱協議.心跳))
                {
                
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
               
                await _stream.WriteAsync(bytes, 0, bytes.Length);
                _logger.Info($"[發送成功] TCP數據已發送, 長度: {bytes.Length} 字節");
                }
            }
            catch (Exception ex)
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                _logger.Error($"[發送失敗] TCP數據發送失敗: {ex.Message}, 數據: {data}");
            }
            finally
            {
                _sendLock.Release();
            }
        }
        public async Task SendAsync(string data, CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TcpCommunicationService));
            if (!IsConnected)
            {
                _logger.Warning("嘗試發送TCP數據但未連接");
                throw new InvalidOperationException("TCP連接未建立");
            }
            await _sendLock.WaitAsync(cancellationToken);
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(data);
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                if(data != 光箱協議.心跳)
                {                                
                    
                    await _stream.WriteAsync(bytes, 0, bytes.Length, cancellationToken);
                    _logger.Info($"[發送成功] TCP數據已發送, 長度: {bytes.Length} 字節");
                }
            }
            catch (Exception ex)
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                _logger.Error($"[發送失敗][{timestamp}] TCP數據發送失敗: {ex.Message}, 數據: {data}");
                throw;
            }
            finally
            {
                _sendLock.Release();
            }
        }
        public async Task<string> ReceiveAsync(CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(TcpCommunicationService));
            if (!IsConnected) throw new InvalidOperationException("未連接");
            var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
            _logger.Debug($"[接收][{timestamp}] 開始接收TCP數據");
            byte[] buffer = new byte[BUFFER_SIZE];
            int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
            if (bytesRead == 0)
            {
                _logger.Warning($"[接收失敗][{timestamp}] TCP連接已關閉");
                throw new InvalidOperationException("連接已關閉");
            }
            string receivedData = Encoding.UTF8.GetString(buffer, 0, bytesRead);
            _logger.Info($"[接收成功][{timestamp}] TCP數據已接收, 長度: {bytesRead} 字節, 內容: {receivedData}");
            return receivedData;
        }
        private async Task ReceiveMessagesAsync(CancellationToken cancellationToken)
        {
            byte[] buffer = new byte[BUFFER_SIZE];
            _logger.Debug("開始TCP消息接收循環");
            try
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                    int bytesRead = await _stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);
                    if (bytesRead == 0)
                    {
                        _logger.Warning($"[接收][{timestamp}] TCP連接已關閉，停止接收循環");
                        break;
                    }
                    string message = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                    _logger.Info($"[接收][{timestamp}] TCP消息已接收, 長度: {bytesRead} 字節, 內容: {message}");
                    MessageReceived?.Invoke(this, message);
                    
                }
            }
            catch (OperationCanceledException)
            {
                _logger.Debug("TCP消息接收循環已取消");
            }
            catch (Exception ex)
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                _logger.Error($"[接收錯誤][{timestamp}] TCP消息接收錯誤: {ex.Message}");
            }
            finally
            {
                ConnectionStateChanged?.Invoke(this, false);
                _logger.Debug("TCP消息接收循環已結束");
            }
        }
public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            _logger.Info("开始释放TCP通信服务资源");
            _receiveCts?.Cancel();
            _sendLock?.Dispose();
            try
            {
                _stream?.Close();
                _stream?.Dispose();
            }
            catch { }
            finally { _stream = null; }
            try
            {
                _client?.Close();
                _client?.Dispose();
            }
            catch { }
            finally { _client = null; }
            try
            {
                _receiveCts?.Dispose();
            }
            catch { }
            finally { _receiveCts = null; }
            _logger.Info("TCP通信服务资源已释放");
            GC.SuppressFinalize(this);
        }
    }
}
