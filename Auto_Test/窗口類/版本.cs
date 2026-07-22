using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class 版本 : Form
    {
        DynamicFunctionInvoker _hsdy;
        public 版本(DynamicFunctionInvoker hsdy)
        {
            InitializeComponent();
            _hsdy = hsdy;
            初始化更新日誌();
        }
        private void 版本_FormClosing(object sender, FormClosingEventArgs e)
        {
            string str = kryptonRichTextBox1.Rtf;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                using (SaveFile SF = new SaveFile() { bz步驟信息 = new bzxx步驟信息 { bzlx步驟類型 = JobType.SerialOrder }, 串口命令 = "version" })
                using (System.Threading.CancellationTokenSource cts = new System.Threading.CancellationTokenSource())
                {
                    var q = await _hsdy.InvokeAsync(SF.bz步驟信息.bzlx步驟類型.ToString(), new object[] { SF, cts });
                    this.BeginInvoke((Action)(() =>
                    {
                        kryptonRichTextBox1.Text = q.ToString();
                    }));
                }
            });
        }
        private void 初始化更新日誌()
        {
            string 更新日誌 = @"=== 更新日誌 ===

【v2.0.0】2026-05-09
重構：拆分 God Class ffl方法類 為 partial class
- 將 1671 行的 ffl方法類.cs 拆分為 9 個 partial class 文件
- 新增：WindowHandlers、UIAutomationHandlers、SerialHandlers、WeightHandlers、BarcodeHandlers、VisionHandlers、ResultHandlers、UtilityHandlers、DeviceHandlers
- ffl方法類.cs 從 1671 行減少到 ~244 行（減少 85%）

【v1.9.0】2026-05-08
重構：移除 Logger 對 Form1 的依賴
- Logger 改用靜態屬性 Logger.DebugMode 替代 Form1.調試模式
- 解決基礎設施層依賴窗口類的架構問題

重構：文件歸類重組 - 統一目錄結構與命名空間
- 新建繁體中文目錄：基礎設施/、通訊/、自動化/、視覺/、輔助工具/、窗口類/
- Form1 Partial Class 文件重命名為中文
- 統一命名空間與目錄結構一致
- 更新所有 using 引用和 csproj

修復：移除重複的 Form1.主窗口.resx 解決資源輸出路徑衝突

清理：刪除根目錄陳舊副本文件

【v1.8.0】2026-05-07
feat(主题): 添加主题配置系统并统一界面样式

【v1.7.0】2026-05-06
新增：主題配置系統

";
            kryptonRichTextBox1.Text = 更新日誌;
        }
    }
}
