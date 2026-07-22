using Auto_Test.Theme;
using Auto_Test.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Auto_Test.窗口類
{
    public class ZCK子窗口 : Form
    {
        public RichTextBox RTB文本框 { get; private set; }
        private Form1 主窗口;
        private const int WS_EX_APPWINDOW = 0x40000;

        public ZCK子窗口(Form1 主窗口引用)
        {
            this.主窗口 = 主窗口引用;
            this.Opacity = 0.98;
            // 初始化子窗口
            this.Text = "步驟內容";
            this.FormBorderStyle = FormBorderStyle.FixedToolWindow;
            this.ShowInTaskbar = false;
            this.StartPosition = FormStartPosition.Manual;
            this.Width = 300; // 固定宽度
            // 添加RichTextBox
            RTB文本框 = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                Font = ThemeConfig.Fonts.Primary,
                ScrollBars = RichTextBoxScrollBars.Vertical
            };
            this.Controls.Add(RTB文本框);
            // 设置初始文本
            RTB文本框.Text = "这是子窗口中的RichTextBox\n您可以在这里输入多行文本...";
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                // 添加WS_EX_APPWINDOW样式，使子窗口不在任务栏显示但能保持可见
                cp.ExStyle |= WS_EX_APPWINDOW;
                // 确保窗口不会被最小化
                cp.Style |= 0x20000; // WS_MINIMIZEBOX
                return cp;
            }
        }

        /// <summary>
        /// 添加纯文本到RichTextBox
        /// </summary>
        public void TJWB添加文本(string WB文本)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(TJWB添加文本), WB文本);
                return;
            }
            RTB文本框.Text = (WB文本 + Environment.NewLine);
            RTB文本框.ScrollToCaret();
        }

        /// <summary>
        /// 添加富文本到RichTextBox
        /// </summary>
        public void TJFW添加富文本(string FW富文本, string title)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string, string>(TJFW添加富文本), FW富文本, title);
                return;
            }
            RTB文本框.Text = title;
            RTB文本框.SelectedRtf = FW富文本;
            RTB文本框.ScrollToCaret();
        }

        /// <summary>
        /// 添加带格式的文本
        /// </summary>
        public void TJGS添加格式文本(string WB文本, Color YS颜色, Font ZT字体, bool HX换行 = true)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string, Color, Font, bool>(TJGS添加格式文本),
                           WB文本, YS颜色, ZT字体, HX换行);
                return;
            }
            RTB文本框.SelectionStart = RTB文本框.TextLength;
            RTB文本框.SelectionLength = 0;
            RTB文本框.SelectionColor = YS颜色;
            RTB文本框.SelectionFont = ZT字体;
            RTB文本框.AppendText(WB文本);
            if (HX换行)
            {
                RTB文本框.AppendText(Environment.NewLine);
            }
            RTB文本框.SelectionColor = RTB文本框.ForeColor;
            RTB文本框.SelectionFont = RTB文本框.Font;
            RTB文本框.ScrollToCaret();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // 隐藏而不是关闭
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
            }
            base.OnFormClosing(e);
        }
    }
}