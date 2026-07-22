using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class 更改拋值路徑Form : Form
    {
        public ImmutableList<SaveFile> _Mylist;
        private Dictionary<string, Dictionary<string, string>> _tempdict;
        private List<TextBox> _inputTextBoxes = new List<TextBox>();
        private List<TextBox> _outputTextBoxes = new List<TextBox>();
        private List<string> _programPaths = new List<string>();
        public 更改拋值路徑Form(ImmutableList<SaveFile> Mylist)
        {
            InitializeComponent();
            _Mylist = Mylist;
        }
        private Dictionary<string, Dictionary<string, string>> 得到測試程式清單()
        {
            Dictionary<string, Dictionary<string, string>> qd = new Dictionary<string, Dictionary<string, string>>();
            foreach (var item in _Mylist)
            {
                if (item.bz步驟信息.bzlx步驟類型 == JobType.JudgeTestResult)
                {
                    if (!qd.ContainsKey(item.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑))
                    {
                        string setuppath = PathHelper.GetParentDirectoryWithTrailingSeparator(item.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑);
                        string exepath = setuppath + "SW_Setup.set";
                        if (!File.Exists(exepath))
                        {
                            exepath = setuppath + "CamMicTest.ini";
                        }
                        if (!File.Exists(exepath))
                        {
                            exepath = setuppath + "setting.ini";
                        }
                        if (!File.Exists(exepath))
                        {
                            exepath = setuppath + "config.ini";
                        }
                        if (!File.Exists(exepath))
                        {
                            continue;
                        }
                        string emes = string.Empty;
                        string emesreturn = string.Empty;
                        if (exepath.Contains("mic"))
                        {
                            emes = ConfigReader.GetConfigValue(exepath, "MES_SN_FilePath", false);
                            emesreturn = ConfigReader.GetConfigValue(exepath, "MES_LOG_FilePath", false);
                        }
                        else if (exepath.Contains("SW_"))
                        {
                            emes = ConfigReader.GetConfigValue(exepath, "Shopfloor_Input_Path", false);
                            emesreturn = ConfigReader.GetConfigValue(exepath, "Shopfloor_Output_Path", false);
                        }
                        else if (exepath.Contains("setting"))
                        {
                            if (ConfigReader.GetConfigValue(exepath, "SF_IN", false) != null)
                            {
                                emes = ConfigReader.GetConfigValue(exepath, "SF_IN", false);
                                emesreturn = ConfigReader.GetConfigValue(exepath, "SF_OUT", false);
                            }
                            else
                            {
                                emes = ConfigReader.GetConfigValue(exepath, "SF_IN_PATH", false);
                                emesreturn = ConfigReader.GetConfigValue(exepath, "SF_OUT_PATH", false);
                            }
                        }
                        else if (exepath.Contains("config"))
                        {
                            if (ConfigReader.GetConfigValue(exepath, "SF_IN", false) != null)
                            {
                                emes = ConfigReader.GetConfigValue(exepath, "SF_IN", false);
                                emesreturn = ConfigReader.GetConfigValue(exepath, "SF_OUT", false);
                            }
                            else
                            {
                                emes = ConfigReader.GetConfigValue(exepath, "SF_IN_PATH", false);
                                emesreturn = ConfigReader.GetConfigValue(exepath, "SF_OUT_PATH", false);
                            }
                        }
                        Dictionary<string, string> dict = new Dictionary<string, string>();
                        dict.Add(emes, emesreturn);
                        qd.Add(item.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑, dict);
                    }
                }
                if (item.bz步驟信息.bzlx步驟類型 == JobType.VisualInspectionBlemish)
                {
                    Dictionary<string, string> dict = new Dictionary<string, string>();
                    dict.Add("目視檢查黑印", item.EMESReturnPath);
                    qd.Add("目視檢查黑印", dict);
                }
            }
            return qd;
        }
        private void 更改拋值路徑_Load(object sender, EventArgs e)
        {
            _tempdict = 得到測試程式清單();
            int yPos = 35;
            foreach (var kvp in _tempdict)
            {
                // 添加程序路径标签
                Label lb = new Label
                {
                    Text = kvp.Key,
                    Name = "lb_" + kvp.Key.GetHashCode(),
                    Location = new Point(20, yPos),
                    Size = new Size(500, 20),
                    Visible = true
                };
                this.Controls.Add(lb);
                // 添加输入路径文本框
                TextBox inputTb = new TextBox
                {
                    Name = "in_" + kvp.Key.GetHashCode(),
                    Text = kvp.Value.Keys.FirstOrDefault(),
                    Location = new Point(520, yPos),
                    Size = new Size(250, 20),
                    Visible = true,
                    Tag = kvp.Key // 存储程序路径
                };
                inputTb.TextChanged += TextBox_TextChanged;
                this.Controls.Add(inputTb);
                _inputTextBoxes.Add(inputTb);
                // 添加输出路径文本框
                TextBox outputTb = new TextBox
                {
                    Name = "out_" + kvp.Key.GetHashCode(),
                    Text = kvp.Value.Values.FirstOrDefault(),
                    Location = new Point(520, yPos + 30),
                    Size = new Size(250, 20),
                    Visible = true,
                    Tag = kvp.Key // 存储程序路径
                };
                outputTb.TextChanged += TextBox_TextChanged;
                this.Controls.Add(outputTb);
                _outputTextBoxes.Add(outputTb);
                // 保存程序路径
                _programPaths.Add(kvp.Key);
                yPos += 60;
            }
            // 添加确定按钮
            Button nbt = new Button
            {
                Text = "确定",
                Name = "btnOK",
                Location = new Point(540, yPos + 20),
                Size = new Size(200, 40),
                Visible = true
            };
            nbt.Click += nbtclicked;
            this.Controls.Add(nbt);
            // 调整窗体大小
            this.Height = yPos + 100;
            this.Width = 800;
        }
        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            TextBox textBox = sender as TextBox;
            if (textBox == null) return;
            string programPath = textBox.Tag as string;
            if (string.IsNullOrEmpty(programPath)) return;
            // 获取当前文本框的值
            string newValue = textBox.Text;
            // 更新字典中的值
            if (_tempdict.ContainsKey(programPath))
            {
                Dictionary<string, string> pathDict = _tempdict[programPath];
                if (textBox.Name.StartsWith("in_"))
                {
                    // 更新输入路径
                    string oldKey = pathDict.Keys.FirstOrDefault();
                    if (!string.IsNullOrEmpty(oldKey))
                    {
                        pathDict.Remove(oldKey);
                        pathDict.Add(newValue, pathDict.Values.FirstOrDefault());
                    }
                }
                else if (textBox.Name.StartsWith("out_"))
                {
                    // 更新输出路径
                    string key = pathDict.Keys.FirstOrDefault();
                    if (!string.IsNullOrEmpty(key))
                    {
                        pathDict[key] = newValue;
                    }
                    if (_tempdict.ContainsKey("目視檢查黑印"))
                    {
                        for (int i = 0; i < _Mylist.Count; i++)
                        {
                            if (_Mylist[i].bz步驟信息.bzlx步驟類型 == JobType.VisualInspectionBlemish)
                            {
                                SaveFile ssf = _Mylist[i].Clone();
                                ssf.EMESReturnPath = newValue;
                                _Mylist = _Mylist.RemoveAt(i);
                                _Mylist = _Mylist.Insert(i, ssf);
                            }
                        }
                    }
                }
            }
        }
        private void nbtclicked(object sender, EventArgs e)
        {
            // 应用所有更改到配置文件
            foreach (var programPath in _programPaths)
            {
                if (_tempdict.ContainsKey(programPath))
                {
                    var pathDict = _tempdict[programPath];
                    string inputPath = pathDict.Keys.FirstOrDefault();
                    string outputPath = pathDict.Values.FirstOrDefault();
                    if (programPath.Equals("目視檢查黑印"))
                        continue;
                    string setuppath = PathHelper.GetParentDirectoryWithTrailingSeparator(programPath);
                    string configFile = setuppath + "SW_Setup.set";
                    if (!File.Exists(configFile))
                    {
                        configFile = setuppath + "CamMicTest.ini";
                    }
                    if (!File.Exists(configFile))
                    {
                        configFile = setuppath + "setting.ini";
                    }
                    if (!File.Exists(configFile))
                    {
                        configFile = setuppath + "config.ini";
                    }
                    if (!File.Exists(configFile))
                    {
                        continue;
                    }
                    if (!File.Exists(configFile))
                    {
                        MessageBox.Show($"配置文件不存在: ".Gettext() + configFile, "错误".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                        continue;
                    }
                    // 更新输入路径
                    if (configFile.Contains("mic"))
                    {
                        ConfigReader.SetConfigValue(configFile, "MES_SN_FilePath", inputPath, true, false);
                    }
                    else if (configFile.Contains("FW"))
                    {
                        if (ConfigReader.GetConfigValue(configFile, "SF_IN", false) != null)
                        {
                            ConfigReader.SetConfigValue(configFile, "SF_IN", inputPath, true, false);
                        }
                        else
                        {
                            ConfigReader.SetConfigValue(configFile, "SF_IN_PATH", inputPath, true, false);
                        }
                    }
                    else
                    {
                        ConfigReader.SetConfigValue(configFile, "Shopfloor_Input_Path", inputPath, true, false);
                    }
                    // 更新输出路径
                    if (configFile.Contains("mic"))
                    {
                        ConfigReader.SetConfigValue(configFile, "MES_LOG_FilePath", outputPath, true, false);
                    }
                    else if (configFile.Contains("FW"))
                    {
                        if (ConfigReader.GetConfigValue(configFile, "SF_IN", false) != null)
                        {
                            ConfigReader.SetConfigValue(configFile, "SF_OUT", outputPath, true, false);
                        }
                        else
                        {
                            ConfigReader.SetConfigValue(configFile, "SF_OUT_PATH", outputPath, true, false);
                        }
                    }
                    else
                    {
                        ConfigReader.SetConfigValue(configFile, "Shopfloor_Output_Path", outputPath, true, false);
                    }
                }
            }
            MessageBox.Show("所有路径已更新成功!".Gettext(), "完成".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}