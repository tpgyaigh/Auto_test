using System;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.通訊
{
    public interface ICommunicationService : IDisposable
    {
        bool IsConnected { get; }
        bool IsRunning { get; }
        event EventHandler<string> MessageReceived;
        event EventHandler<bool> ConnectionStateChanged;
        Task<bool> ConnectAsync(string address, int port, int timeoutMs = 5000);
        Task<bool> ConnectTcpAsync(string address, int port, CancellationToken cancellationToken = default);
        Task<bool> ConnectSerialAsync(string portName, int baudRate, CancellationToken cancellationToken = default);
        Task DisconnectAsync();
        void Disconnect();
        Task SendAsync(string data);
        Task SendByteAsync(byte[] data,int start,int length);
        Task<string> ReceiveAsync(CancellationToken cancellationToken = default);
    }
}
