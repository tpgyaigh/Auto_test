using Auto_Test.基礎設施;
using Auto_Test.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Auto_Test.Configuration;
namespace Auto_Test.窗口類
{
    public partial class 日誌清單 : Form
    {
        public 日誌清單()
        {
            InitializeComponent();
            DirectoryInfo df = new DirectoryInfo(MySettingStruct.LogDirectory);
            FileInfo[] fi = df.GetFiles();
            foreach (FileInfo fi2 in fi)
            {
                kryptonListBox1.Items.Add(fi2.Name);
            }
        }
        private void kryptonListBox1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if(kryptonListBox1.SelectedIndex == -1)
            {
                return;
            }
          string file=  kryptonListBox1.SelectedItem.ToString();
            string fullfile = MySettingStruct.LogDirectory + "\\" + file;
            if (File.Exists(fullfile))
            {
winapi.ShellExecute(IntPtr.Zero, "open", fullfile, "", MySettingStruct.LogDirectory, 5);
            }
        }
        private void btn清空日誌_Click(object sender, EventArgs e)
        {
            try
            {
                string logDir = MySettingStruct.LogDirectory;
                DirectoryInfo df = new DirectoryInfo(logDir);
                if (!df.Exists) return;

                // 清空 app.log（停止背景序列 → 關閉檔案 → 清空內容 → 重新建立）
                Logger.ClearCurrentLog();

                // 重新整理列表
                kryptonListBox1.Items.Clear();
                foreach (FileInfo fi in df.GetFiles())
                {
                    kryptonListBox1.Items.Add(fi.Name);
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"清空日誌失敗: {ex.Message}", "錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
