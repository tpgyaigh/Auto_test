using Auto_Test.基礎設施;
using Auto_Test.Configuration;
using Auto_Test.輔助工具;
using Auto_Test.Requests.Test;
using Auto_Test.Services;
using Auto_Test.通訊;
using Auto_Test.窗口類;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MessageBox = System.Windows.Forms.MessageBox;
namespace Auto_Test.窗口類
{
    public partial class Form1 : Form
    {
        private async void 初始化串口(string comport)
        {
            try
            {
                if (!string.IsNullOrEmpty(comport))
                {
                    WriteStartupLog($"初始化串口: {comport}");
                    if (await _serialPortService.ConnectSerialAsync(comport, 115200))
                    {
                        WriteStartupLog($"串口服務連接成功: {comport}");
                        WriteStartupLog("串口初始化完成");
                    }
                    else
                    {
                        WriteStartupLog($"串口服務連接失敗: {comport}");
                        ResultLabel.Text = $"串口連接失敗: {comport}".Gettext();
                    }
                }
                else
                {
                    WriteStartupLog("串口名稱為空，跳過初始化");
                }
            }
            catch (Exception sd)
            {
                WriteStartupLog($"初始化串口發生異常: {sd.GetType().Name} - {sd.Message}");
                ResultLabel.Text = sd.Message;
                MessageBox.Show("連接串口失敗:".Gettext() + comport);
            }
        }
        private async void 初始化串口2(string comport)
        {
            try
            {
                if (!string.IsNullOrEmpty(comport))
                {
                    WriteStartupLog($"初始化串口2: {comport}");
                    if (await _serialPortService2.ConnectSerialAsync(comport, 9600))
                    {
                        WriteStartupLog($"串口服務2連接成功: {comport}");
                        WriteStartupLog("串口2初始化完成");
                    }
                    else
                    {
                        WriteStartupLog($"串口服務2連接失敗: {comport}");
                        ResultLabel.Text = $"串口2連接失敗: {comport}".Gettext();
                    }
                }
                else
                {
                    WriteStartupLog("串口2名稱為空，跳過初始化");
                }
            }
            catch (Exception sd)
            {
                WriteStartupLog($"初始化串口2發生異常: {sd.GetType().Name} - {sd.Message}");
                ResultLabel.Text = sd.Message;
                MessageBox.Show("連接串口2失敗:".Gettext() + comport);
            }
        }
        /// <summary>
        /// 切換串口 - 創建全新實例後重連，避免舊實例狀態殘留
        /// </summary>
        private async void ck串口Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem tm = sender as ToolStripMenuItem;
                UniversalMenuBuilder.SetMESelected(tm);
                Program.GlobeSetting.通訊Port = tm.Text;
                ConfigManager.SaveConfig(Program.GlobeSetting);
                WriteStartupLog($"切換串口到: {tm.Text}");
                // 創建全新串口服務實例（舊實例會被 Dispose）
                _serialPortService = ServiceFactory.RecreateSerialPortService();
                if (await _serialPortService.ConnectSerialAsync(tm.Text, 115200))
                {
                    WriteStartupLog($"串口打開成功: {tm.Text}");
                    重建函數調用實例(tm.Text, null);
                    ResultLabel.Text = tm.Text + "連接成功".Gettext();
                    WriteStartupLog($"串口連接成功: {tm.Text}");
                }
                else
                {
                    WriteStartupLog($"串口打開失敗: {tm.Text}");
                    ResultLabel.Text = tm.Text + "連接失敗".Gettext();
                }
                Logger.Info("連接串口".Gettext() + tm.Text);
            }
            catch (Exception ex)
            {
                WriteStartupLog($"切換串口發生異常: {ex.GetType().Name} - {ex.Message}");
                ResultLabel.Text = "連接串口".Gettext() + ex.Message;
                Logger.Info("連接串口".Gettext() + "失敗!");
            }
        }
        /// <summary>
        /// 切換串口2 - 創建全新實例後重連
        /// </summary>
        private async void ck串口2Click(object sender, EventArgs e)
        {
            try
            {
                ToolStripMenuItem tm = sender as ToolStripMenuItem;
                UniversalMenuBuilder.SetMESelected(tm);
                Program.GlobeSetting.稱重Port = tm.Text;
                ConfigManager.SaveConfig(Program.GlobeSetting);
                WriteStartupLog($"切換串口2到: {tm.Text}");
                // 創建全新串口2服務實例
                _serialPortService2 = ServiceFactory.RecreateSerialPortService2();
                if (await _serialPortService2.ConnectSerialAsync(tm.Text, 9600))
                {
                    WriteStartupLog($"串口2打開成功: {tm.Text}");
                    重建函數調用實例(null, tm.Text);
                    ResultLabel.Text = tm.Text + "(串口2)連接成功".Gettext();
                    WriteStartupLog($"串口2連接成功: {tm.Text}");
                }
                else
                {
                    WriteStartupLog($"串口2打開失敗: {tm.Text}");
                    ResultLabel.Text = tm.Text + "(串口2)連接失敗".Gettext();
                }
                Logger.Info("連接串口2".Gettext() + tm.Text);
            }
            catch (Exception ex)
            {
                WriteStartupLog($"切換串口2發生異常: {ex.GetType().Name} - {ex.Message}");
                ResultLabel.Text = "連接串口2".Gettext() + ex.Message;
                Logger.Info("連接串口2".Gettext() + "失敗!");
            }
        }
        /// <summary>
        /// TCP 連接狀態變更通知
        /// </summary>
        private void Client_ConnectionStateChanged(object sender, bool e)
        {
            if (e)
            {
                Logger.Info("連接成功!".Gettext());
                this.BeginInvoke((MethodInvoker)delegate
                {
                    ResultLabel.Text = "連接服務器成功!".Gettext();
                });
            }
            else
            {
                Logger.Warn("斷開連接!".Gettext());
                this.BeginInvoke((MethodInvoker)delegate
                {
                    ResultLabel.Text = "與服務器斷開!".Gettext();
                });
            }
        }
        private void Client_DataReceived(object sender, string e)
        {
            string trimmed = e.Trim();
            // 心跳直接回覆，不記錄不進隊列
            if (trimmed == 光箱協議.心跳)
            {
                _ = _tcpService.SendAsync(光箱協議.心跳回應);
                return;
            }
            Logger.Info($"[SERVER] 收到信息: {trimmed}");
            通訊日誌.記錄接收(trimmed);
            // 初始化直接回覆，不進隊列
            if (trimmed == 光箱協議.初始化)
            {
                通訊日誌.記錄發送(光箱協議.初始化完成);
                _ = _tcpService.SendAsync(光箱協議.初始化完成);
                return;
            }
            _tcpMessageQueue.Add(trimmed);
        }
        /// <summary>
        /// TCP 消息隊列處理 — 新協議逐條處理
        /// 支援指令：9(初始化), 1(確認可否檢測), 2(開始檢測), 3(讀取結果), 0(心跳)
        /// </summary>
        private async Task 處理Tcp消息队列Async(CancellationToken cancellationToken)
        {
            try
            {
                foreach (var message in _tcpMessageQueue.GetConsumingEnumerable(cancellationToken))
                {
                    await 處理Tcp消息Async(message, cancellationToken);
                }
            }
            catch (OperationCanceledException)
            {
            }
            catch (Exception ex)
            {
                Logger.Error($"處理Tcp消息队列時發生異常: {ex.Message}");
            }
        }
        /// <summary>
        /// 根據新協議處理單條 TCP 消息
        /// </summary>
        private async Task 處理Tcp消息Async(string command, CancellationToken cancellationToken)
        {
            try
            {
                // 忽略無效指令
                if (!光箱協議.是否有效指令(command))
                {
                    Logger.Warn($"[SERVER] 收到未知指令: {command}");
                    通訊日誌.錯誤報警日誌($"未知指令: {command}");
                    return;
                }
                switch (command)
                {
                    // 0(心跳) 和 9(初始化) 已在 Client_DataReceived 中直接處理

                    // ==================== 1 — 確認可否檢測 ====================
                    case 光箱協議.確認可檢測:
                        Logger.Info("[SERVER] 收到確認可檢測指令 1");
                        if (_isTestRunning)
                        {
                            通訊日誌.記錄發送(光箱協議.不可檢測);
                            _ = _tcpService.SendAsync(光箱協議.不可檢測);
                            Logger.Info("[SERVER] 檢測中，發送 11（不可檢測）");
                        }
                        else
                        {
                            通訊日誌.記錄發送(光箱協議.可檢測);
                            _ = _tcpService.SendAsync(光箱協議.可檢測);
                            Logger.Info("[SERVER] 空閒中，發送 1（可檢測）");
                        }
                        break;

                    // ==================== 2 — 開始檢測 ====================
                    case 光箱協議.開始檢測:
                        Logger.Info("[SERVER] 收到開始檢測指令 2");
                        if (_isTestRunning)
                        {
                            通訊日誌.記錄發送(光箱協議.檢測啟動失敗);
                            _ = _tcpService.SendAsync(光箱協議.檢測啟動失敗);
                            Logger.Info("[SERVER] 檢測已進行中，發送 22");
                            break;
                        }
                        // 開始執行測試
                        _isTestRunning = true;
                        _hasCompletedResult = false;
                        cts?.Dispose();
                        cts = new CancellationTokenSource();
                        Logger.Info("[SERVER] 開始執行測試");
                        _testStartTime = DateTime.Now;
                        IntPtr iwp = winapi.FindWindow(null, "Next");
                        if (iwp != IntPtr.Zero)
                            winapi.SendMessage(iwp, winapi.WM_CLOSE, 0, 0);
                        // 先回應 2（檢測已開始），再執行測試
                        通訊日誌.記錄發送(光箱協議.檢測已開始);
                        _ = _tcpService.SendAsync(光箱協議.檢測已開始);
                        Logger.Info("[SERVER] 發送 2（檢測已開始）");
                        // 執行測試
                        var newRequest = new StartTestRequest
                        {
                            TestSteps = Mylist,
                            CancellationTokenSource = cts,
                            TestStartTime = _testStartTime,
                            SerialNumber = GloabSN
                        };
                        var result = await _mediator.Send(newRequest, cts.Token);
                        string strresult = result.IsSuccess ? "OK" : "NG";
                        if (!result.IsSuccess && result.Message.Contains(TestResultStrings.Break))
                        {
                            strresult = "NG";
                        }
                        Logger.Info($"[TEST] Round completed | Result: {strresult}");
                        cts.Cancel();
                        _isTestRunning = false;
                        // 儲存檢測結果，供後續「3 讀取結果」使用
                        _lastTestResult = strresult;
                        _lastTestSN = GloabSN;
                        _hasCompletedResult = true;
                        // 檢測完成，自動推送結果給運控（格式: OK,SNxxx 或 NG,SNxxx）
                        string resultPayload = 光箱協議.格式化結果(_lastTestResult, _lastTestSN);
                        通訊日誌.記錄發送(resultPayload);
                        _ = _tcpService.SendAsync(resultPayload);
                        Logger.Info($"[SERVER] 檢測完成，自動發送結果: {resultPayload}");
                        break;

                    // ==================== 3 — 讀取檢測結果 ====================
                    case 光箱協議.讀取結果:
                        Logger.Info("[SERVER] 收到讀取結果指令 3");
                        if (_hasCompletedResult && !string.IsNullOrEmpty(_lastTestResult))
                        {
                            string resultData = 光箱協議.格式化結果(_lastTestResult, _lastTestSN);
                            通訊日誌.記錄發送(resultData);
                            _ = _tcpService.SendAsync(resultData);
                            Logger.Info($"[SERVER] 發送檢測結果: {resultData}");
                            // 結果被讀取後清除標記，下次再查返回 33
                            _hasCompletedResult = false;
                        }
                        else
                        {
                            通訊日誌.記錄發送(光箱協議.未檢測完成);
                            _ = _tcpService.SendAsync(光箱協議.未檢測完成);
                            Logger.Info("[SERVER] 無已完成結果，發送 33");
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"處理Tcp消息時發生異常: {ex.Message}");
            }
        }
        /// <summary>
        /// TCP 重連 - 創建全新實例並重新綁定事件
        /// </summary>
        private async Task<bool> 重連Tcp服務Async()
        {
            string ip = Program.GlobeSetting.服務器IP;
            int port = Program.GlobeSetting.服務器端口;
            // 取消舊事件綁定
            _tcpService.MessageReceived -= Client_DataReceived;
            _tcpService.ConnectionStateChanged -= Client_ConnectionStateChanged;
            // 創建全新 TCP 服務實例
            _tcpService = ServiceFactory.RecreateTcpService();
            // 重新綁定事件
            _tcpService.MessageReceived += Client_DataReceived;
            _tcpService.ConnectionStateChanged += Client_ConnectionStateChanged;
            Logger.Info($"[SERVER] Reconnecting to {ip}:{port}");
            return await _tcpService.ConnectTcpAsync(ip, port);
        }
    }
}
