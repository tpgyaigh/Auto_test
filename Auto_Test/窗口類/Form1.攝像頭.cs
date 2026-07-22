using Auto_Test;
using Auto_Test.基礎設施;
using Auto_Test.Requests.Test;
using Auto_Test.Services;
using Auto_Test.窗口類;
using Auto_Test.輔助類;
using HalconDotNet;
using MediatR;
using Microsoft.VisualBasic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Forms;
using static Auto_Test.基礎設施.winapi;
namespace Auto_Test.窗口類
{
    public partial class Form1 : Form
    {
        private void 刷新攝像頭_Click(object sender, EventArgs e)
        {
            try
            {
                HTuple hv_Information, hv_ValueList;
                攝像頭combobox.Items.Clear();
                HOperatorSet.InfoFramegrabber("DirectShow", "device", out hv_Information, out hv_ValueList);
                if (hv_ValueList.Length > 0)
                {
                    for (int i = 0; i < hv_ValueList.Length; i++)
                        攝像頭combobox.Items.Add(hv_ValueList[i].S);
                    攝像頭combobox.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                Logger.Error($"刷新攝像頭失敗: {ex.Message}");
                WriteStartupLog($"刷新攝像頭失敗: {ex.Message}");
            }
        }
private async void 打開攝像頭_ClickAsync(object sender, EventArgs e)
        {
            this.打開攝像頭.Visible = false;
            try
            {
                using (SaveFile SF = new SaveFile() { sxt攝像頭 = 攝像頭combobox.Text, WindowID = hWindowControl1.HalconID, hv_handle = hv_DataCodeHandle1, 重量警戒值 = 1, bz步驟信息 = new bzxx步驟信息 { bzlx步驟類型 = JobType.OpenCameraforScanning } })
                {
                    cts?.Dispose();
                    cts = new CancellationTokenSource();
                    var q = await hs函數調用.InvokeAsync(SF.bz步驟信息.bzlx步驟類型.ToString(), new object[] { SF, cts });
                    ResultLabel.Text = q.ToString();
                }
            }
            catch { }
            await Task.Delay(500);
            this.打開攝像頭.Visible = true;
        }
    }
}
