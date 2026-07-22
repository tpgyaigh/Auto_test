using Auto_Test.基礎設施;
using Auto_Test.Configuration;
using Auto_Test.輔助工具;
using Auto_Test.Services;
using Auto_Test.窗口類;
using Microsoft.VisualBasic;
using System;
using System.IO.Ports;
using System.Linq;
using System.Windows;
using System.Windows.Forms;
using MessageBox = System.Windows.MessageBox;
namespace Auto_Test.窗口類
{
    public partial class Form1 : Form
    {
        private void 初始化菜單(MenuStrip ms)
        {
            UniversalMenuBuilder.CreateMenu(ms.Items, new string[] { "菜單" }, MenuClick);
            tabControl1.TabPages.Remove(tabPage2);
            string jiaoben脚本名称 = ConfigurationJiaoben.GetJiaoben脚本名称();
            string sqm授权码 = ConfigurationJiaoben.GetJiaoben辨识码();
            try
            {
                if (!string.IsNullOrEmpty(jiaoben脚本名称))
                {
                    if (!System.IO.File.Exists(jiaoben脚本名称))
                    {
                        MessageBox.Show(jiaoben脚本名称 + "   不存在;".Gettext());
                        Environment.Exit(1);
                    }
                    string ab = jiaoben脚本名称;
                    if (!string.IsNullOrEmpty(jiaoben脚本名称))
                    {
                        #region 序列化读取
                        Mylist = xlh序列化.LoadFromFile(ab);
                        if (Mylist.Count == 0)
                            return;
                        string tempstr = Mylist.ElementAt(Mylist.Count - 1).Mark_Verision;
                        if (!tempstr.Equals(sqm授权码))
                        {
                            Mylist = Mylist.Clear();
                            MessageBox.Show("辨識碼不對".Gettext());
                            return;
                        }
                        if (Mylist.Count > 0)
                            this.Text = Mylist.ElementAt(0).md程式名字;
                        #endregion 序列化读取
                    }
                    this.Text = jiaoben脚本名称.Substring(0, jiaoben脚本名称.Length - 5);
                    var reslu = CheckTitleWithFolder(this.Text);
                    if (!reslu)
                    {
                        MessageBox.Show("脚本名称:".Gettext() + jiaoben脚本名称.RemoveRight(4) + "\r\n 与程序所在文件夹:".Gettext() + "\r\n命名不一致".Gettext(), "错误:".Gettext(), MessageBoxButton.OK, MessageBoxImage.Error);
                        Environment.Exit(1);
                    }
                    DataGridView1.Rows.Clear();
                    Logger.Info($"[SCRIPT] Starting script: {this.Text}");
                    Mylist.ForEach(x => 裝載DatagridView(DataGridView1, x));
                }
                else
                {
                    UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "載入既有腳本", }, Load腳本);
                    UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "編輯新腳本", }, Edit編輯模式);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
            UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "查看日誌", }, View日誌);
            UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "測試記錄查詢", }, 查看測試記錄);
            UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "版本", }, 版本查看);
            UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "調試模式", }, 操作調試模式, new MenuConfig() { isSelected = false, });
            UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "查看通訊日誌", }, 查看通訊日誌);
            SystemLanguage.Instance.Init初始化菜單名字(menuStrip);
        }
private void MenuClick(object sender, EventArgs e)
        {
            ToolStripMenuItem tm = sender as ToolStripMenuItem;
            string menuText = "菜單".Gettext();
            string 語言Text = "語言".Gettext();
            string 選擇通訊串口Text = "選擇通訊串口".Gettext();
            string 選擇稱重串口Text = "選擇稱重串口".Gettext();
            string 選擇使用模式Text = "選擇使用模式".Gettext();
            ToolStripMenuItem tempmu = UniversalMenuBuilder.SearchMenuItem(tm, 選擇通訊串口Text, 0);
            ToolStripMenuItem chengzhongmemu = UniversalMenuBuilder.SearchMenuItem(tm, 選擇稱重串口Text, 0);
            ToolStripMenuItem tempxz = UniversalMenuBuilder.SearchMenuItem(tm, 選擇使用模式Text, 0);
            ToolStripMenuItem YY = UniversalMenuBuilder.SearchMenuItem(tm, 語言Text, 0);
            if (YY == null)
            {
                UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 語言Text, "中文".Gettext() }, 語言選擇, new MenuConfig() { isSelected = Program.GlobeSetting.語種 == "CH" });
                UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 語言Text, "英文".Gettext() }, 語言選擇, new MenuConfig() { isSelected = Program.GlobeSetting.語種 == "EN" });
                UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 語言Text, "ไทย".Gettext() }, 語言選擇, new MenuConfig() { isSelected = Program.GlobeSetting.語種 == "TH" });
            }
            if (tempxz == null)
            {
                string a = Program.GlobeSetting.使用模式;
                if (Program.GlobeSetting.使用模式.Equals("Manual"))
                {
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇使用模式Text, "人工作業".Gettext() }, 模式選擇, new MenuConfig() { isSelected = true });
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇使用模式Text, "自動作業".Gettext() }, 模式選擇, new MenuConfig() { isSelected = false });
                }
                else
                {
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇使用模式Text, "人工作業".Gettext() }, 模式選擇, new MenuConfig() { isSelected = false });
                    if (!_tcpService.IsConnected || !_tcpService.IsRunning)
                    {
                        string ip = Program.GlobeSetting.服務器IP;
                        int port = Program.GlobeSetting.服務器端口;
                        服務器選擇 fwq = new 服務器選擇(ip, port);
                        fwq.ShowDialog();
                        _ = 重連Tcp服務Async();
                    }
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇使用模式Text, "自動作業".Gettext() }, 模式選擇, new MenuConfig() { isSelected = true });
                }
            }
            if (tempmu != null)
            {
                tempmu.DropDownItems.Clear();
            }
            string[] comlist = SerialPort.GetPortNames();
            foreach (string com in comlist)
            {
                if (com.Equals(Program.GlobeSetting.通訊Port))
                {
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇通訊串口Text, com }, ck串口Click, new MenuConfig() { isSelected = true, });
                }
                else
                {
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇通訊串口Text, com }, ck串口Click, new MenuConfig() { isSelected = false, });
                }
            }
            if (chengzhongmemu != null)
            {
                chengzhongmemu.DropDownItems.Clear();
            }
            foreach (string com in comlist)
            {
                if (com.Equals(Program.GlobeSetting.稱重Port))
                {
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇稱重串口Text, com }, ck串口2Click, new MenuConfig() { isSelected = true, });
                }
                else
                {
                    UniversalMenuBuilder.CreateMenu(tm.GetCurrentParent().Items, new string[] { menuText, 選擇稱重串口Text, com }, ck串口2Click, new MenuConfig() { isSelected = false, });
                }
            }
        }
private void 語言選擇(object sender, EventArgs e)
        {
            ToolStripMenuItem tm = sender as ToolStripMenuItem;
            if (tm.Text == "中文".Gettext())
                Program.GlobeSetting.語種 = "CH";
            else if (tm.Text == "英文".Gettext())
                Program.GlobeSetting.語種 = "EN";
            else
                Program.GlobeSetting.語種 = "TH";
            ConfigManager.SaveConfig(Program.GlobeSetting);
            // 重新加載翻譯並初始化界面
            SystemLanguage.Instance.ReloadTranslations();
            SystemLanguage.是否中文 = Program.GlobeSetting.語種 == "CH";
            menuStrip.Items.Clear();
            初始化菜單(menuStrip);
            SystemLanguage.Instance.Init每個控件(this);
            foreach (DataGridViewColumn column in DataGridView1.Columns)
            {
                column.HeaderText = SystemLanguage.Instance.GetText(column.HeaderText);
            }
        }
private void 模式選擇(object sender, EventArgs e)
        {
            ToolStripMenuItem tm = sender as ToolStripMenuItem;
            UniversalMenuBuilder.SetMESelected(tm);
            Program.GlobeSetting.使用模式 = tm.Text.Equals("自動作業".Gettext()) ? "Auto" : "Manual";
            ConfigManager.SaveConfig(Program.GlobeSetting);
            Logger.Info("點擊菜單,採用自動作業模式".Gettext());
            if (Program.GlobeSetting.使用模式.Equals("Auto"))
            {
                if (!_tcpService.IsConnected || !_tcpService.IsRunning)
                {
                    string ip = Program.GlobeSetting.服務器IP;
                    int port = Program.GlobeSetting.服務器端口;
                    服務器選擇 fwq = new 服務器選擇(ip, port);
                    fwq.ShowDialog();
                    _ = 重連Tcp服務Async();
                }
            }
            else
            {
                Logger.Info("點擊菜單,採用人工作業模式".Gettext());
                _tcpService.Disconnect();
            }
        }
private void Edit編輯模式(object sender, EventArgs e)
        {
            ToolStripMenuItem tsn = sender as ToolStripMenuItem;
            if (tsn.Text.Equals("退出編輯模式".Gettext()))
            {
                UniversalMenuBuilder.改菜單名字(tsn, "編輯新腳本".Gettext());
                tabControl1.TabPages.Remove(tabPage2);
                if (子窗口 == null || 子窗口.IsDisposed)
                {
                }
                else
                    子窗口.Close();
            }
            else
            {
                string sb = ConfigurationJiaoben.GetJiaoben辨识码();
                string istr = Interaction.InputBox("請輸入自己的辨識碼".Gettext(), "請輸入".Gettext(), sb.IsnullorEmpty() ? "1" : sb);
                if (string.IsNullOrEmpty(istr))
                    return;
                ConfigurationJiaoben.Write辨识码(istr);
                if (tabControl1.TabPages.Count != 2)
                    tabControl1.TabPages.Add(tabPage2);
                tabControl1.SelectedIndex = 1;
                UniversalMenuBuilder.改菜單名字(tsn, "退出編輯模式".Gettext());
            }
        }
private void 操作調試模式(object sender, EventArgs e)
        {
            ToolStripMenuItem toolStripMenuItem = sender as ToolStripMenuItem;
            if (toolStripMenuItem.Checked)
            {
                基礎設施.Logger.DebugMode = false;
                toolStripMenuItem.Checked = false;
            }
            else
            {
                基礎設施.Logger.DebugMode = true;
                toolStripMenuItem.Checked = true;
            }
        }
private void 版本查看(object sender, EventArgs e)
        {
            版本 bb = new 版本(hs函數調用);
            bb.ShowDialog();
        }
private void View日誌(object sender, EventArgs e)
        {
            日誌清單 rq = new 日誌清單();
            rq.Show();
        }
private void 查看測試記錄(object sender, EventArgs e)
        {
            TestRecordForm recordForm = new TestRecordForm();
            recordForm.Show();
        }
private void 查看通訊日誌(object sender, EventArgs e)
        {
            Auto_Test.窗口類.通訊日誌窗口 通訊日誌 = new Auto_Test.窗口類.通訊日誌窗口();
            通訊日誌.Show();
        }
    }
}
