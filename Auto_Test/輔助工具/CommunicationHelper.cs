using System;
using System.Threading;
namespace Auto_Test.輔助工具
{
    public class SerialResponseResult
    {
        public bool Signaled { get; set; }
        public string Data { get; set; }
    }
    public class CommunicationHelper : IDisposable
    {
        private ManualResetEvent _currentWaitHandle = new ManualResetEvent(false);
        private readonly object _waitHandleLock = new object();
        private bool _disposed = false;
        public volatile bool ResponseReceived = false;
        public volatile string ReceivedData = null;
        
        public void PrepareForWait(string defaultReceivedData = null)
        {
            lock (_waitHandleLock)
            {
                ReceivedData = defaultReceivedData;
                ResponseReceived = false;
                _currentWaitHandle.Reset();
            }
        }

        public SerialResponseResult WaitForResponse(int timeoutMs, string defaultReceivedData = null)
        {
            ReceivedData = defaultReceivedData;
            try
            {
                bool signaled = _currentWaitHandle.WaitOne(timeoutMs);
                return new SerialResponseResult
                {
                    Signaled = signaled,
                    Data = ReceivedData
                };
            }
            finally
            {
                lock (_waitHandleLock)
                {
                }
            }
        }
        public void SignalReceived()
        {
            ManualResetEvent waitHandle;
            lock (_waitHandleLock)
            {
                waitHandle = _currentWaitHandle;
            }
            if (waitHandle != null)
            {
                try
                {
                    waitHandle.Set();
                }
                catch (ObjectDisposedException)
                {
                }
            }
        }
        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;
            lock (_waitHandleLock)
            {
                _currentWaitHandle?.Set();
                _currentWaitHandle?.Dispose();
                _currentWaitHandle = null;
            }
        }
    }
}
