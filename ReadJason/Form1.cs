using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace ReadJason
{
    public partial class Form1 : Form
    {
        private string iniPath = @"\\172.20.1.11\cm事業部\CCM\生產\3580 COB後段生產\_治具產能\Auto\Auto.ini";
        private string basePath = @"\\172.20.1.11\cm事業部\CCM\生產\3580 COB後段生產\_治具產能\Auto\File";
        private Dictionary<string, string> configItems = new Dictionary<string, string>();
        
        // AES加密密钥配置
        private const string EncryptionKey = "2a1f1c8e3d5b7f0a9e8c7d5f3b2a4c6d"; // 32字节密钥
        private const string EncryptionIV = "1f3d5c7e9a2b4c6d"; // 16字节IV
        private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
        {
            Formatting = Formatting.Indented,
            NullValueHandling = NullValueHandling.Ignore
        };
        
        public Form1()
        {
            InitializeComponent();
            InitializeForm();
        }
        
        private void InitializeForm()
        {
            this.Text = "JSON 文件编辑器";
            this.Size = new Size(800, 600);
            
            // 创建按钮
            Button btnLoadConfig = new Button();
            btnLoadConfig.Text = "加载配置";
            btnLoadConfig.Location = new Point(20, 20);
            btnLoadConfig.Click += btnLoadConfig_Click;
            this.Controls.Add(btnLoadConfig);
            
            // 创建列表框
            ListBox lstConfigItems = new ListBox();
            lstConfigItems.Name = "lstConfigItems";
            lstConfigItems.Location = new Point(20, 60);
            lstConfigItems.Size = new Size(300, 400);
            lstConfigItems.DoubleClick += lstConfigItems_DoubleClick;
            this.Controls.Add(lstConfigItems);
            
            // 创建状态标签
            Label lblStatus = new Label();
            lblStatus.Name = "lblStatus";
            lblStatus.Location = new Point(20, 480);
            lblStatus.Size = new Size(700, 20);
            lblStatus.Text = "请点击加载配置按钮";
            this.Controls.Add(lblStatus);
        }
        
        private void btnLoadConfig_Click(object sender, EventArgs e)
        {
            try
            {
                LoadConfig();
                UpdateConfigList();
                GetLabel("lblStatus").Text = "配置加载成功";
            }
            catch (Exception ex)
            {
                GetLabel("lblStatus").Text = "加载配置失败: " + ex.Message;
            }
        }
        
        private void lstConfigItems_DoubleClick(object sender, EventArgs e)
        {
            ListBox listBox = (ListBox)sender;
            if (listBox.SelectedItem != null)
            {
                string selectedItem = listBox.SelectedItem.ToString();
                if (configItems.ContainsKey(selectedItem))
                {
                    string jsonPath = configItems[selectedItem];
                    if (File.Exists(jsonPath))
                    {
                        try
                        {
                            List<SaveFile> saveFiles = LoadFromFile(jsonPath);
                            
                            // 创建节点链
                            節點保存類 nodeSaver = new 節點保存類();
                            LinkedList<節點結構> nodes = nodeSaver.轉為節點(saveFiles);
                            
                            // 打开节点编辑窗口
                            節點編輯窗口 nodeEditor = new 節點編輯窗口(nodes);
                            nodeEditor.ShowDialog();
                            
                            GetLabel("lblStatus").Text = "打开 JSON 文件成功: " ;
                        }
                        catch (Exception ex)
                        {
                            GetLabel("lblStatus").Text = "打开 JSON 文件失败: " + ex.Message;
                        }
                    }
                    else
                    {
                        GetLabel("lblStatus").Text = "JSON 文件不存在: " ;
                    }
                }
            }
        }
        
        private void LoadConfig()
        {
            if (File.Exists(iniPath))
            {
                configItems.Clear();
                string[] lines = File.ReadAllLines(iniPath);
                
                foreach (string line in lines)
                {
                    string trimmedLine = line.Trim();
                    if (!string.IsNullOrEmpty(trimmedLine) && trimmedLine.Contains("="))
                    {
                        string[] parts = trimmedLine.Split('=');
                        if (parts.Length == 2)
                        {
                            string key = parts[0].Trim();
                            string value = parts[1].Trim();
                            
                            // 构建 JSON 文件路径
                            string[] keyParts = key.Split('.');
                            if (keyParts.Length == 2)
                            {
                                string folder = keyParts[0];
                                string fileName = keyParts[1];
                                string jsonPath = Path.Combine(basePath, folder, fileName + ".json");
                                configItems.Add(key, jsonPath);
                            }
                        }
                    }
                }
            }
            else
            {
                throw new FileNotFoundException("INI 文件不存在", iniPath);
            }
        }
        
        private void UpdateConfigList()
        {
            ListBox listBox = GetListBox("lstConfigItems");
            listBox.Items.Clear();
            foreach (string key in configItems.Keys)
            {
                listBox.Items.Add(key);
            }
        }
        
        private ListBox GetListBox(string name)
        {
            return this.Controls.Find(name, true).FirstOrDefault() as ListBox;
        }
        
        private Label GetLabel(string name)
        {
            return this.Controls.Find(name, true).FirstOrDefault() as Label;
        }
        
        // AES解密方法
        private string DecryptString(byte[] cipherText)
        {
            using (Aes aes = Aes.Create())
            {
                aes.Key = Encoding.UTF8.GetBytes(EncryptionKey);
                aes.IV = Encoding.UTF8.GetBytes(EncryptionIV);
                ICryptoTransform decryptor = aes.CreateDecryptor(aes.Key, aes.IV);
                using (var ms = new MemoryStream(cipherText))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }
        
        // 从文件加载并解密
        private List<SaveFile> LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("文件不存在", filePath);
                }
                
                // 读取加密数据
                var encryptedData = File.ReadAllBytes(filePath);
                
                // 尝试解密数据
                string json;
                try
                {
                    json = DecryptString(encryptedData);
                }
                catch (CryptographicException)
                {
                    // 如果解密失败，尝试直接读取（可能是未加密的JSON）
                    json = Encoding.UTF8.GetString(encryptedData);
                }
                
                // 解析JSON
                return JsonConvert.DeserializeObject<List<SaveFile>>(json, Settings);
            }
            catch (Exception ex)
            {
                throw new Exception("加载文件失败: " + ex.Message, ex);
            }
        }
    }
    public class KJXX控件信息
    {
        public string MC名稱 { get; set; }
        public string KXLX控件類型 { get; set; }
        public string LM類名 { get; set; }
        public string ZDHID自動化ID { get; set; }
        public bool SFQY是否啟用 { get; set; }
        public bool SFKJ是否可見 { get; set; }
        public Rectangle BJ邊界 { get; set; }
        public Point HSWZ滑鼠位置 { get; set; }
        public string HSWZ滑鼠位置顏色 { get; set; }
        public CKXX窗口信息 CK窗口 { get; set; } = new CKXX窗口信息();
        public List<string> KJLJ控件路徑 { get; set; } = new List<string>();
        public string JTLJ截圖Base64 { get; set; } // 改为Base64字符串存储
        public int kjnum { set; get; }
    }
    public class CKXX窗口信息
    {
        public string BT標題 { get; set; }
        public string LM類名 { get; set; }
        public int JCID進程ID { get; set; }
        public string CKLJ窗口路徑 { get; set; }
        public string JCMC進程名稱 { get; set; }
        public Rectangle BJ邊界 { get; set; }
    }
    public class bzxx步驟信息
    {
        public int wdxx我的序號 { set; get; }
        [JsonConverter(typeof(StringEnumConverter))]
        public JobType bzlx步驟類型 { get; set; }
        public int ngNG后下一步 { set; get; }
        public int cf重複次數 { get; set; }
        public int[] cf需重複的步驟序號 { get; set; }
        public int jdq繼電器序號 { set; get; } = 999;
        public bool fw復位標識 { set; get; }
        public bool 斷開繼電器 { set; get; }
        public int ms秒數 { get; set; }
        public int 跳轉步驟序號 { get; set; }
    }
    public enum InputEventType
    {
        KeyDown,
        KeyUp,
        MouseMove,
        MouseDown,
        MouseUp,
        MouseWheel
    }
    public class InputEvent
    {
        public InputEventType EventType { get; set; }
        public long Timestamp { get; set; }
        public Keys KeyCode { get; set; }
        public int MouseX { get; set; }
        public int MouseY { get; set; }
        public MouseButtons MouseButton { get; set; }
        public int WheelDelta { get; set; }
    }
    // 定义可序列化结构体
    [Serializable]
    public class SaveFile : IDisposable
    {
        public string md程式名字 { get; set; }
        public string Mark_Verision { set; get; }
        public string bt標題 { get; set; }
        public string EMESPath { get; set; }
        public string EMESReturnPath { get; set; }
        public string hylj黑印路徑 { set; get; }
        public bzxx步驟信息 bz步驟信息 { set; get; } = new bzxx步驟信息() { cf重複次數 = 0, fw復位標識 = false, ngNG后下一步 = 999, wdxx我的序號 = 0 };
        public Dictionary<string, KJXX控件信息> kj控件信息字典 { set; get; } = new Dictionary<string, KJXX控件信息> { ["ok"] = new KJXX控件信息(), };
        [JsonIgnore]
     
        public IntPtr WindowID { set; get; }
        public string sxt攝像頭 { get; set; }
        public string tm條碼 { get; set; }
        public int Mic個數 { set; get; }
        public string 串口命令 { set; get; }
        public string 串口返回 { get; set; }
        public double 重量警戒值 { set; get; }
        public double 規格上限 { set; get; }
        public double 規格下限 { set; get; }
        public string 驅動名字 { set; get; }
        public bool 白碼黑底 { set; get; } = false;
        public bool 抑製反光 { get; set; } = false;
        public List<InputEvent> js鍵鼠錄製list { set; get; } = new List<InputEvent>();
        public SaveFile Clone()
        {
            // 1. 先通过JSON序列化复制所有可序列化属性
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                TypeNameHandling = TypeNameHandling.Auto
            };

            string json = JsonConvert.SerializeObject(this, settings);
            var cloned = JsonConvert.DeserializeObject<SaveFile>(json, settings);

 
            cloned.WindowID = this.WindowID;

            return cloned;
        }

        public void Dispose()
        {

          
        }
    }

    public class 步驟信息
    {
        public int wdxx我的序號 { get; set; }
        public JobType bzlx步驟類型 { get; set; }
        public int ms秒數 { get; set; }
        public bool fw復位標識 { get; set; }
        public int cf重複次數 { get; set; }
        public int[] cf需重複的步驟序號 { get; set; }
        public int ngNG后下一步 { get; set; }
        public int 跳轉步驟序號 { get; set; }
    }
    
    public class 控件信息
    {
        public 窗口信息 CK窗口 { get; set; }
        public 滑鼠位置 HSWZ滑鼠位置 { get; set; }
        public string HSWZ滑鼠位置顏色 { get; set; }
        public int kjnum { get; set; }
        public string MC名稱 { get; set; }
    }
    
    public class 窗口信息
    {
        public string BT標題 { get; set; }
        public string LM類名 { get; set; }
        public string CKLJ窗口路徑 { get; set; }
    }
    
    public class 滑鼠位置
    {
        public int X { get; set; }
        public int Y { get; set; }
    }

    [JsonConverter(typeof(StringEnumConverter))]
    public enum JobType
    {
        [Description("延時")]
        Delay,
        [Description("查找窗口")]
        FindWindow,
        [Description("繼電器操作")]
        Relay_Action,

        [Description("關閉窗口")]
        CloseWindow,
        [Description("點擊按鈕")]
        PressButton,
        [Description("點擊区域")]
        PressArea,
        [Description("判斷測試結果")]
        JudgeTestResult,
        [Description("輸入條碼到編輯框")]
        InputBarcodeToTextBox,
        [Description("置頂窗口")]
        TopWindow,
        [Description("移動窗口")]
        MoveWindow,
        [Description("目視檢查黑印")]
        VisualInspectionBlemish,
        [Description("判斷USB驅動完成")]
        CheckUSBDriverInstallation,
        [Description("運行程序")]
        RunProgram,
        [Description("錄製鍵鼠動作")]
        RecordKeyMouse,
        [Description("判斷是否已掃碼")]
        JudgeScan,
        [Description("執行串口命令")]
        SerialOrder,
        [Description("高電平則Pass")]
        HighUPass,
        [Description("低電平則Pass")]
        LowUPass,
        [Description("檢測麥克風")]
        CheckMicrophone,
        [Description("是否已開蓋")]
        CheckCoverisOpen,
        [Description("SF測試已完畢")]
        SFisDone,
        [Description("跳轉步驟")]
        JumpToStep,
        [Description("步驟結束")]
        StepOver,
        [Description("稱重步驟")]
        CZBZ,
        [Description("判斷秤上是空的")]
        JudgeWeightIsZero,
        [Description("判斷秤上有產品")]
        JudgeWeightIsHave,
        [Description("稱重歸零")]
        SetZero,
        [Description("進行稱重")]
        GetWeight,
        [Description("拋條碼給一般測試")]
        ToJiepi,
        [Description("無動作")]
        NoAction,
        [Description("開啟相機掃碼")]
        OpenCameraforScanning,
        [Description("測試某項")]
        PressAndJudgeResult,

    }

    // 节点相关类
    public class 節點保存類
    {
        public LinkedList<節點結構> 轉為節點(List<SaveFile> saveFiles)
        {
            LinkedList<節點結構> 節點鏈條 = new LinkedList<節點結構>();
            for (int i = 0; i < saveFiles.Count; i++)
            {
                節點結構 jg = new 節點結構();
                jg.節點ID = saveFiles[i].bz步驟信息.wdxx我的序號;
                jg.節點內容 = saveFiles[i].bt標題;
                jg.當前動作 = saveFiles[i].Clone();
                jg.動作類型 = saveFiles[i].bz步驟信息.bzlx步驟類型;
                string 程序名字 = "無";
                
                switch (jg.動作類型)
                {
                    case JobType.Relay_Action:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.Delay:
                        if (i != 0)
                            程序名字 = 節點鏈條.ElementAt(i - 1).UI標題;
                        break;
                    case JobType.OpenCameraforScanning:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.ToJiepi:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.GetWeight:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.SetZero:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.JudgeWeightIsHave:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.JudgeWeightIsZero:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.SFisDone:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.CheckCoverisOpen:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.CheckMicrophone:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.SerialOrder:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.JudgeScan:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.CheckUSBDriverInstallation:
                        程序名字 = "繼電器操作及其他";
                        break;
                    case JobType.InputBarcodeToTextBox:
                        程序名字 = "繼電器操作及其他";
                        break;
                }
                
                if (saveFiles[i].kj控件信息字典 != null && saveFiles[i].kj控件信息字典.Count > 0)
                {
                    var firstControl = saveFiles[i].kj控件信息字典.FirstOrDefault().Value;
                    if (firstControl != null && firstControl.CK窗口 != null && !string.IsNullOrEmpty(firstControl.CK窗口.BT標題))
                    {
                        程序名字 = firstControl.CK窗口.BT標題;
                    }
                }
                
                jg.UI標題 = 程序名字;
                List<輸出引線> 輸出引線們 = new List<輸出引線>();
                
                if (saveFiles[i].bz步驟信息.bzlx步驟類型 != JobType.StepOver && saveFiles[i].bz步驟信息.bzlx步驟類型 != JobType.JumpToStep)
                {
                    輸出引線 yx = new 輸出引線();
                    yx.輸出到哪個節點ID = i + 1;
                    yx.自身引線出發方向 = 引線方向.下;
                    yx.輸出到的引線方向 = 引線方向.上;
                    輸出引線們.Add(yx);
                }
                else if (saveFiles[i].bz步驟信息.bzlx步驟類型 == JobType.JumpToStep)
                {
                    輸出引線 yx = new 輸出引線();
                    yx.輸出到哪個節點ID = saveFiles[i].bz步驟信息.跳轉步驟序號;
                    yx.自身引線出發方向 = 引線方向.下;
                    yx.輸出到的引線方向 = 引線方向.右;
                    輸出引線們.Add(yx);
                }
                
                if (saveFiles[i].bz步驟信息.bzlx步驟類型 == JobType.JudgeTestResult)
                {
                    if (saveFiles[i].bz步驟信息.cf重複次數 > 0 && saveFiles[i].bz步驟信息.cf需重複的步驟序號 != null && saveFiles[i].bz步驟信息.cf需重複的步驟序號.Length > 0)
                    {
                        輸出引線 fpyx = new 輸出引線();
                        fpyx.輸出到哪個節點ID = saveFiles[i].bz步驟信息.cf需重複的步驟序號[0];
                        fpyx.自身引線出發方向 = 引線方向.左;
                        fpyx.輸出到的引線方向 = 引線方向.左;
                        輸出引線們.Add(fpyx);
                    }
                    if (saveFiles[i].bz步驟信息.ngNG后下一步 != 999)
                    {
                        輸出引線 fpyx = new 輸出引線();
                        fpyx.輸出到哪個節點ID = saveFiles[i].bz步驟信息.ngNG后下一步;
                        fpyx.自身引線出發方向 = 引線方向.右;
                        fpyx.輸出到的引線方向 = 引線方向.右;
                        輸出引線們.Add(fpyx);
                    }
                }
                
                jg.輸出引線們 = 輸出引線們;
                節點鏈條.AddLast(jg);
            }
            return 節點鏈條;
        }
    }
    
    public class 節點結構
    {
        public int 節點ID { get; set; }
        public List<輸出引線> 輸出引線們 { get; set; }
        public string 節點內容 { get; set; }
        public JobType 動作類型 { set; get; }
        public string UI標題 { get; set; }
        public SaveFile 當前動作 { get; set; }
    }
    
    public class 輸出引線
    {
        public int 輸出到哪個節點ID { get; set; }
        public 引線方向 自身引線出發方向 { get; set; }
        public 引線方向 輸出到的引線方向 { get; set; }
    }
    
    public enum 引線方向
    {
        上,
        下,
        左,
        右,
    }
}
