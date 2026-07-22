using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.Services;
using Auto_Test.Theme;
namespace Auto_Test.窗口類
{
    public class 通訊日誌
    {
        private static readonly string 日誌目錄 = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Logs");
        private static readonly HashSet<string> 過濾指令 = new HashSet<string> { "0" };

        private static string 當天日誌路徑 => Path.Combine(日誌目錄, "app.log");
        static 通訊日誌()
        {
            if (!Directory.Exists(日誌目錄))
                Directory.CreateDirectory(日誌目錄);
        }
        public static void 錯誤報警日誌(string 數據)
        {
            寫入appLog($"[TCP] [錯誤] {數據}");
        }
        public static void 記錄接收(string 數據)
        {
            if (!過濾指令.Contains(數據.Trim()))
                寫入appLog($"[TCP-收] {數據}");
        }
        public static void 記錄發送(string 數據)
        {
            if (!過濾指令.Contains(數據.Trim()))
                寫入appLog($"[TCP-發] {數據}");
        }
        private static void 寫入appLog(string 內容)
        {
            try
            {
                string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                string logLine = $"[{timestamp}] {內容}\n";
                using (StreamWriter sw = new StreamWriter(當天日誌路徑, true, System.Text.Encoding.UTF8))
                {
                    sw.Write(logLine);
                }
            }
            catch { }
        }
        public static string 獲取日誌內容()
        {
            try
            {
                string path = 當天日誌路徑;
                if (!File.Exists(path))
                    return "日誌文件不存在";
                var lines = File.ReadAllLines(path, System.Text.Encoding.UTF8);
                var tcpLines = new List<string>();
                foreach (var line in lines)
                {
                    if (line.Contains("[TCP-收]") || line.Contains("[TCP-發]") || line.Contains("[TCP] [錯誤]"))
                        tcpLines.Add(line);
                }
                return string.Join("\n", tcpLines);
            }
            catch (Exception ex)
            {
                return $"讀取日誌失敗: {ex.Message}";
            }
        }
        public static void 清空日誌()
        {
            try
            {
                string path = 當天日誌路徑;
                if (!File.Exists(path)) return;
                var lines = File.ReadAllLines(path, System.Text.Encoding.UTF8);
                var kept = new List<string>();
                foreach (var line in lines)
                {
                    if (!line.Contains("[TCP-收]") && !line.Contains("[TCP-發]") && !line.Contains("[TCP] [錯誤]"))
                        kept.Add(line);
                }
                File.WriteAllLines(path, kept, System.Text.Encoding.UTF8);
            }
            catch { }
        }
    }
    public class 通訊日誌窗口 : Form
    {
        private RichTextBox rtxt日誌;
        private Button btn刷新;
        private Button btn清空;
        public 通訊日誌窗口()
        {
            InitializeComponent();
            this.Text = "通訊日誌".Gettext();
            this.Size = new System.Drawing.Size(800, 600);
            this.StartPosition = FormStartPosition.CenterScreen;
            rtxt日誌 = new RichTextBox
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                Font = ThemeConfig.Fonts.Log,
                WordWrap = false
            };
            btn刷新 = new Button
            {
                Text = "刷新".Gettext(),
                Dock = DockStyle.Top,
                Height = 30
            };
            btn刷新.Click += Btn刷新_Click;
            btn清空 = new Button
            {
                Text = "清空".Gettext(),
                Dock = DockStyle.Top,
                Height = 30
            };
            btn清空.Click += Btn清空_Click;
            Panel panel = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 70
            };
            panel.Controls.Add(btn刷新);
            panel.Controls.Add(btn清空);
            this.Controls.Add(rtxt日誌);
            this.Controls.Add(panel);
            刷新日誌();
        }
        private void Btn刷新_Click(object sender, EventArgs e)
        {
            刷新日誌();
        }
        private void Btn清空_Click(object sender, EventArgs e)
        {
            通訊日誌.清空日誌();
            刷新日誌();
        }
        private void 刷新日誌()
        {
            this.Text = "通訊日誌".Gettext();
            rtxt日誌.Text = 通訊日誌.獲取日誌內容();
            rtxt日誌.SelectionStart = rtxt日誌.Text.Length;
            rtxt日誌.ScrollToCaret();
        }
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // 通訊日誌窗口
            // 
            this.ClientSize = new System.Drawing.Size(800, 600);
            this.Name = "通訊日誌窗口";
            this.Text = "通訊日誌".Gettext();
            this.ResumeLayout(false);
        }
    }
}