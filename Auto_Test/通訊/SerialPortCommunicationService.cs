using System;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Services;
namespace Auto_Test.通訊
{
    public class SerialPortCommunicationService : ICommunicationService
    {
        private readonly ILogger _logger;
        private SerialPort _serialPort;
        private bool _disposed;
        private bool _dataReceivedEventRegistered;
        public bool IsConnected => _serialPort?.IsOpen ?? false;
        public bool IsRunning => _serialPort?.IsOpen ?? false;
        public event EventHandler<string> MessageReceived;
        public event EventHandler<bool> ConnectionStateChanged;
        public SerialPortCommunicationService(ILogger logger)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _serialPort = new SerialPort();
        }
        public Task<bool> ConnectAsync(string address, int port, int timeoutMs = 5000)
        {
            throw new NotSupportedException("串口服務不支持 TCP 連接");
        }
        public async Task<bool> ConnectSerialAsync(string portName, int baudRate, CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SerialPortCommunicationService));
            await DisconnectAsync().ConfigureAwait(false);
            try
            {
                _logger.Info($"[SERIAL] 嘗試打開: {portName} @ {baudRate}");
                if (!IsPortAvailable(portName))
                {
                    _logger.Error($"[SERIAL] {portName} 不可用或不存在");
                    ConnectionStateChanged?.Invoke(this, false);
                    return false;
                }
                _serialPort.PortName = portName;
                _serialPort.BaudRate = baudRate;
                _serialPort.Parity = Parity.None;
                _serialPort.DataBits = 8;
                _serialPort.StopBits = StopBits.One;
                _serialPort.ReadTimeout = 5000;
                _serialPort.WriteTimeout = 5000;
                if (!_dataReceivedEventRegistered)
                {
                    _serialPort.DataReceived += OnDataReceived;
                    _dataReceivedEventRegistered = true;
                }
                cancellationToken.ThrowIfCancellationRequested();
                _serialPort.Open();
                ConnectionStateChanged?.Invoke(this, true);
                _logger.Info($"[SERIAL] 已打開: {portName} @ {baudRate}");
                return true;
            }
            catch (OperationCanceledException)
            {
                _logger.Warning($"串口連接被取消: {portName}");
                ConnectionStateChanged?.Invoke(this, false);
                return false;
            }
            catch (InvalidOperationException ex)
            {
                ConnectionStateChanged?.Invoke(this, false);
                _logger.Error($"串口打開失敗: {ex.Message}");
                return false;
            }
            catch (Exception ex)
            {
                ConnectionStateChanged?.Invoke(this, false);
                _logger.Error($"串口打開失敗: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }
        private bool IsPortAvailable(string portName)
        {
            try
            {
                var availablePorts = SerialPort.GetPortNames();
                bool exists = Array.Exists(availablePorts, p => p.Equals(portName, StringComparison.OrdinalIgnoreCase));
                if (!exists)
                {
                    _logger.Warning($"串口 {portName} 不在可用串口列表中");
                    _logger.Info($"可用串口: {string.Join(", ", availablePorts)}");
                }
                return exists;
            }
            catch (Exception ex)
            {
                _logger.Error($"檢查串口可用性時發生錯誤: {ex.GetType().Name} - {ex.Message}");
                return false;
            }
        }
        public Task<bool> ConnectTcpAsync(string address, int port, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("串口服務不支持 TCP 連接");
        }
        public Task DisconnectAsync()
        {
            if (_disposed) return Task.CompletedTask;
            try
            {
                if (_serialPort.IsOpen)
                {
                    _logger.Info($"正在關閉串口: {_serialPort.PortName}");
                    if (_dataReceivedEventRegistered)
                    {
                        _serialPort.DataReceived -= OnDataReceived;
                        _dataReceivedEventRegistered = false;
                    }
                    try
                    {
                        _serialPort.Close();
                        _logger.Info($"串口已關閉: {_serialPort.PortName}");
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"關閉串口時發生錯誤: {ex.GetType().Name} - {ex.Message}");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"斷開串口連接失敗: {ex.GetType().Name} - {ex.Message}");
            }
            finally
            {
                ConnectionStateChanged?.Invoke(this, false);
            }
            return Task.CompletedTask;
        }
        public void Disconnect()
        {
            DisconnectAsync().GetAwaiter().GetResult();
        }
        public Task SendAsync(string data)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SerialPortCommunicationService));
            if (!IsConnected) throw new InvalidOperationException("串口未連接");
            try
            {
                _serialPort.Write(data);
                _logger.Debug($"發送串口數據: {data}");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.Error($"發送串口數據失敗: {ex.Message}");
                throw;
            }
        }

        public Task SendByteAsync(byte[] data, int start, int length)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SerialPortCommunicationService));
            if (!IsConnected) throw new InvalidOperationException("串口未連接");
            try
            {
                _serialPort.Write(data, start, length);
                _logger.Debug($"發送串口數據: {data}");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.Error($"發送串口數據失敗: {ex.Message}");
                throw;
            }
        }

        public Task SendAsync(string data, CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SerialPortCommunicationService));
            if (!IsConnected) throw new InvalidOperationException("串口未連接");
            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                _serialPort.Write(data);
                _logger.Debug($"發送串口數據: {data}");
                return Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.Error($"發送串口數據失敗: {ex.Message}");
                throw;
            }
        }
        public async Task<string> ReceiveAsync(CancellationToken cancellationToken = default)
        {
            if (_disposed) throw new ObjectDisposedException(nameof(SerialPortCommunicationService));
            if (!IsConnected) throw new InvalidOperationException("串口未連接");
            return await Task.Run(() => _serialPort.ReadLine(), cancellationToken);
        }
        private void OnDataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            if (_disposed || _serialPort == null)
                return;
            try
            {
                if (!_serialPort.IsOpen)
                    return;
                int waitCount = 0;
                int lastBytesToRead = _serialPort.BytesToRead;
                while (waitCount < 25)
                {
                    Thread.Sleep(2);
                    int currentBytes = _serialPort.BytesToRead;
                    if (currentBytes == 0 || currentBytes == lastBytesToRead)
                        break;
                    lastBytesToRead = currentBytes;
                    waitCount++;
                }
                string data = _serialPort.ReadExisting();
                if (!string.IsNullOrEmpty(data))
                {
                    MessageReceived?.Invoke(this, data);
                }
            }
            catch (ObjectDisposedException)
            {
            }
            catch (Exception ex)
            {
                _logger.Error(string.Format("串口数据接收错误: {0}", ex.Message));
            }
        }
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            try
            {
                _logger.Info("正在釋放 SerialPortCommunicationService 資源");
                if (_serialPort != null)
                {
                    if (_serialPort.IsOpen)
                    {
                        try
                        {
                            if (_dataReceivedEventRegistered)
                            {
                                _serialPort.DataReceived -= OnDataReceived;
                                _dataReceivedEventRegistered = false;
                            }
                            _serialPort.Close();
                            _logger.Info($"串口已關閉: {_serialPort.PortName}");
                        }
                        catch (Exception ex)
                        {
                            _logger.Error($"關閉串口時發生錯誤: {ex.GetType().Name} - {ex.Message}");
                        }
                    }
                    _serialPort.Dispose();
                    _logger.Info("SerialPort 已釋放");
                }
            }
            catch (Exception ex)
            {
                _logger.Error($"釋放資源時發生錯誤: {ex.GetType().Name} - {ex.Message}");
            }
            finally
            {
                GC.SuppressFinalize(this);
            }
        }
    }
}
