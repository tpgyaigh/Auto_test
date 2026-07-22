using Auto_Test;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using Newtonsoft.Json;
namespace Auto_Test.基礎設施
{
public class SystemLanguage
{
    private static readonly object _lock = new object();
    private static SystemLanguage _instance;
    public static bool 是否中文 = true;
    private Dictionary<string, string> _translations = new Dictionary<string, string>();
    private Dictionary<object, string> _originalTexts = new Dictionary<object, string>();
    private string _currentLangCode = "CH";
    public static SystemLanguage Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    if (_instance == null)
                    {
                        _instance = new SystemLanguage();
                    }
                }
            }
            return _instance;
        }
    }
    private SystemLanguage()
    {
        _ = GetSystemDefaultUILanguage();
        _currentLangCode = Program.GlobeSetting.語種 ?? "CH";
        是否中文 = (_currentLangCode == "CH");
        LoadTranslations();
    }
    private void LoadTranslations()
        {
            try
            {
                string langDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Languages");
                string langCode = Program.GlobeSetting.語種;
                // CH = 中文（不需要翻譯文件），其他語種加載對應 JSON
                if (string.IsNullOrEmpty(langCode) || langCode == "CH")
                {
                    _translations = new Dictionary<string, string>();
                    return;
                }
                string langFile = Path.Combine(langDir, $"{langCode.ToLower()}.json");
                if (File.Exists(langFile))
                {
                    string json = File.ReadAllText(langFile, Encoding.UTF8);
                    _translations = JsonConvert.DeserializeObject<Dictionary<string, string>>(json)
                        ?? new Dictionary<string, string>();
                }
                else
                {
                    _translations = new Dictionary<string, string>();
                }
            }
            catch
            {
                _translations = new Dictionary<string, string>();
            }
        }
        public void ReloadTranslations()
        {
            _currentLangCode = Program.GlobeSetting.語種 ?? "CH";
            是否中文 = (_currentLangCode == "CH");
            LoadTranslations();
        }
    public string GetCurrentCulture()
    {
        return CultureInfo.CurrentCulture.Name;
    }
    public string GetCurrentUICulture()
    {
        return CultureInfo.CurrentUICulture.Name;
    }
    public string GetSystemDefaultUILanguage()
    {
        return CultureInfo.CurrentUICulture.Name;
    }
    public void Init每個控件(Form fm)
        {
            RenameAllControls(fm);
        }
    private void RenameAllControls(Control control)
    {
        if (control is Button || control is Label || control is TextBox || control is RadioButton || control is GroupBox || control is CheckBox)
        {
            if (!_originalTexts.ContainsKey(control))
            {
                _originalTexts[control] = control.Text;
            }
            control.Text = 是否中文 ? _originalTexts[control] : GetText(_originalTexts[control]);
        }
        if (control is DataGridView dv)
        {
            foreach (DataGridViewColumn column in dv.Columns)
            {
                if (!_originalTexts.ContainsKey(column))
                {
                    _originalTexts[column] = column.HeaderText;
                }
                column.HeaderText = 是否中文 ? _originalTexts[column] : GetText(_originalTexts[column]);
            }
        }
        if (control is TabControl tc)
        {
            foreach (TabPage page in tc.TabPages)
            {
                if (!_originalTexts.ContainsKey(page))
                {
                    _originalTexts[page] = page.Text;
                }
                page.Text = 是否中文 ? _originalTexts[page] : GetText(_originalTexts[page]);
            }
        }
        foreach (Control childControl in control.Controls)
        {
            RenameAllControls(childControl);
        }
    }
    public void Init初始化菜單名字(MenuStrip menuStrip1)
        {
            foreach (ToolStripMenuItem menuItem in menuStrip1.Items)
            {
                if (!_originalTexts.ContainsKey(menuItem))
                {
                    _originalTexts[menuItem] = menuItem.Text;
                }
                menuItem.Text = 是否中文 ? _originalTexts[menuItem] : GetText(_originalTexts[menuItem]);
                RenameSubItems(menuItem);
            }
        }
    private void RenameSubItems(ToolStripMenuItem menuItem)
    {
        foreach (var subMenuItem in menuItem.DropDownItems)
        {
            if (subMenuItem is ToolStripMenuItem menuitem)
            {
                if (!_originalTexts.ContainsKey(menuitem))
                {
                    _originalTexts[menuitem] = menuitem.Text;
                }
                menuitem.Text = 是否中文 ? _originalTexts[menuitem] : GetText(_originalTexts[menuitem]);
                if (menuitem.DropDownItems.Count > 0)
                {
                    RenameSubItems(menuitem);
                }
            }
        }
    }
    public string GetText(string Txt)
    {
        if (是否中文)
            return Txt;
        if (_translations.TryGetValue(Txt, out string translated))
            return translated;
        return Txt;
    }
}
public static class EncryptionHelper
{
    public static string Gettext(this string s, bool 是否中文 = false)
    {
        return SystemLanguage.Instance.GetText(s);
    }
    private static byte[] GenerateKey(string key)
    {
        byte[] salt = Encoding.UTF8.GetBytes("FixedSalt123");
        using (var deriveBytes = new Rfc2898DeriveBytes(key, salt, 1000))
        {
            return deriveBytes.GetBytes(32);
        }
    }
    public static string jm加密(this string plainText)
    {
        string key = "Terry";
        if (string.IsNullOrEmpty(plainText)) throw new ArgumentNullException(nameof(plainText));
        using (var aes = Aes.Create())
        {
            aes.Key = GenerateKey(key);
            aes.GenerateIV();
            using (var encryptor = aes.CreateEncryptor())
            using (var ms = new MemoryStream())
            {
                ms.Write(aes.IV, 0, aes.IV.Length);
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    cs.Write(plainBytes, 0, plainBytes.Length);
                }
                return Convert.ToBase64String(ms.ToArray())
                    .Replace('+', '-')
                    .Replace('/', '_')
                    .TrimEnd('=');
            }
        }
    }
    public static string jm解密(this string cipherText)
    {
        string key = "Terry";
        if (string.IsNullOrEmpty(cipherText)) throw new ArgumentNullException(nameof(cipherText));
        try
        {
            string standardBase64 = cipherText
                .Replace('-', '+')
                .Replace('_', '/');
            int padding = (4 - (standardBase64.Length % 4)) % 4;
            standardBase64 += new string('=', padding);
            byte[] fullCipher = Convert.FromBase64String(standardBase64);
            using (var aes = Aes.Create())
            {
                byte[] iv = new byte[16];
                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length);
                aes.Key = GenerateKey(key);
                aes.IV = iv;
                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream())
                {
                    ms.Write(fullCipher, iv.Length, fullCipher.Length - iv.Length);
                    ms.Position = 0;
                    using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (var sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
            }
        }
        catch (FormatException ex)
        {
            throw new InvalidOperationException("Base64格式错误", ex);
        }
        catch (CryptographicException ex)
        {
            throw new InvalidOperationException("解密失败：密钥不匹配或数据损坏", ex);
        }
    }
}
}
