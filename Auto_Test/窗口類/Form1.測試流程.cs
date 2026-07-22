using Auto_Test.基礎設施;
using Auto_Test.Requests.Test;
using Auto_Test.Services;
using Auto_Test.窗口類;
using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Auto_Test.窗口類
{

    public partial class Form1 : Form
    {
        private string nowlight = "無";
        private string AlertLight = "棕色";
        private async void 開始測試_Click(object sender, EventArgs e)
        {
            IntPtr iwp = winapi.FindWindow(null, "Next");
            if (iwp != IntPtr.Zero)
                winapi.SendMessage(iwp, winapi.WM_CLOSE, 0, 0);
            button2.Text = "故障".Gettext();
            await Task.Delay(200);
            if (Mylist.Count <= 0)
                return;
            cts?.Dispose();
            cts = new CancellationTokenSource();
            await 亮燈("綠",cts);
            await 指示燈("無",cts);
            開始測試.Enabled = false;
            Logger.Info("點擊開始測試".Gettext());
            _testStartTime = DateTime.Now;
          
            var request = new StartTestRequest
            {
                TestSteps = Mylist,
                CancellationTokenSource = cts,
                TestStartTime = _testStartTime,
                SerialNumber = GloabSN
            };
            var result = await Task.Run(() => _mediator.Send(request, cts.Token));
            this.TopMost = true;
            this.TopMost = false;
        }
        private async Task 指示燈(string 何種燈 = "綠",CancellationTokenSource cts = null)
        {
            if (何種燈 == "綠")
            {
                if (nowlight == "綠")
                    return;
                SaveFile sf = new SaveFile()
                {
                    bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 11 },
                    bt標題 = "開始測試",
                };
                nowlight = "綠";
 
                await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
            }
            else if (何種燈 == "紅")
            {
                if (nowlight == "紅")
                    return;

                SaveFile sf = new SaveFile()
                {
                    bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 10 },
                    bt標題 = "開始測試",
                };
                nowlight = "紅";
 
                await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
            }
            else
            {
                if (nowlight == "無")
                    return;

                if (nowlight == "綠")
                {
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = false, jdq繼電器序號 = 11 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
                else if (nowlight == "紅")
                {

                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = false, jdq繼電器序號 = 10 },
                        bt標題 = "開始測試",
                    };

 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
                nowlight = "無";
            }
        }
        private async Task 亮燈(string 何種燈 = "綠",CancellationTokenSource cts = null)
        {
            if (何種燈 == "綠")
            {
                if (AlertLight == "綠")
                    return;
                else if (AlertLight == "紅")
                {
                    AlertLight = "綠";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = false, jdq繼電器序號 = 12 },
                        bt標題 = "開始測試",
                    };
                   
               
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                    sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 13 },
                        bt標題 = "開始測試",
                    };
                   
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
                else if (AlertLight == "黃")
                {
                    AlertLight = "綠";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = false, jdq繼電器序號 = 12 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
                else
                {
                    AlertLight = "綠";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = false, jdq繼電器序號 = 12 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                    sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 13 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
            }
            else if (何種燈 == "紅")
            {
                if (AlertLight == "紅")
                    return;
                else if (AlertLight == "綠")
                {
                    AlertLight = "紅";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 12 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                    sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = false, jdq繼電器序號 = 13 },
                        bt標題 = "開始測試",
                    };
  
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
                else if (AlertLight == "黃")
                {
                    AlertLight = "紅";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 12 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
            }
            else if (何種燈 == "黃")
            {
                if (AlertLight == "黃")
                    return;
                else if (AlertLight == "綠")
                {
                    AlertLight = "黃";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 12 },
                        bt標題 = "開始測試",
                    };
 
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
                else if (AlertLight == "紅")
                {
                    AlertLight = "黃";
                    SaveFile sf = new SaveFile()
                    {
                        bz步驟信息 = new bzxx步驟信息() { bzlx步驟類型 = JobType.Relay_Action, fw復位標識 = false, 斷開繼電器 = true, jdq繼電器序號 = 13 },
                        bt標題 = "開始測試",
                    };
  
                    await hs函數調用.InvokeAsync(sf.bz步驟信息.bzlx步驟類型.ToString(), new object[] { sf, cts });
                }
            }
            AlertLight = 何種燈;
        }
        private async void 復位Click(object sender, EventArgs e)
        {
            if (oneceuse == true)
                return;
            oneceuse = true;
            cts.Cancel();
            await Task.Delay(500);
            var ob = await RunResetWithOrchestratorAsync(Mylist, cts.Token);
            ResultLabel.Text = ob.ToString();
            cts.Cancel();

            開始測試.Enabled = true;
            multiFunc?.ResetEdgeTrigger();
            EnsureRowVisible(DataGridView1, 0);
            if (DataGridView1.Rows.Count > 0)
                DataGridView1.Rows[0].Selected = true;
            oneceuse = false;
        }
        private void bj進度(object sender, string e)
        {
            this.ResultLabel.Text = e;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            // 創建節點保存類實例
            Auto_Test.輔助類.節點保存類 節點工具 = new Auto_Test.輔助類.節點保存類();
            // 將當前的測試步驟轉換為節點
            var 節點列表 = 節點工具.轉為節點(Mylist);
            // 打開節點編輯窗口
            節點編輯窗口 編輯器 = new 節點編輯窗口(Mylist, 節點列表, hWindowControl1.HalconID, hv_DataCodeHandle1);
            if (編輯器.ShowDialog() == DialogResult.OK)
            {
                // 获取保存的结果并更新Mylist
                if (編輯器.保存结果 != null && 編輯器.保存结果.Count > 0)
                {
                    Mylist = 編輯器.保存结果;
                    // 更新DataGridView显示
                    更新DataGridView();
                    Logger.Info("節點編輯完成，已保存 " + Mylist.Count + " 個步驟");
                    // 保存到文件
                    保存腳本_Click(null, null);
                }
                else
                {
                    Logger.Info("節點編輯完成");
                }
            }
        }
        private async void button2_Click(object sender, EventArgs e)
        {
            if (((Button)sender).Text == "故障".Gettext())
            {
                ((Button)sender).Text = "故障中".Gettext();
                await 亮燈("紅", cts);
            }
            else
            {
                ((Button)sender).Text = "故障".Gettext();
                await 亮燈("綠", cts);
            }
        }
        private async Task<string> RunResetWithOrchestratorAsync(ImmutableList<SaveFile> testSteps, CancellationToken cancellationToken = default)
        {
            var options = new TestOrchestrationOptions();
            //復位的步驟不可取消
            cancellationToken = new CancellationToken();
            return await _testOrchestrator.RunResetLoopAsync(testSteps, options, cancellationToken);
        }
        /// <summary>
        /// 重建 ffl方法类 和 DynamicFunctionInvoker 实例
        /// 在切换串口/重连后调用，确保引用最新的服务实例
        /// </summary>
        private void 重建函數調用實例(string Com1, string Com2)
        {
            // 1. 解绑旧事件（防止内存泄漏）
            if (hs函數調用 != null)
            {
                hs函數調用.jd報告進度 -= bj進度;
            }
            // 2. 释放旧实例（会解绑串口服务的事件）
            multiFunc?.Dispose();
            // 3. 从ServiceFactory获取最新的串口服务实例
            var latestSerialService = ServiceFactory.GetSerialPortService();
            var latestSerialService2 = ServiceFactory.GetSerialPortService2();
            multiFunc = new ffl方法類(latestSerialService, latestSerialService2);
            hs函數調用 = new DynamicFunctionInvoker(multiFunc);
            // 6. 重新绑定事件
            hs函數調用.jd報告進度 += bj進度;
            // 重新订阅 EdgeTriggerReceived 事件
            multiFunc.EdgeTriggerReceived += (sender, e) =>
            {
                if (開始測試.Enabled)
                {
                    if (開始測試.InvokeRequired)
                    {
                        開始測試.Invoke(new Action(() =>
                        {
                            if (開始測試.Enabled)
                            {
                                開始測試_Click(null, null);
                            }
                        }));
                    }
                    else
                    {
                        開始測試_Click(null, null);
                    }
                }
            };
            // 7. 更新ServiceFactory中的TestServices（重要！）
            ServiceFactory.InitializeTestServices(hs函數調用);
            _testOrchestrator = ServiceFactory.GetTestOrchestrator();
        }
    }
}
