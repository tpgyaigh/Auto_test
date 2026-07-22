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
        private void ZCKZ主窗口_Resize(object sender, EventArgs e)
        {
            if (子窗口 != null && !子窗口.IsDisposed)
            {
                switch (this.WindowState)
                {
                    case FormWindowState.Minimized:
                        // 主窗口最小化时隐藏子窗口
                        子窗口.Hide();
                        break;
                    case FormWindowState.Normal:
                    case FormWindowState.Maximized:
                        // 主窗口恢复时显示子窗口并更新位置
                        if (子窗口.Visible == false)
                        {
                            子窗口.Show();
                        }
                        GXWZ更新子窗口位置();
                        break;
                }
            }
        }
private void ZCKZ主窗口_位置改变(object sender, EventArgs e)
        {
            if (子窗口 != null && !子窗口.IsDisposed && 子窗口.Visible)
            {
                GXWZ更新子窗口位置();
            }
        }
private void GXWZ更新子窗口位置()
        {
            if (子窗口 == null || 子窗口.IsDisposed) return;
            // 设置子窗口位置（主窗口右侧）
            子窗口.Location = new System.Drawing.Point(
                this.Right,
                this.Top);
            // 设置子窗口高度与主窗口一致
            子窗口.Height = this.Height;
        }
private void Form1激活(object sender, EventArgs e)
        {
            GXWZ更新子窗口位置();
            try
            {
                if (子窗口 != null)
                    if (子窗口.Visible == true)
                    {
                        winapi.ShowWindow(子窗口.Handle, 1);
                    }
            }
            catch { }
        }
    }
}
