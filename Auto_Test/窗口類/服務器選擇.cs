using Auto_Test.基礎設施;
using Auto_Test.Services;
using Auto_Test.輔助工具;

using System;
using System.Windows.Forms;
using Auto_Test.Configuration;
namespace Auto_Test.窗口類
{
    public partial class 服務器選擇 : Form
    {
        public 服務器選擇(string ip, int port)
        {
            InitializeComponent();
            SystemLanguage.Instance.Init每個控件(this);
            this.Text = "服務器選擇".Gettext();
            IPbox.Text = ip;
            Portbox.Text = port.ToString();
        }
        private void save_Click(object sender, EventArgs e)
        {
            Program.GlobeSetting.服務器端口 = Portbox.Text.toint() > 0 ? Portbox.Text.toint() : 12345;
            ConfigManager.SaveConfig(Program.GlobeSetting);
            Program.GlobeSetting.服務器IP = (IPbox.Text.IsnullorEmpty()) ? "127.0.0.1" : IPbox.Text;
            ConfigManager.SaveConfig(Program.GlobeSetting);
            this.Close();
        }
        private void cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
