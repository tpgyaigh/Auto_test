using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;
namespace TestAllServer
{
    public partial class Form1 : Form
    {
        private TcpListener tcpListener;
        private Thread listenerThread;
        private bool isServerRunning = false;
        private List<TcpClient> connectedClients = new List<TcpClient>();
        /// <summary>心跳計時器 — 每秒發送 0 給所有已連接客戶端</summary>
        private System.Windows.Forms.Timer _heartbeatTimer;
        // 控件声明
        private System.Windows.Forms.GroupBox groupBoxServer;
        private System.Windows.Forms.Button btnStopServer;
        private System.Windows.Forms.Button btnStartServer;
        private System.Windows.Forms.TextBox txtPort;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtServerIP;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxCommands;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ListBox lstCommands;
        private System.Windows.Forms.GroupBox groupBoxMessages;
        private System.Windows.Forms.TextBox txtMessages;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel lblStatus;
        // 预定义命令列表
        private List<string> predefinedCommands = new List<string>
        {
            "0",
            "1",
            "2",
            "3",
            "9",
        };
        public Form1()
        {
            InitializeComponent();
            InitializeCommandsList();
        }
        private void InitializeCommandsList()
        {
            lstCommands.DataSource = predefinedCommands;
        }
        private void btnStartServer_Click(object sender, EventArgs e)
        {
            StartServer();
        }
        private void btnStopServer_Click(object sender, EventArgs e)
        {
            StopServer();
        }
        private void btnSend_Click(object sender, EventArgs e)
        {
            SendSelectedCommand();
        }
        private void StartServer()
        {
            try
            {
                if (isServerRunning)
                {
                    AppendMessage("服務器已經在運行中");
                    return;
                }
                string ipAddress = txtServerIP.Text.Trim();
                if (!int.TryParse(txtPort.Text, out int port) || port < 1 || port > 65535)
                {
                    AppendMessage("端口號無效，請輸入1-65535之間的數字");
                    return;
                }
                IPAddress serverIP;
                if (ipAddress.ToLower() == "localhost")
                    serverIP = IPAddress.Loopback;
                else if (!IPAddress.TryParse(ipAddress, out serverIP))
                {
                    AppendMessage("IP地址格式無效");
                    return;
                }
                tcpListener = new TcpListener(serverIP, port);
                tcpListener.Start();
                isServerRunning = true;
                listenerThread = new Thread(new ThreadStart(ListenForClients));
                listenerThread.IsBackground = true;
                listenerThread.Name = "ServerListenerThread";
                listenerThread.Start();
                UpdateUIForServerRunning(true);
                AppendMessage($"服務器已啟動在 {serverIP}:{port}");
                // 啟動心跳計時器（每秒）
                _heartbeatTimer = new System.Windows.Forms.Timer();
                _heartbeatTimer.Interval = 1000;
                _heartbeatTimer.Tick += HeartbeatTimer_Tick;
                _heartbeatTimer.Start();
                AppendMessage("心跳計時器已啟動（每秒發送 0）");
            }
            catch (SocketException ex)
            {
                AppendMessage($"啟動服務器失敗 (Socket錯誤): {ex.Message}");
                isServerRunning = false;
            }
            catch (Exception ex)
            {
                AppendMessage($"啟動服務器失敗: {ex.GetType().Name} - {ex.Message}");
                isServerRunning = false;
            }
        }
        private void StopServer()
        {
            try
            {
                if (!isServerRunning)
                {
                    AppendMessage("服務器未運行");
                    return;
                }
                isServerRunning = false;
                // 先停止監聽器，這會中斷阻塞的AcceptTcpClient調用
                try
                {
                    if (tcpListener != null)
                    {
                        tcpListener.Stop();
                        AppendMessage("監聽器已停止");
                    }
                }
                catch (Exception ex)
                {
                    AppendMessage($"停止監聽器時出錯: {ex.GetType().Name} - {ex.Message}");
                }
                // 斷開所有客戶端連接
                lock (connectedClients)
                {
                    foreach (var client in connectedClients.ToList())
                    {
                        try
                        {
                            if (client != null && client.Connected)
                            {
                                client.GetStream()?.Close();
                                client.Close();
                            }
                        }
                        catch (Exception ex)
                        {
                            AppendMessage($"關閉客戶端連接時出錯: {ex.GetType().Name} - {ex.Message}");
                        }
                    }
                    connectedClients.Clear();
                    AppendMessage($"已斷開所有客戶端連接");
                }
                // 等待監聽線程結束
                if (listenerThread != null && listenerThread.IsAlive)
                {
                    if (!listenerThread.Join(2000))
                    {
                        AppendMessage("監聽線程未正常結束，但已安全停止");
                    }
                }
                UpdateUIForServerRunning(false);
                AppendMessage("服務器已停止");
                // 停止心跳計時器
                if (_heartbeatTimer != null)
                {
                    _heartbeatTimer.Stop();
                    _heartbeatTimer.Dispose();
                    _heartbeatTimer = null;
                    AppendMessage("心跳計時器已停止");
                }
            }
            catch (Exception ex)
            {
                AppendMessage($"停止服務器失敗: {ex.GetType().Name} - {ex.Message}");
            }
        }
        private void ListenForClients()
        {
            try
            {
                while (isServerRunning)
                {
                    try
                    {
                        // 使用阻塞式AcceptTcpClient，這是最可靠的方法
                        TcpClient client = tcpListener.AcceptTcpClient();
                        if (!isServerRunning)
                        {
                            client.Close();
                            break;
                        }
                        // 在新線程中處理客戶端
                        Thread clientThread = new Thread(new ParameterizedThreadStart(HandleClientComm));
                        clientThread.IsBackground = true;
                        clientThread.Start(client);
                        lock (connectedClients)
                        {
                            connectedClients.Add(client);
                        }
                        AppendMessage($"客戶端連接: {client.Client.RemoteEndPoint}");
                    }
                    catch (SocketException ex) when (ex.SocketErrorCode == SocketError.Interrupted)
                    {
                        // 監聽器被停止時的正常退出
                        break;
                    }
                    catch (ObjectDisposedException)
                    {
                        // 監聽器被釋放時的正常退出
                        break;
                    }
                    catch (InvalidOperationException)
                    {
                        // 監聽器已停止時的正常退出
                        break;
                    }
                    catch (Exception ex)
                    {
                        if (isServerRunning)
                        {
                            AppendMessage($"接受客戶端連接時出錯: {ex.GetType().Name} - {ex.Message}");
                            // 繼續監聽，不退出
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                AppendMessage($"監聽線程發生嚴重錯誤: {ex.GetType().Name} - {ex.Message}");
            }
            finally
            {
                AppendMessage("監聽線程已退出");
            }
        }
        private void HandleClientComm(object clientObj)
        {
            TcpClient tcpClient = (TcpClient)clientObj;
            NetworkStream clientStream = null;
            byte[] message = new byte[4096];
            int bytesRead;
            try
            {
                clientStream = tcpClient.GetStream();
                while (isServerRunning && tcpClient.Connected)
                {
                    try
                    {
                        bytesRead = clientStream.Read(message, 0, 4096);
                        if (bytesRead == 0)
                        {
                            AppendMessage($"客戶端正常斷開: {tcpClient.Client.RemoteEndPoint}");
                            break;
                        }
                        string receivedMessage = Encoding.UTF8.GetString(message, 0, bytesRead);
                        AppendMessage($"收到消息: {receivedMessage}");
                        // 自動回覆（可選）
                        //string response = $"服務器收到: {receivedMessage}";
                        //byte[] responseData = Encoding.UTF8.GetBytes(response);
                        //clientStream.Write(responseData, 0, responseData.Length);
                        //clientStream.Flush();
                    }
                    catch (System.IO.IOException ioEx)
                    {
                        AppendMessage($"客戶端連接中斷: {ioEx.Message}");
                        break;
                    }
                    catch (SocketException sockEx)
                    {
                        AppendMessage($"Socket錯誤: {sockEx.Message}");
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                AppendMessage($"處理客戶端通信時出錯: {ex.GetType().Name} - {ex.Message}");
            }
            finally
            {
                try
                {
                    lock (connectedClients)
                    {
                        if (connectedClients.Contains(tcpClient))
                        {
                            connectedClients.Remove(tcpClient);
                        }
                    }
                    if (clientStream != null)
                    {
                        clientStream.Close();
                    }
                    if (tcpClient != null)
                    {
                        tcpClient.Close();
                    }
                    AppendMessage($"客戶端已斷開: {tcpClient.Client.RemoteEndPoint }");
                }
                catch (Exception ex)
                {
                    AppendMessage($"清理客戶端資源時出錯: {ex.Message}");
                }
            }
        }
        /// <summary>
        /// 心跳計時器 — 每秒發送 0 到所有已連接客戶端
        /// </summary>
        private void HeartbeatTimer_Tick(object sender, EventArgs e)
        {
            if (!isServerRunning) return;
            lock (connectedClients)
            {
                if (connectedClients.Count == 0) return;
                byte[] data = Encoding.UTF8.GetBytes("0");
                foreach (var client in connectedClients)
                {
                    try
                    {
                        if (client.Connected)
                        {
                            NetworkStream stream = client.GetStream();
                            stream.Write(data, 0, data.Length);
                            stream.Flush();
                        }
                    }
                    catch
                    {
                        // 某個客戶端斷開不影響其他客戶端
                    }
                }
            }
        }
        private void SendSelectedCommand()
        {
            if (lstCommands.SelectedItem == null)
            {
                AppendMessage("请先选择一个命令");
                return;
            }
            if (!isServerRunning)
            {
                AppendMessage("服务器未运行，无法发送命令");
                return;
            }
            string command = lstCommands.SelectedItem.ToString();
            lock (connectedClients)
            {
                if (connectedClients.Count == 0)
                {
                    AppendMessage("没有连接的客户端");
                    return;
                }
                foreach (var client in connectedClients)
                {
                    try
                    {
                        if (client.Connected)
                        {
                            NetworkStream stream = client.GetStream();
                            byte[] data = Encoding.UTF8.GetBytes(command);
                            stream.Write(data, 0, data.Length);
                            stream.Flush();
                            AppendMessage($"发送命令到客户端: {command}");
                        }
                    }
                    catch (Exception ex)
                    {
                        AppendMessage($"发送命令失败: {ex.Message}");
                    }
                }
            }
        }
        private void AppendMessage(string message)
        {
            if (txtMessages.InvokeRequired)
            {
                txtMessages.Invoke(new Action<string>(AppendMessage), message);
                return;
            }
            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            txtMessages.AppendText($"[{timestamp}] {message}\r\n");
            txtMessages.ScrollToCaret();
        }
        private void UpdateUIForServerRunning(bool running)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<bool>(UpdateUIForServerRunning), running);
                return;
            }
            btnStartServer.Enabled = !running;
            btnStopServer.Enabled = running;
            txtServerIP.Enabled = !running;
            txtPort.Enabled = !running;
            lblStatus.Text = running ? $"服务器运行中 - {txtServerIP.Text}:{txtPort.Text}" : "服务器未启动";
        }
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            StopServer();
            base.OnFormClosing(e);
        }
    }
}
