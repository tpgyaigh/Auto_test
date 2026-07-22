using Auto_Test.自動化;
using HalconDotNet;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using static Auto_Test.自動化.InputRecorder;
using Point = System.Drawing.Point;
using Rectangle = System.Drawing.Rectangle;
using Auto_Test.基礎設施;
namespace Auto_Test.Services
{
[JsonConverter(typeof(StringEnumConverter))]
public enum JobType
{
    [Description("------")]
    Null,
    [Description("延時")]
    Delay,
    [Description("查找窗口")]
    FindWindow,
    [Description("查找區域")]
    FindArea,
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
    [Description("程式是否已拋SF")]
    JudgeSFOK,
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
}
public static class Extentions
{
    public static JobType GetJobtype(this string s)
    {
        if (string.IsNullOrEmpty(s)) return JobType.NoAction;
        Array values = Enum.GetValues(typeof(JobType));
        foreach (JobType v in values)
        {
            string name = Enum.GetName(typeof(JobType), v);
            // 英文枚舉名匹配
            if (name == s)
                return v;
            // 中文描述匹配
            string chineseDesc = v.GetChineseDescription();
            if (chineseDesc == s)
                return v;
            // 翻譯後匹配（中文 → 當前語言）
            if (chineseDesc.Gettext() == s)
                return v;
        }
        return JobType.NoAction;
    }
    public static string GetChineseDescription(this Enum value)
    {
        FieldInfo field = value.GetType().GetField(value.ToString());
        DescriptionAttribute attribute = field.GetCustomAttributes(typeof(DescriptionAttribute), false)
            .FirstOrDefault() as DescriptionAttribute;
        return attribute == null ? value.ToString() : attribute.Description;
    }
    public static bool IsPassStatus(this TestResultStatus status)
    {
        return status == TestResultStatus.Pass;
    }
    public static bool IsFailedStatus(this TestResultStatus status)
    {
        return status == TestResultStatus.Failed;
    }
    public static bool IsBreakStatus(this TestResultStatus status)
    {
        return status == TestResultStatus.Break;
    }
    public static bool IsCancelledStatus(this TestResultStatus status)
    {
        return status == TestResultStatus.Cancelled;
    }
    public static TestResultStatus ParseTestResultStatus(this string resultStr)
    {
        if (string.IsNullOrEmpty(resultStr))
            return TestResultStatus.Failed;
        if (resultStr.Contains(TestResultStrings.Pass))
            return TestResultStatus.Pass;
        if (resultStr.Contains(TestResultStrings.Break))
            return TestResultStatus.Break;
        if (resultStr.Contains(TestResultStrings.Cancel))
            return TestResultStatus.Cancelled;
        return TestResultStatus.Failed;
    }
    public static bool ContainsPass(this string s)
    {
        return s?.Contains(TestResultStrings.Pass) ?? false;
    }
    public static bool ContainsFailed(this string s)
    {
        return s?.Contains(TestResultStrings.Failed) ?? false;
    }
    public static bool ContainsBreak(this string s)
    {
        return s?.Contains(TestResultStrings.Break) ?? false;
    }
    public static List<string> GetJobTypeDisplayList()
    {
        List<string> result = new List<string>();
        Array values = Enum.GetValues(typeof(JobType));
        foreach (JobType v in values)
        {
            if (v == JobType.CZBZ)
            {
                result.Add("----以下為產品稱重步驟-----".Gettext());
                continue;
            }
            if (v == JobType.NoAction)
            {
                result.Add("----以下為整合動作-----".Gettext());
                continue;
            }
            if (v == JobType.Null)
            {
                result.Add("---------".Gettext());
                continue;
            }
            result.Add(v.GetChineseDescription().Gettext());
        }
        return result;
    }
    public static List<JobType> GetJobTypeEnumList()
    {
        List<JobType> result = new List<JobType>();
        Array values = Enum.GetValues(typeof(JobType));
        foreach (JobType v in values)
        {
            if (v != JobType.CZBZ && v != JobType.NoAction && v != JobType.Null)
            {
                result.Add(v);
            }
        }
        return result;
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
    public Point HSWZ滑鼠位置 { get; set; } = new Point(0, 0);
    public string HSWZ滑鼠位置顏色 { get; set; }
    public CKXX窗口信息 CK窗口 { get; set; } = new CKXX窗口信息();
    public List<string> KJLJ控件路徑 { get; set; } = new List<string>();
    public string JTLJ截圖Base64 { get; set; }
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
    public HTuple hv_handle;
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
    public string 窗口完成圖片 { get; set; }
    public SaveFile Clone()
    {
        var settings = new JsonSerializerSettings
        {
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            TypeNameHandling = TypeNameHandling.Auto
        };
        string json = JsonConvert.SerializeObject(this, settings);
        var cloned = JsonConvert.DeserializeObject<SaveFile>(json, settings);
        if (this.hv_handle != null)
        {
            cloned.hv_handle = new HTuple(this.hv_handle);
        }
        cloned.WindowID = this.WindowID;
        return cloned;
    }
    public void Dispose()
    {
        hv_handle = null;
    }
}
public static class xlh序列化
{
    private const string EncryptionKey = "2a1f1c8e3d5b7f0a9e8c7d5f3b2a4c6d";
    private const string EncryptionIV = "1f3d5c7e9a2b4c6d";
    private static readonly JsonSerializerSettings Settings = new JsonSerializerSettings
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore,
        Converters = { new ImmutableListConverter<SaveFile>() }
    };
    public static void SaveToFile(this ImmutableList<SaveFile> list, string filePath)
    {
        try
        {
            ValidateFilePath(ref filePath);
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            var json = JsonConvert.SerializeObject(list, Settings);
            var encryptedData = EncryptString(json);
            File.WriteAllBytes(filePath, encryptedData);
        }
        catch (Exception ex)
        {
            throw new FileOperationException($"加密保存文件失败: {filePath}", ex);
        }
    }
    public static ImmutableList<SaveFile> LoadFromFile(string filePath, bool createIfNotExists = true)
    {
        try
        {
            ValidateFilePath(ref filePath);
            if (!File.Exists(filePath))
            {
                if (createIfNotExists)
                {
                    return ImmutableList<SaveFile>.Empty;
                }
                throw new FileNotFoundException("加密文件不存在", filePath);
            }
            var encryptedData = File.ReadAllBytes(filePath);
            var json = DecryptString(encryptedData);
            return JsonConvert.DeserializeObject<ImmutableList<SaveFile>>(json, Settings);
        }
        catch (CryptographicException ex)
        {
            throw new EncryptionException("解密失败，密钥可能不正确", ex);
        }
        catch (JsonException ex)
        {
            throw new DataFormatException($"数据解析失败: {Path.GetFileName(filePath)}", ex);
        }
        catch (Exception ex)
        {
            throw new FileOperationException($"解密加载文件失败: {filePath}", ex);
        }
    }
    private static byte[] EncryptString(string plainText)
    {
        using (Aes aes = Aes.Create())
        {
            aes.Key = Encoding.UTF8.GetBytes(EncryptionKey);
            aes.IV = Encoding.UTF8.GetBytes(EncryptionIV);
            ICryptoTransform encryptor = aes.CreateEncryptor(aes.Key, aes.IV);
            using (var ms = new MemoryStream())
            using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
            {
                byte[] bytes = Encoding.UTF8.GetBytes(plainText);
                cs.Write(bytes, 0, bytes.Length);
                cs.FlushFinalBlock();
                return ms.ToArray();
            }
        }
    }
    private static string DecryptString(byte[] cipherText)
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
    private static void ValidateFilePath(ref string filePath)
    {
        if (string.IsNullOrWhiteSpace(filePath))
            throw new ArgumentException("文件路径不能为空");
        filePath = Path.GetFullPath(filePath);
        if (Path.GetExtension(filePath) != ".json")
            filePath += ".json";
    }
    private class ImmutableListConverter<T> : JsonConverter
    {
        public override bool CanConvert(Type objectType) => objectType == typeof(ImmutableList<T>);
        public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
        {
            if (reader.TokenType == JsonToken.Null)
                return ImmutableList<T>.Empty;
            var tempList = serializer.Deserialize<T[]>(reader);
            return tempList?.ToImmutableList() ?? ImmutableList<T>.Empty;
        }
        public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
        {
            var list = (ImmutableList<T>)value;
            serializer.Serialize(writer, list.ToArray());
        }
    }
}
public class EncryptionException : Exception
{
    public EncryptionException(string message, Exception inner)
        : base(message, inner) { }
}
public class FileOperationException : Exception
{
    public string FilePath { get; }
    public FileOperationException(string message, Exception inner = null)
        : base(message, inner)
    {
        FilePath = (inner as FileNotFoundException)?.FileName;
    }
    public override string ToString() =>
        $"{Message}\n文件路径: {FilePath}\n{InnerException}";
}
public class DataFormatException : Exception
{
    public string FileName { get; }
    public DataFormatException(string message, Exception inner)
        : base(message, inner)
    {
        FileName = (inner as JsonException)?.Source;
    }
}
}