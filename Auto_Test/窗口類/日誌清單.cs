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

                // 1. 關閉 Logger 釋放檔案句柄
                if (ServiceFactory.GetLogger() is LoggerWrapper wrapper)
                {
                    wrapper.CloseFile();

                    // 2. 截斷所有 .log 檔案為 0 位元組（此時無句柄佔用，截斷必定成功）
                    foreach (string f in Directory.GetFiles(logDir, "*.log"))
                    {
                        try
                        {
                            using (var fs = new FileStream(f, FileMode.Truncate, FileAccess.Write, FileShare.ReadWrite))
                            {
                                fs.SetLength(0);
                            }
                        }
                        catch { }
                    }

                    // 3. 重新開啟日誌檔案，新 Serilog 從空白檔案開始寫入
                    wrapper.ReopenFile();
                }

                // 3. 重新整理列表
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
