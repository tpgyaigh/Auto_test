using Auto_Test.Configuration;
using Auto_Test.Services;
using Auto_Test.Theme;
using Auto_Test.基礎設施;
using Auto_Test.自動化;
using Auto_Test.輔助工具;
using Auto_Test.輔助類;
using DirectShowLib;
using HalconDotNet;
using MediatR;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    public partial class 節點編輯對話框 : Form
    {
        private 放大鏡 我的放大機;
        public string 節點標題 { get; private set; }
        public JobType 動作類型 { get; private set; }
        public int 節點ID { get; private set; }
        public string UI標題 { get; private set; }
        private string nowlabel = string.Empty;
        public List<輸出引線> 輸出引線們 { private set; get; } = new List<輸出引線>();
        public SaveFile NowWindow = new SaveFile();
        private TextBox txt標題;
        private Button btn確定;
        private Label lbl標題;
        private Label lbl動作類型;
        private ComboBox combox動作類型;
        private Panel ControlPanel;
        private Button btn取消;
        private Button btn抓取UI; // 类级别的按钮引用
        private Label lblUI標題; // 显示UI标题的标签
        private Button btn抓取NG; // 类级别的按钮引用
        private Label lblUI標題NG; // 显示UI标题的标签
        PictureBox pb;
        public RichTextBox rtb区域信息 { get; private set; }
        Label lblUI標題cs;

        SaveFile Backupsaverfile = new SaveFile();
        private Label label1;
        private CheckBox FWcheckBox;
        LinkedList<節點結構> thislist = new LinkedList<節點結構>();
        private IntPtr hwind;
        private HTuple _hid;
        private bool isCapture = false;
        private readonly IMediator _mediator;
        private bool isngsnap = false;
        private List<SaveFile> Mylist;
        public 節點編輯對話框(List<SaveFile> mylist, LinkedList<節點結構> list, 節點結構 節點, IntPtr hwindowid, HTuple hid)
        {
            Mylist = mylist;
            _hid = hid;
            hwind = hwindowid;
            節點標題 = 節點.節點內容;
            動作類型 = 節點.動作類型;
            UI標題 = 節點.UI標題;
            節點ID = 節點.節點ID;
            thislist = list;
            if (節點.當前動作 != null)
                NowWindow = 節點.當前動作.Clone();
            _mediator = ServiceFactory.GetMediator();
            InitializeComponent();
            // 添加 Shown 事件处理
            this.Shown += 節點編輯對話框_Shown;
            // 初始化FWcheckBox
            if (NowWindow != null && NowWindow.bz步驟信息 != null)
            {
                FWcheckBox.Checked = NowWindow.bz步驟信息.fw復位標識;
            }
            var displayList = Extentions.GetJobTypeDisplayList();
            foreach (var item in displayList)
            {
                combox動作類型.Items.Add(item.Gettext());
            }
            txt標題.Text = 節點標題.Gettext();
            combox動作類型.SelectedIndex = combox動作類型.Items.IndexOf(動作類型.GetChineseDescription().Gettext());
            // 添加窗口关闭事件处理
            this.FormClosing += 節點編輯對話框_FormClosing;
            SystemLanguage.Instance.Init每個控件(this);
        }
        [System.Security.Permissions.PermissionSet(System.Security.Permissions.SecurityAction.Demand, Name = "FullTrust")]
        protected override void WndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case 0x0312: // WM_HOTKEY
                    if (m.WParam.ToInt32() == 247696414) // F4
                    {
                        if (NowWindow.bz步驟信息.bzlx步驟類型 == JobType.RecordKeyMouse || Form1.RecordKeyboard == true)
                        {
                            if (!isRecording)
                            {
                                FloatingBubble.Show("錄製開始".Gettext());
                                recorder.StartRecording();
                                isRecording = true;
                            }
                            else
                            {
                                recorder.StopRecording();
                                NowWindow.js鍵鼠錄製list = recorder._recordedEvents;
                                FloatingBubble.Show("錄製完成".Gettext());
                                isRecording = false;
                                Form1.RecordKeyboard = false;
                            }
                        }
                    }
                    break;
            }
            base.WndProc(ref m);
        }
        private void 節點編輯對話框_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 退出抓取模式，反注册鼠标钩子
            if (isSnapMode)
            {
                ExitSnapMode(null);
            }
            // 反注册F4热键
            winapi.UnregisterHotKey(this.Handle, 247696414);
            // 重新注册Form1的F4热键
            foreach (Form form in System.Windows.Forms.Application.OpenForms)
            {
                if (form is Form1)
                {
                    winapi.RegisterHotKey(form.Handle, 247696414, 0, Keys.F4);
                    break;
                }
            }
        }
        private void InitializeComponent()
        {
            this.lbl標題 = new System.Windows.Forms.Label();
            this.txt標題 = new System.Windows.Forms.TextBox();
            this.lbl動作類型 = new System.Windows.Forms.Label();
            this.btn確定 = new System.Windows.Forms.Button();
            this.btn取消 = new System.Windows.Forms.Button();
            this.combox動作類型 = new System.Windows.Forms.ComboBox();
            this.ControlPanel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.FWcheckBox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // lbl標題
            // 
            this.lbl標題.Location = new System.Drawing.Point(20, 20);
            this.lbl標題.Name = "lbl標題";
            this.lbl標題.Size = new System.Drawing.Size(80, 23);
            this.lbl標題.TabIndex = 0;
            this.lbl標題.Text = "節點標題:".Gettext();
            this.lbl標題.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt標題
            // 
            this.txt標題.Location = new System.Drawing.Point(110, 22);
            this.txt標題.Name = "txt標題";
            this.txt標題.Size = new System.Drawing.Size(250, 21);
            this.txt標題.TabIndex = 1;
            // 
            // lbl動作類型
            // 
            this.lbl動作類型.Location = new System.Drawing.Point(20, 49);
            this.lbl動作類型.Name = "lbl動作類型";
            this.lbl動作類型.Size = new System.Drawing.Size(80, 23);
            this.lbl動作類型.TabIndex = 2;
            this.lbl動作類型.Text = "動作類型:".Gettext();
            this.lbl動作類型.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn確定
            // 
            this.btn確定.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.btn確定.Location = new System.Drawing.Point(77, 398);
            this.btn確定.Name = "btn確定";
            this.btn確定.Size = new System.Drawing.Size(75, 30);
            this.btn確定.TabIndex = 6;
            this.btn確定.Text = "確定".Gettext();
            this.btn確定.Click += new System.EventHandler(this.btn確定_Click_1);
            // 
            // btn取消
            // 
            this.btn取消.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btn取消.Location = new System.Drawing.Point(285, 398);
            this.btn取消.Name = "btn取消";
            this.btn取消.Size = new System.Drawing.Size(75, 30);
            this.btn取消.TabIndex = 7;
            this.btn取消.Text = "取消".Gettext();
            // 
            // combox動作類型
            // 
            this.combox動作類型.DropDownHeight = 420;
            this.combox動作類型.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.combox動作類型.FormattingEnabled = true;
            this.combox動作類型.IntegralHeight = false;
            this.combox動作類型.Location = new System.Drawing.Point(110, 51);
            this.combox動作類型.Name = "combox動作類型";
            this.combox動作類型.Size = new System.Drawing.Size(250, 20);
            this.combox動作類型.TabIndex = 8;
            this.combox動作類型.SelectedIndexChanged += new System.EventHandler(this.ActionCombobox_Changed);
            // 
            // ControlPanel
            // 
            this.ControlPanel.Location = new System.Drawing.Point(1, 102);
            this.ControlPanel.Name = "ControlPanel";
            this.ControlPanel.Size = new System.Drawing.Size(449, 290);
            this.ControlPanel.TabIndex = 9;
            // 
            // label1
            // 
            this.label1.Location = new System.Drawing.Point(20, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(80, 23);
            this.label1.TabIndex = 2;
            this.label1.Text = "復位動作:".Gettext();
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FWcheckBox
            // 
            this.FWcheckBox.AutoSize = true;
            this.FWcheckBox.Location = new System.Drawing.Point(110, 80);
            this.FWcheckBox.Name = "FWcheckBox";
            this.FWcheckBox.Size = new System.Drawing.Size(72, 16);
            this.FWcheckBox.TabIndex = 10;
            this.FWcheckBox.Text = "復位動作".Gettext();
            this.FWcheckBox.UseVisualStyleBackColor = true;
            this.FWcheckBox.CheckedChanged += new System.EventHandler(this.FWcheckBox_CheckedChanged);
            // 
            // 節點編輯對話框
            // 
            this.AcceptButton = this.btn確定;
            this.CancelButton = this.btn取消;
            this.ClientSize = new System.Drawing.Size(463, 462);
            this.Controls.Add(this.FWcheckBox);
            this.Controls.Add(this.ControlPanel);
            this.Controls.Add(this.combox動作類型);
            this.Controls.Add(this.lbl標題);
            this.Controls.Add(this.txt標題);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lbl動作類型);
            this.Controls.Add(this.btn確定);
            this.Controls.Add(this.btn取消);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "節點編輯對話框";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "編輯節點".Gettext();
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.節點編輯對話框_FormClosing_1);
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        private void btn確定_Click_1(object sender, EventArgs e)
        {
            節點標題 = txt標題.Text;
            動作類型 = combox動作類型.Text.GetJobtype();
            JobType jb = 動作類型;
            string 程序名字 = "無";
            switch (jb.ToString())
            {
                case "Relay_Action":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "Delay":
                    {
                        程序名字 = "延遲";
                    }
                    break;
                case "OpenCameraforScanning":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "ToJiepi":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "GetWeight":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "SetZero":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "JudgeWeightIsHave":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "JudgeWeightIsZero":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "SFisDone":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "CheckCoverisOpen":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "CheckMicrophone":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "SerialOrder":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "JudgeScan":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "CheckUSBDriverInstallation":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
                case "InputBarcodeToTextBox":
                    {
                        程序名字 = "繼電器操作及其他";
                    }
                    break;
            }
            UI標題 = 程序名字 == "無" ? NowWindow.kj控件信息字典?.FirstOrDefault().Value?.CK窗口?.BT標題 : 程序名字;
            if (動作類型 != JobType.StepOver)
            {
                輸出引線 yx = new 輸出引線();
                yx.輸出到哪個節點ID = 節點ID + 1;
                yx.自身引線出發方向 = 引線方向.下;
                yx.輸出到的引線方向 = 引線方向.上;
                輸出引線們.Add(yx);
            }
            if (動作類型 == JobType.JumpToStep)
            {
                輸出引線 yx = new 輸出引線();
                yx.輸出到哪個節點ID = NowWindow.bz步驟信息.跳轉步驟序號;
                yx.自身引線出發方向 = 引線方向.下;
                yx.輸出到的引線方向 = 引線方向.右;
                輸出引線們.Add(yx);
            }
            else if (NowWindow.bz步驟信息.bzlx步驟類型 == JobType.JudgeTestResult)
            {
                if (NowWindow.bz步驟信息.cf重複次數 > 0 && NowWindow.bz步驟信息.cf需重複的步驟序號.Length > 0)
                {
                    輸出引線 fpyx = new 輸出引線();
                    fpyx.輸出到哪個節點ID = NowWindow.bz步驟信息.cf需重複的步驟序號[0];
                    fpyx.自身引線出發方向 = 引線方向.左;
                    fpyx.輸出到的引線方向 = 引線方向.左;
                    輸出引線們.Add(fpyx);
                }
                if (NowWindow.bz步驟信息.ngNG后下一步 != 999)
                {
                    輸出引線 fpyx = new 輸出引線();
                    fpyx.輸出到哪個節點ID = NowWindow.bz步驟信息.ngNG后下一步;
                    fpyx.自身引線出發方向 = 引線方向.右;
                    fpyx.輸出到的引線方向 = 引線方向.右;
                    輸出引線們.Add(fpyx);
                }
            }
            NowWindow.bt標題 = txt標題.Text;
            NowWindow.hv_handle = _hid;
            NowWindow.WindowID = hwind;
            if (NowWindow.白碼黑底)
            {
                HOperatorSet.SetDataCode2dParam(_hid, "polarity", "light_on_dark");
            }
            if (NowWindow.抑製反光)
            {
                HOperatorSet.SetDataCode2dParam(_hid, "contrast_tolerance", "high");
                HOperatorSet.SetDataCode2dParam(_hid, "default_parameters", "enhanced_recognition");
            }
            NowWindow.Mark_Verision = ConfigurationJiaoben.GetJiaoben辨识码();
        }
        private void 節點編輯對話框_Shown(object sender, EventArgs e)
        {
            // 如果是延迟步骤，设置文本框焦点
            if (NowWindow.bz步驟信息.bzlx步驟類型 == JobType.Delay)
            {
                // 查找延迟时间文本框
                TextBox tb = FindDelayTextBox(ControlPanel);
                if (tb != null)
                {
                    tb.Select();
                    tb.Focus();
                }
            }
        }
        // 递归查找延迟时间文本框
        private TextBox FindDelayTextBox(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox && ctrl.Location == new Point(10, 30))
                {
                    return (TextBox)ctrl;
                }
                TextBox child = FindDelayTextBox(ctrl);
                if (child != null)
                {
                    return child;
                }
            }
            return null;
        }
        private void ActionCombobox_Changed(object sender, EventArgs e)
        {
            switch (combox動作類型.Text.GetJobtype())
            {
                case JobType.Delay:
                    init延遲();
                    break;
                case JobType.JudgeSFOK:
                    initSF判斷是否已拋SF();
                    break;
                case JobType.Relay_Action:
                    init繼電器操作();
                    break;
                case JobType.FindWindow:
                    init查找窗口();
                    break;
                case JobType.CloseWindow:
                    init關閉窗口();
                    break;
                case JobType.PressButton:
                    init點擊按鈕();
                    break;
                case JobType.PressArea:
                    init點擊区域();
                    break;
                case JobType.FindArea:
                    init查找区域();
                    break;
                case JobType.JudgeTestResult:
                    init判斷測試結果();
                    break;
                case JobType.InputBarcodeToTextBox:
                    init輸入條碼到編輯框();
                    break;
                case JobType.TopWindow:
                    init置頂窗口();
                    break;
                case JobType.MoveWindow:
                    init移動窗口();
                    break;
                case JobType.VisualInspectionBlemish:
                    init目視檢查黑印();
                    break;
                case JobType.CheckUSBDriverInstallation:
                    init判斷USB驅動完成();
                    break;
                case JobType.RunProgram:
                    init運行程序();
                    break;
                case JobType.RecordKeyMouse:
                    init錄製鍵鼠動作();
                    break;
                case JobType.JudgeScan:
                    init判斷是否已掃碼();
                    break;
                case JobType.SerialOrder:
                    init執行串口命令();
                    break;
                case JobType.HighUPass:
                    init高電平則Pass();
                    break;
                case JobType.LowUPass:
                    init低電平則Pass();
                    break;
                case JobType.CheckMicrophone:
                    init檢測麥克風();
                    break;
                case JobType.CheckCoverisOpen:
                    init是否已開蓋();
                    break;
                case JobType.SFisDone:
                    initSF測試已完畢();
                    break;
                case JobType.JumpToStep:
                    init跳轉步驟();
                    break;
                case JobType.StepOver:
                    init步驟結束();
                    break;
                case JobType.CZBZ:
                    init稱重步驟();
                    break;
                case JobType.JudgeWeightIsZero:
                    init判斷秤上是空的();
                    break;
                case JobType.JudgeWeightIsHave:
                    init判斷秤上有產品();
                    break;
                case JobType.SetZero:
                    init稱重歸零();
                    break;
                case JobType.GetWeight:
                    init進行稱重();
                    break;
                case JobType.ToJiepi:
                    init拋條碼給一般測試();
                    break;
                case JobType.NoAction:
                    init無動作();
                    break;
                case JobType.OpenCameraforScanning:
                    init開啟相機掃碼();
                    break;
            }
            NowWindow.bz步驟信息.bzlx步驟類型 = combox動作類型.Text.GetJobtype();
        }
        #region 控件創建輔助方法
        private GroupBox CreateGroupBox(string title, int x, int y, int width, int height)
        {
            var gb = new GroupBox
            {
                Text = title,
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
            ControlPanel.Controls.Add(gb);
            return gb;
        }
        private Button CreateButton(string name, string text, int x, int y, int width, int height, EventHandler clickHandler = null)
        {
            var btn = new Button
            {
                Name = name,
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
            if (clickHandler != null)
                btn.Click += clickHandler;
            return btn;
        }
        private Label CreateLabel(string name, string text, int x, int y, int width, int height, Color? foreColor = null)
        {
            var lbl = new Label
            {
                Name = name,
                Text = text,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Font = ThemeConfig.Fonts.Label,
                ForeColor = foreColor ?? ThemeConfig.Colors.TextPrimary
            };
            return lbl;
        }
        private PictureBox CreatePictureBox(string name, int x, int y, int width, int height, PictureBoxSizeMode sizeMode = PictureBoxSizeMode.StretchImage)
        {
            var pb = new PictureBox
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(width, height),
                SizeMode = sizeMode
            };
            return pb;
        }
        private RichTextBox CreateRichTextBox(string name, int x, int y, int width, int height)
        {
            var rtb = new RichTextBox
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(width, height),
                Multiline = true
            };
            return rtb;
        }
        private ComboBox CreateComboBox(string name, int x, int y, int width, int height)
        {
            var cb = new ComboBox
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
            return cb;
        }
        private TextBox CreateTextBox(string name, int x, int y, int width, int height)
        {
            var tb = new TextBox
            {
                Name = name,
                Location = new Point(x, y),
                Size = new Size(width, height)
            };
            return tb;
        }
        private CheckBox CreateCheckBox(string name, string text, int x, int y)
        {
            var cb = new CheckBox
            {
                Name = name,
                Text = text,
                Location = new Point(x, y),
                AutoSize = true
            };
            return cb;
        }
        private void AddLabeledButtonToGroup(GroupBox gb, string btnName, string btnText, string lblName, string lblText, int btnX, int btnY, int lblX, int lblY, EventHandler clickHandler)
        {
            var btn = CreateButton(btnName, btnText, btnX, btnY, 100, 30, clickHandler);
            gb.Controls.Add(btn);
            var lbl = CreateLabel(lblName, lblText, lblX, lblY, 200, 20);
            gb.Controls.Add(lbl);
        }
        private void AddSnapControlsToGroup(GroupBox gb, string snapBtnName, string snapBtnText, string snapLblName, string snapLblText, int snapBtnX, int snapBtnY, int lblX, int lblY)
        {
            var snapBtn = CreateButton(snapBtnName, snapBtnText, snapBtnX, snapBtnY, 100, 30, Btn抓取UI_Click);
            snapBtn.Name = snapBtnName;
            gb.Controls.Add(snapBtn);
            var snapLbl = CreateLabel(snapLblName, snapLblText, lblX, lblY, 200, 20);
            gb.Controls.Add(snapLbl);
        }
        private void InitWindowSnapUI(string groupBoxTitle, string nodeTitle)
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox(groupBoxTitle, 10, 10, 420, 160);
            var windowTitle = NowWindow.kj控件信息字典?.ContainsKey("ok") == true
                ? (NowWindow.kj控件信息字典["ok"].CK窗口?.BT標題 ?? "未抓取窗口")
                : "未抓取窗口";
            AddSnapControlsToGroup(gb, "抓取窗口", "抓取窗口", "ui窗口", windowTitle, 10, 20, 120, 20);
            NowWindow.bt標題 = nodeTitle;
            txt標題.Text = NowWindow.bt標題;
        }
        private void InitLabeledTextBox(GroupBox gb, string labelText, string textBoxName, string initialValue,
            int labelX, int labelY, int textBoxX, int textBoxY, int width, Action<string> onTextChanged)
        {
            var lbl = CreateLabel("", labelText, labelX, labelY, width, 20);
            gb.Controls.Add(lbl);
            var txt = CreateTextBox(textBoxName, textBoxX, textBoxY, 100, 20);
            txt.Text = initialValue;
            if (onTextChanged != null)
                txt.TextChanged += (s, e) => onTextChanged(txt.Text);
            gb.Controls.Add(txt);
        }
        private void InitButtonWithLabel(GroupBox gb, string btnName, string btnText, string lblName, string lblText,
            int btnX, int btnY, int lblX, int lblY, EventHandler clickHandler)
        {
            var btn = CreateButton(btnName, btnText, btnX, btnY, 100, 30, clickHandler);
            gb.Controls.Add(btn);
            var lbl = CreateLabel(lblName, lblText, lblX, lblY, 200, 20, Color.Blue);
            gb.Controls.Add(lbl);
        }
        #endregion
        private void initSF判斷是否已拋SF()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("SF判斷是否已拋SF".Gettext(), 10, 10, 420, 200);
            var lblSFReturnPath = CreateLabel("lblSFReturnPath",
                  NowWindow.EMESReturnPath.IsnullorEmpty() ? "未選擇SF接收結果路徑" : NowWindow.EMESReturnPath,
                  140, 60, 260, 20, Color.Blue);
            var btnSFReturnPath = CreateButton("btnSFReturnPath", "選擇SF接收結果路徑".Gettext(), 10, 60, 120, 30, (s, e) =>
            {
                using (var dialog = new FolderBrowserDialog())
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        NowWindow.EMESReturnPath = dialog.SelectedPath;
                        lblSFReturnPath.Text = NowWindow.EMESReturnPath;
                    }
                }
            });
            gb.Controls.Add(btnSFReturnPath);
            gb.Controls.Add(lblSFReturnPath);
            var lblHint = CreateLabel("lblHint", "提示: 该功能会检查指定目录中是否有.txt文件，若没有则表示SF已抛出".Gettext(), 10, 100, 400, 40);
            gb.Controls.Add(lblHint);
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.SFisDone;
            NowWindow.bt標題 = "程式是否已拋SF";
            txt標題.Text = NowWindow.bt標題;
            節點標題 = txt標題.Text;
        }
        private void init查找窗口()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("查找窗口".Gettext(), 10, 10, 420, 160);
            btn抓取UI = CreateButton("抓取窗口", "抓取窗口".Gettext(), 10, 20, 100, 30, Btn抓取UI_Click);
            gb.Controls.Add(btn抓取UI);
            lblUI標題 = CreateLabel("ui窗口",
                NowWindow.kj控件信息字典?.ContainsKey("ok") == true ? NowWindow.kj控件信息字典["ok"].CK窗口.BT標題 ?? "未抓取窗口".Gettext() : "未抓取窗口".Gettext(),
                120, 20, 200, 20);
            nowlabel = "ui窗口";
            gb.Controls.Add(lblUI標題);
            NowWindow.bt標題 = "查找窗口";
            txt標題.Text = NowWindow.bt標題.Gettext();
        }
        private void init關閉窗口()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("關閉窗口".Gettext(), 10, 10, 420, 160);
            btn抓取UI = CreateButton("抓取窗口", "抓取窗口".Gettext(), 10, 20, 100, 30, Btn抓取UI_Click);
            gb.Controls.Add(btn抓取UI);
            lblUI標題 = CreateLabel("ui窗口",
                NowWindow.kj控件信息字典?.ContainsKey("ok") == true ? NowWindow.kj控件信息字典["ok"].CK窗口.BT標題 ?? "未抓取窗口".Gettext() : "未抓取窗口".Gettext(),
                120, 20, 200, 20);
            nowlabel = "ui窗口";
            gb.Controls.Add(lblUI標題);
            NowWindow.bt標題 = "關閉窗口";
            txt標題.Text = NowWindow.bt標題.Gettext();
        }
        private void init點擊按鈕()
        {
            ControlPanel.Controls.Clear();
            測試項清單 csx = new 測試項清單();
            csx.ShowDialog();
            節點標題 = "點擊: " + csx.測試項;
            txt標題.Text = 節點標題.Gettext();
            var gb = CreateGroupBox("點擊按鈕".Gettext(), 10, 10, 420, 120);
            var btn抓取UI窗口 = CreateButton("ui窗口", "抓取窗口顯示完畢,按鈕可點擊的圖片".Gettext(), 10, 20, 250, 20, (s, e) =>
            {
                isSnapMode = true;
                nowlabel = "ui窗口";
                isCapture = true;
                InstallMouseHook();
            });
            gb.Controls.Add(btn抓取UI窗口);
            var lblUI窗口 = CreateLabel("lblUI窗口",
                (NowWindow.kj控件信息字典?.ContainsKey("ok") == true) ? (NowWindow.kj控件信息字典["ok"].CK窗口?.BT標題 ?? "未抓取") : "未抓取窗口",
                260, 20, 250, 20, Color.Blue);
            lblUI窗口.AutoSize = false;
            gb.Controls.Add(lblUI窗口);
            var btnForLabel = CreateButton("zq1", "抓取按鈕點擊前顏色(點擊後顏色變化則點擊成功)".Gettext(), 10, 50, 280, 20, BTNSNAP_NG);
            gb.Controls.Add(btnForLabel);
            var btnForLabel_lable = CreateLabel("zq11",
                (NowWindow.kj控件信息字典?.ContainsKey("ng") == true) ? (NowWindow.kj控件信息字典["ng"].CK窗口?.BT標題 ?? "未抓取標籤") : "未抓取標籤",
                290, 50, 200, 20, Color.Blue);
            gb.Controls.Add(btnForLabel_lable);
            var btnForbtn = CreateButton("an1", "抓取按鈕UI".Gettext(), 10, 80, 100, 20, BTNSNAP);
            gb.Controls.Add(btnForbtn);
            var btnForbtn_lable = CreateLabel("an11",
                (NowWindow.kj控件信息字典?.ContainsKey("ok") == true) ? (NowWindow.kj控件信息字典["ok"].CK窗口?.BT標題 ?? "未抓取窗口") : "未抓取窗口",
                180, 80, 200, 20, Color.Blue);
            gb.Controls.Add(btnForbtn_lable);
            var gbNG = CreateGroupBox("放大鏡".Gettext(), 10, 140, 220, 160);
            pb = CreatePictureBox("pic1", 10, 10, 120, 120, PictureBoxSizeMode.StretchImage);
            gbNG.Controls.Add(pb);
            NowWindow.bt標題 = 節點標題;
        }
        private void BTNSNAP_NG(object sender, EventArgs e)
        {
            try
            {
                if (!isSnapMode)
                {
                    isSnapMode = true;
                    nowlabel = ((Button)sender).Name;
                    ((Button)sender).Text = "退出抓取模式";
                    isngsnap = true;
                    var cts = new CancellationTokenSource();
                    我的放大機 = new 放大鏡(cts.Token, pb, 5, 5f, 6, Color.Yellow);
                    我的放大機.Start();
                    InstallMouseHook();
                }
                else
                {
                    if (我的放大機 != null)
                        我的放大機.Stop();
                    ExitSnapMode(((Button)sender).Name);
                    ((Button)sender).Text = "抓取";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"抓取UI时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BTNSNAP(object sender, EventArgs e)
        {
            try
            {
                if (!isSnapMode)
                {
                    isngsnap = false;
                    isSnapMode = true;
                    nowlabel = ((Button)sender).Name;
                    ((Button)sender).Text = "退出抓取模式";
                    InstallMouseHook();
                }
                else
                {
                    ExitSnapMode(((Button)sender).Name);
                    ((Button)sender).Text = "抓取";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"抓取UI时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void init點擊区域()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("點擊区域".Gettext(), 10, 10, 420, 220);
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.PressArea;
            string istr = Interaction.InputBox("請輸入區域名字".Gettext(), "請輸入".Gettext(), "Start");
            if (string.IsNullOrEmpty(istr))
                return;
            NowWindow.bt標題 = "點擊" + istr + "區域";
            btn抓取UI = CreateButton("點擊開始獲取", "點擊開始獲取".Gettext(), 10, 20, 100, 30, Btn抓取UI_Click);
            gb.Controls.Add(btn抓取UI);
            rtb区域信息 = CreateRichTextBox("rtb区域信息", 10, 60, 400, 140);
            gb.Controls.Add(rtb区域信息);
            txt標題.Text = NowWindow.bt標題;
            節點標題 = txt標題.Text;
            // 添加截图
            string base64Image = NowWindow.kj控件信息字典["ok"].JTLJ截圖Base64;
            if (!string.IsNullOrEmpty(base64Image))
            {
                try
                {
                    // 使用UIZDGUI自動化工具从Base64恢复截图
                    using (Bitmap bitmap = UIZDGUI自動化工具.JQHY從Base64恢復截圖(base64Image))
                    {
                        // 转换为RTF格式
                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitmap.Save(ms, ImageFormat.Png);
                            byte[] imageBytes = ms.ToArray();
                            string rtfImage = @"{\rtf1{\pict\pngblip\picw" + bitmap.Width +
                                            @"\pich" + bitmap.Height +
                                            @"\picwgoal" + (bitmap.Width * 15) +
                                            @"\pichgoal" + (bitmap.Height * 15) +
                                            " " + BitConverter.ToString(imageBytes).Replace("-", "") + "}}";
                            // 插入到RichTextBox
                            rtb区域信息.Select(rtb区域信息.TextLength, 0);
                            rtb区域信息.SelectedRtf = rtfImage;
                            rtb区域信息.ScrollToCaret();
                        }
                    }
                }
                catch (Exception ex)
                {
                    rtb区域信息.AppendText($"无法显示截图: {ex.Message}");
                }
            }
        }
        private void init查找区域()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("查找区域".Gettext(), 10, 10, 420, 220);
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.FindArea;
            string istr = Interaction.InputBox("請輸入要查找的區域名字".Gettext(), "請輸入".Gettext(), "目標區域");
            if (string.IsNullOrEmpty(istr))
                return;
            NowWindow.bt標題 = "查找" + istr + "區域";
            btn抓取UI = CreateButton("btn抓取", "點擊開始獲取".Gettext(), 10, 20, 100, 30, (s, e) =>
            {
                try
                {
                    isCapture = true;
                    if (!isSnapMode)
                    {
                        isngsnap = false;
                        isSnapMode = true;
                        ((Button)s).Text = "退出抓取模式";
                        InstallMouseHook();
                    }
                    else
                    {
                        if (我的放大機 != null)
                            我的放大機.Stop();
                        ExitSnapMode(((Button)s).Name);
                        ((Button)s).Text = "抓取OK標籤";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"抓取UI时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            });
            gb.Controls.Add(btn抓取UI);
            rtb区域信息 = CreateRichTextBox("rtb区域信息", 10, 60, 400, 140);
            gb.Controls.Add(rtb区域信息);
            txt標題.Text = NowWindow.bt標題;
            節點標題 = txt標題.Text;
            string base64Image = NowWindow.窗口完成圖片;
            if (!string.IsNullOrEmpty(base64Image))
            {
                try
                {
                    using (Bitmap bitmap = UIZDGUI自動化工具.JQHY從Base64恢復截圖(base64Image))
                    {
                        using (MemoryStream ms = new MemoryStream())
                        {
                            bitmap.Save(ms, ImageFormat.Png);
                            byte[] imageBytes = ms.ToArray();
                            string rtfImage = @"{\rtf1{\pict\pngblip\picw" + bitmap.Width +
                                            @"\pich" + bitmap.Height +
                                            @"\picwgoal" + (bitmap.Width * 15) +
                                            @"\pichgoal" + (bitmap.Height * 15) +
                                            " " + BitConverter.ToString(imageBytes).Replace("-", "") + "}}";
                            rtb区域信息.Select(rtb区域信息.TextLength, 0);
                            rtb区域信息.SelectedRtf = rtfImage;
                            rtb区域信息.ScrollToCaret();
                        }
                    }
                }
                catch (Exception ex)
                {
                    rtb区域信息.AppendText($"无法显示截图: {ex.Message}");
                }
            }
        }
        private void init輸入條碼到編輯框()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("輸入條碼到編輯框".Gettext(), 10, 10, 420, 160);
            btn抓取UI = CreateButton("btn抓取", "點擊開始獲取".Gettext(), 10, 20, 100, 30, Btn抓取UI_Click);
            gb.Controls.Add(btn抓取UI);
            lblUI標題 = CreateLabel("lblUI標題",
                (NowWindow.kj控件信息字典?.ContainsKey("ok") == true) ? (NowWindow.kj控件信息字典["ok"].CK窗口?.BT標題 ?? "未抓取窗口") : "未抓取窗口",
                120, 20, 200, 20, Color.Blue);
            gb.Controls.Add(lblUI標題);
            txt標題.Text = "輸入條碼到編輯框".Gettext();
            節點標題 = "輸入條碼到編輯框";
        }
        private void init置頂窗口()
        {
            nowlabel = "ui窗口";
            InitWindowSnapUI("置頂窗口".Gettext(), "置頂窗口");
        }
        private void init移動窗口()
        {
            nowlabel = "ui窗口";
            InitWindowSnapUI("移動窗口".Gettext(), "移動窗口");
        }
        private void init目視檢查黑印()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("目視檢查黑印".Gettext(), 10, 10, 420, 160);
            var btnPIC = CreateButton("btnPIC", "選擇圖片路徑".Gettext(), 10, 20, 100, 30, BtnPicClick);
            gb.Controls.Add(btnPIC);
            lblUI標題 = CreateLabel("lblUI標題",
                NowWindow.hylj黑印路徑.IsnullorEmpty() ? "未選擇" : NowWindow.hylj黑印路徑,
                120, 20, 200, 20, Color.Blue);
            gb.Controls.Add(lblUI標題);
            var btnSF = CreateButton("btnSF", "選擇SF接收結果路徑".Gettext(), 10, 60, 100, 30, BtnSFClick);
            gb.Controls.Add(btnSF);
            lblUI標題NG = CreateLabel("lblUI標題NG",
                NowWindow.EMESReturnPath.IsnullorEmpty() ? "未選擇SF接收路徑" : NowWindow.EMESReturnPath,
                120, 60, 100, 20, Color.Blue);
            gb.Controls.Add(lblUI標題NG);
            NowWindow.bt標題 = "目視檢查黑印";
            txt標題.Text = NowWindow.bt標題.Gettext();
        }
        private void BtnSFClick(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            if (((Button)sender).Text == "選擇SF條碼路徑")
                dialog.Description = "選擇SF條碼路徑".Gettext();
            else
                dialog.Description = "請選擇SF接收結果的路徑".Gettext();
            dialog.ShowNewFolderButton = true;
            dialog.RootFolder = Environment.SpecialFolder.MyComputer;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                if (((Button)sender).Text == "選擇SF條碼路徑")
                {
                    NowWindow.EMESPath = dialog.SelectedPath;
                    // 查找SF條碼路徑标签并更新
                    foreach (Control control in ((Button)sender).Parent.Controls)
                    {
                        if (control is Label && control.Text.Contains("未選擇SF路徑"))
                        {
                            control.Text = NowWindow.EMESPath;
                            break;
                        }
                    }
                }
                else
                {
                    NowWindow.EMESReturnPath = dialog.SelectedPath;
                    // 查找SF接收結果路徑标签并更新
                    foreach (Control control in ((Button)sender).Parent.Controls)
                    {
                        if (control is Label && control.Text.Contains("未選擇SF接收結果路徑"))
                        {
                            control.Text = NowWindow.EMESReturnPath;
                            break;
                        }
                    }
                }
            }
        }
        private void BtnSFReturnPathClick(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "請選擇SF接收結果的路徑".Gettext();
            dialog.ShowNewFolderButton = true;
            dialog.RootFolder = Environment.SpecialFolder.MyComputer;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                NowWindow.EMESReturnPath = dialog.SelectedPath;
                // 查找SF接收結果路徑标签并更新
                foreach (Control control in ((Button)sender).Parent.Controls)
                {
                    if (control is Label && control.Text.Contains("未選擇SF接收結果路徑"))
                    {
                        control.Text = NowWindow.EMESReturnPath;
                        break;
                    }
                }
            }
        }
        private void BtnPicClick(object sender, EventArgs e)
        {
            FolderBrowserDialog dialog = new FolderBrowserDialog();
            dialog.Description = "請選擇圖片路徑".Gettext();
            dialog.ShowNewFolderButton = true;
            dialog.RootFolder = Environment.SpecialFolder.MyComputer;
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                NowWindow.hylj黑印路徑 = dialog.SelectedPath;
                lblUI標題.Text = NowWindow.hylj黑印路徑;
            }
        }
        private void init判斷USB驅動完成()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("判斷USB驅動完成".Gettext(), 10, 10, 420, 160);
            var btnSF = CreateButton("btnSF", "獲取驅動列表".Gettext(), 10, 20, 100, 30, BtnGetNAmes);
            gb.Controls.Add(btnSF);
            lblUI標題NG = CreateLabel("lblUI標題NG",
                NowWindow.驅動名字.IsnullorEmpty() ? "未設定" : NowWindow.驅動名字,
                120, 20, 100, 20, Color.Blue);
            gb.Controls.Add(lblUI標題NG);
            NowWindow.bt標題 = "判斷USB驅動完成_" + NowWindow.驅動名字;
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = txt標題.Text;
        }
        private void BtnGetNAmes(object sender, EventArgs e)
        {
            var cameraNames = new List<string>();
            DsDevice[] devices = DsDevice.GetDevicesOfCat(DirectShowLib.FilterCategory.VideoInputDevice);
            foreach (DsDevice device in devices)
            {
                cameraNames.Add(device.Name);
                device.Dispose(); // 释放设备资源
            }
            USB列表 usbwindow = new USB列表(cameraNames);
            if (usbwindow.ShowDialog() == DialogResult.OK)
            {
                string istr = Interaction.InputBox("請輸入驅動名字的關鍵字".Gettext(), "請輸入".Gettext(), usbwindow.usbsting);
                NowWindow.驅動名字 = istr;
                lblUI標題NG.Text = istr;
                NowWindow.bt標題 = "判斷USB驅動完成_" + NowWindow.驅動名字;
                txt標題.Text = NowWindow.bt標題.Gettext();
                節點標題 = txt標題.Text;
            }
        }
        private void init運行程序()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("運行程序".Gettext(), 10, 10, 420, 160);
            var btnSF = CreateButton("btnSF", "點擊瀏覽程序".Gettext(), 10, 20, 100, 30, Btn_Exepath);
            gb.Controls.Add(btnSF);
            string pathText = (NowWindow.kj控件信息字典?.FirstOrDefault().Value?.CK窗口 != null
                && !NowWindow.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑.IsnullorEmpty())
                ? NowWindow.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑 : "未設定";
            lblUI標題NG = CreateLabel("lblUI標題NG", pathText, 120, 20, 200, 20, Color.Blue);
            gb.Controls.Add(lblUI標題NG);
            NowWindow.bt標題 = "運行程序";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "運行程序";
        }
        private void Btn_Exepath(object sender, EventArgs e)
        {
            OpenFileDialog fd = new OpenFileDialog();
            fd.Title = "請選擇執行文件".Gettext();
            if (fd.ShowDialog() == DialogResult.OK)
            {
                NowWindow.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑 = fd.FileName;
                lblUI標題NG.Text = fd.FileName;
            }
        }
        private void init錄製鍵鼠動作()
        {
            ControlPanel.Controls.Clear();
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.RecordKeyMouse;
            var gb = CreateGroupBox("錄製鍵鼠動作".Gettext(), 10, 10, 420, 160);
            lblUI標題NG = CreateLabel("lblUI標題NG", "按下F4開始錄製鼠標,鍵盤, 錄製完畢後,再按下F4".Gettext(), 100, 20, 280, 20, Color.Blue);
            gb.Controls.Add(lblUI標題NG);
            NowWindow.bt標題 = "錄製鍵鼠動作";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "錄製鍵鼠動作";
            foreach (Form form in System.Windows.Forms.Application.OpenForms)
            {
                if (form is Form1)
                {
                    winapi.UnregisterHotKey(form.Handle, 247696414);
                    break;
                }
            }
            winapi.RegisterHotKey(this.Handle, 247696414, 0, Keys.F4);
            Form1.RecordKeyboard = true;
        }
        private void init判斷是否已掃碼()
        {
            ControlPanel.Controls.Clear();
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.JudgeScan;
            動作類型 = NowWindow.bz步驟信息.bzlx步驟類型;
            var gb = CreateGroupBox("判斷是否已掃碼".Gettext(), 10, 10, 420, 160);
            var btnSF = CreateButton("btnSF", "選擇SF條碼路徑".Gettext(), 10, 60, 100, 30, BtnSFClick);
            gb.Controls.Add(btnSF);
            lblUI標題NG = CreateLabel("lblUI標題NG",
                NowWindow.EMESPath.IsnullorEmpty() ? "未選擇SF路徑" : NowWindow.EMESPath,
                120, 60, 100, 20, Color.Blue);
            gb.Controls.Add(lblUI標題NG);
            NowWindow.bt標題 = "判斷是否已掃碼";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "判斷是否已掃碼";
        }
        private void init執行串口命令()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("執行串口命令".Gettext(), 10, 10, 420, 160);
            gb.Controls.Add(CreateLabel("lblCommand", "串口命令:".Gettext(), 10, 20, 100, 20));
            var txtCommand = CreateTextBox("txtCommand", 120, 20, 200, 20);
            txtCommand.Text = NowWindow.串口命令;
            txtCommand.TextChanged += (sender, e) => NowWindow.串口命令 = txtCommand.Text;
            gb.Controls.Add(txtCommand);
            gb.Controls.Add(CreateLabel("lblReturn", "串口返回:".Gettext(), 10, 60, 100, 20));
            var txtReturn = CreateTextBox("txtReturn", 120, 60, 200, 20);
            txtReturn.Text = NowWindow.串口返回;
            txtReturn.TextChanged += (sender, e) => NowWindow.串口返回 = txtReturn.Text;
            gb.Controls.Add(txtReturn);
            NowWindow.bt標題 = "執行串口命令";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "執行串口命令";
        }
        private void init高電平則Pass()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("高電平則Pass".Gettext(), 10, 10, 420, 160);
            var lblRelayInfo = CreateLabel("lblRelayInfo", "未選擇繼電器".Gettext(), 120, 20, 280, 30, Color.Blue);
            var btnRelay = CreateButton("btnRelay", "選擇繼電器".Gettext(), 10, 20, 100, 30, (sender, e) =>
            {
                繼電器類型 jdq = new 繼電器類型();
                jdq.ShowDialog();
                NowWindow.bz步驟信息.jdq繼電器序號 = jdq.序號;
                NowWindow.bz步驟信息.fw復位標識 = FWcheckBox.Checked;
                string actionText = jdq.動作 ? "斷開".Gettext() : "閉合".Gettext();
                lblRelayInfo.Text = $"選擇: {jdq.繼電器} (動作: {actionText}, 序號: {jdq.序號})";
            });
            gb.Controls.Add(btnRelay);
            gb.Controls.Add(lblRelayInfo);
            NowWindow.bt標題 = "高電平則Pass";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "高電平則Pass";
        }
        private void init低電平則Pass()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("低電平則Pass".Gettext(), 10, 10, 420, 160);
            var lblRelayInfo = CreateLabel("lblRelayInfo", "未選擇繼電器".Gettext(), 120, 20, 280, 30, Color.Blue);
            var btnRelay = CreateButton("btnRelay", "選擇繼電器".Gettext(), 10, 20, 100, 30, (sender, e) =>
            {
                繼電器類型 jdq = new 繼電器類型();
                jdq.ShowDialog();
                NowWindow.bz步驟信息.jdq繼電器序號 = jdq.序號;
                NowWindow.bz步驟信息.fw復位標識 = FWcheckBox.Checked;
                string actionText = jdq.動作 ? "斷開".Gettext() : "閉合".Gettext();
                lblRelayInfo.Text = $"選擇: {jdq.繼電器} (動作: {actionText}, 序號: {jdq.序號})";
            });
            gb.Controls.Add(btnRelay);
            gb.Controls.Add(lblRelayInfo);
            NowWindow.bt標題 = "低電平則Pass";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "低電平則Pass";
        }
        private void init檢測麥克風()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("檢測麥克風".Gettext(), 10, 10, 420, 160);
            gb.Controls.Add(CreateLabel("lblInfo", "麥克風檢測".Gettext(), 10, 20, 100, 20));
            NowWindow.Mic個數 = 1;
            NowWindow.bt標題 = "檢測麥克風";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "檢測麥克風";
        }
        private void init是否已開蓋()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("是否已開蓋".Gettext(), 10, 10, 420, 160);
            var txtOpenValue = CreateTextBox("txtOpenValue", 120, 20, 200, 20);
            txtOpenValue.Text = "0_0_1_0#";
            txtOpenValue.TextChanged += (sender, e) => NowWindow.串口返回 = txtOpenValue.Text;
            gb.Controls.Add(CreateLabel("lblOpenValue", "開蓋後返回值:".Gettext(), 10, 20, 100, 20));
            gb.Controls.Add(txtOpenValue);
            NowWindow.bt標題 = "是否已開蓋";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "是否已開蓋";
        }
        private void initSF測試已完畢()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("SF測試已完畢".Gettext(), 10, 10, 420, 200);
            var btnSFPath = CreateButton("btnSFPath", "選擇SF條碼路徑".Gettext(), 10, 20, 120, 30, BtnSFClick);
            gb.Controls.Add(btnSFPath);
            lblUI標題NG = CreateLabel("lblUI標題NG",
                NowWindow.EMESPath.IsnullorEmpty() ? "未選擇SF路徑" : NowWindow.EMESPath,
                140, 20, 260, 20, Color.Blue);
            gb.Controls.Add(lblUI標題NG);
            var btnSFReturnPath = CreateButton("btnSFReturnPath", "選擇SF接收結果路徑".Gettext(), 10, 60, 120, 30, BtnSFReturnPathClick);
            gb.Controls.Add(btnSFReturnPath);
            gb.Controls.Add(CreateLabel("lblSFReturnPath",
                NowWindow.EMESReturnPath.IsnullorEmpty() ? "未選擇SF接收結果路徑".Gettext() : NowWindow.EMESReturnPath,
                140, 60, 260, 20, Color.Blue));
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.SFisDone;
            NowWindow.bt標題 = "判讀SF測試是否完畢";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "判讀SF測試是否完畢";
        }
        private void init稱重步驟()
        {
            ControlPanel.Controls.Clear();
            CreateGroupBox("稱重步驟".Gettext(), 10, 10, 420, 160);
            NowWindow.bt標題 = "稱重步驟";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "稱重步驟";
        }
        private void init判斷秤上是空的()
        {
            ControlPanel.Controls.Clear();
            CreateGroupBox("判斷秤上是空的".Gettext(), 10, 10, 420, 160);
            NowWindow.bt標題 = "判斷秤上是空的";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "判斷秤上是空的";
        }
        private void init判斷秤上有產品()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("判斷秤上有產品".Gettext(), 10, 10, 420, 160);
            InitLabeledTextBox(gb, "最小重量警戒值:".Gettext(), "txtMinWeight", NowWindow.重量警戒值.ToString(),
                10, 20, 120, 20, 100, text =>
            {
                if (double.TryParse(text, out double value))
                    NowWindow.重量警戒值 = value;
            });
            InitLabeledTextBox(gb, "最大重量警戒值:".Gettext(), "txtMaxWeight", NowWindow.規格上限.ToString(),
                10, 60, 120, 60, 100, text =>
            {
                if (double.TryParse(text, out double value))
                    NowWindow.規格上限 = value;
            });
            NowWindow.bt標題 = "判斷秤上有產品";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "判斷秤上有產品";
        }
        private void init稱重歸零()
        {
            ControlPanel.Controls.Clear();
            CreateGroupBox("稱重歸零".Gettext(), 10, 10, 420, 160);
            NowWindow.bt標題 = "稱重歸零";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "稱重歸零";
        }
        private void init進行稱重()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("進行稱重".Gettext(), 10, 10, 420, 200);
            var txtMinWeight = CreateTextBox("txtMinWeight", 120, 20, 100, 20);
            txtMinWeight.Text = NowWindow.規格下限.ToString();
            txtMinWeight.TextChanged += (sender, e) =>
            {
                if (double.TryParse(txtMinWeight.Text, out double value))
                    NowWindow.規格下限 = value;
            };
            gb.Controls.Add(CreateLabel("lblMinWeight", "重量下限:".Gettext(), 10, 20, 100, 20));
            gb.Controls.Add(txtMinWeight);
            var txtMaxWeight = CreateTextBox("txtMaxWeight", 120, 60, 100, 20);
            txtMaxWeight.Text = NowWindow.規格上限.ToString();
            txtMaxWeight.TextChanged += (sender, e) =>
            {
                if (double.TryParse(txtMaxWeight.Text, out double value))
                    NowWindow.規格上限 = value;
            };
            gb.Controls.Add(CreateLabel("lblMaxWeight", "重量上限:".Gettext(), 10, 60, 100, 20));
            gb.Controls.Add(txtMaxWeight);
            var lblSFPath = CreateLabel("lblSFPath",
                NowWindow.EMESPath.IsnullorEmpty() ? "未選擇SF路徑" : NowWindow.EMESPath,
                120, 100, 260, 20, Color.Blue);
            var btnSFPath = CreateButton("btnSFPath", "選擇SF條碼路徑".Gettext(), 10, 100, 100, 30, (sender, e) =>
            {
                using (var dialog = new FolderBrowserDialog { Description = "選擇SF條碼路徑".Gettext(), ShowNewFolderButton = true, RootFolder = Environment.SpecialFolder.MyComputer })
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        NowWindow.EMESPath = dialog.SelectedPath;
                        lblSFPath.Text = NowWindow.EMESPath;
                    }
                }
            });
            gb.Controls.Add(btnSFPath);
            gb.Controls.Add(lblSFPath);
            var lblSFReturnPath = CreateLabel("lblSFReturnPath",
                NowWindow.EMESReturnPath.IsnullorEmpty() ? "未選擇SF接收結果路徑" : NowWindow.EMESReturnPath,
                120, 140, 260, 20, Color.Blue);
            var btnSFReturnPath = CreateButton("btnSFReturnPath", "選擇SF接收結果路徑".Gettext(), 10, 140, 100, 30, (sender, e) =>
            {
                using (var dialog = new FolderBrowserDialog { Description = "請選擇SF接收結果的路徑".Gettext(), ShowNewFolderButton = true, RootFolder = Environment.SpecialFolder.MyComputer })
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        NowWindow.EMESReturnPath = dialog.SelectedPath;
                        lblSFReturnPath.Text = NowWindow.EMESReturnPath;
                    }
                }
            });
            gb.Controls.Add(btnSFReturnPath);
            gb.Controls.Add(lblSFReturnPath);
            NowWindow.bt標題 = "進行稱重";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "進行稱重";
        }
        private void init拋條碼給一般測試()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("拋條碼給一般測試".Gettext(), 10, 10, 420, 160);
            var btnPath = CreateButton("btnPath", "選擇一般測試接收路徑".Gettext(), 10, 20, 100, 30, BtnPicClick);
            gb.Controls.Add(btnPath);
            lblUI標題 = CreateLabel("lblUI標題",
                NowWindow.hylj黑印路徑.IsnullorEmpty() ? "未選擇路徑" : NowWindow.hylj黑印路徑,
                120, 20, 200, 20, Color.Blue);
            gb.Controls.Add(lblUI標題);
            NowWindow.bt標題 = "拋條碼給一般測試";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "拋條碼給一般測試";
        }
        private void init無動作()
        {
            ControlPanel.Controls.Clear();
            CreateGroupBox("無動作".Gettext(), 10, 10, 420, 160);
            NowWindow.bt標題 = "無動作";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "無動作";
        }
        private void init開啟相機掃碼()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("開啟相機掃碼".Gettext(), 10, 10, 420, 200);
            var btnRelay = CreateButton("btnRelay", "選擇繼電器".Gettext(), 10, 20, 100, 30, null);
            var btnCamera = CreateButton("btnCamera", "選擇攝像頭".Gettext(), 10, 60, 100, 30, null);
            btn抓取UI = CreateButton("btn抓取UI", "抓取UI".Gettext(), 10, 100, 100, 30, Btn抓取UI_Click);
            var lblInfo = CreateLabel("lblInfo", "未選擇繼電器和攝像頭".Gettext(), 120, 20, 280, 80, Color.Blue);
            lblInfo.TextAlign = ContentAlignment.TopLeft;
            lblUI標題 = CreateLabel("lblUI標題",
                (NowWindow.kj控件信息字典?.ContainsKey("ok") == true) ? NowWindow.kj控件信息字典["ok"].HSWZ滑鼠位置顏色 : "未抓取窗口",
                120, 110, 280, 20, Color.Blue);
            lblUI標題NG = CreateLabel("lblUI標題NG",
                (NowWindow.kj控件信息字典?.ContainsKey("ng") == true) ? NowWindow.kj控件信息字典["ng"].HSWZ滑鼠位置顏色 : "未抓取NG標籤",
                120, 140, 280, 20, Color.Blue);
            btnRelay.Click += (sender, e) =>
            {
                繼電器類型 lx = new 繼電器類型();
                if (lx.ShowDialog() == DialogResult.OK)
                {
                    NowWindow.bz步驟信息.斷開繼電器 = lx.動作;
                    NowWindow.bz步驟信息.jdq繼電器序號 = lx.序號;
                    string relayAction = lx.動作 ? "斷開" : "閉合";
                    string cameraInfo = !string.IsNullOrEmpty(NowWindow.sxt攝像頭) ? $"攝像頭: {NowWindow.sxt攝像頭}" : "未選擇攝像頭";
                    lblInfo.Text = $"繼電器: {lx.繼電器} (動作: {relayAction}, 序號: {lx.序號})\n{cameraInfo}";
                }
            };
            btnCamera.Click += (sender, e) =>
            {
                攝像頭列表窗口 lb = new 攝像頭列表窗口();
                if (lb.ShowDialog() == DialogResult.OK)
                {
                    NowWindow.sxt攝像頭 = lb.camstr;
                    NowWindow.抑製反光 = lb.抑製反光;
                    NowWindow.白碼黑底 = lb.白碼黑底;
                    string relayInfo = NowWindow.bz步驟信息.jdq繼電器序號 > 0 ? $"繼電器序號: {NowWindow.bz步驟信息.jdq繼電器序號}" : "未選擇繼電器";
                    lblInfo.Text = $"{relayInfo}\n攝像頭: {lb.camstr}\n 白碼黑底: {lb.白碼黑底},抑製反光:{lb.抑製反光}";
                }
            };
            gb.Controls.Add(btnRelay);
            gb.Controls.Add(btnCamera);
            gb.Controls.Add(btn抓取UI);
            gb.Controls.Add(lblInfo);
            gb.Controls.Add(lblUI標題);
            gb.Controls.Add(lblUI標題NG);
            NowWindow.bt標題 = "開啟相機掃碼";
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = "開啟相機掃碼";
        }
        private void init跳轉步驟()
        {
            ControlPanel.Controls.Clear();
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.JumpToStep;
            FWcheckBox.Enabled = false;
            var gbNG = CreateGroupBox("跳轉參數".Gettext(), 10, 90, 420, 80);
            var tz跳轉步驟 = CreateTextBox("tz跳轉步驟", 10, 20, 100, 30);
            tz跳轉步驟.Text = NowWindow.bz步驟信息.跳轉步驟序號.ToString();
            tz跳轉步驟.TextChanged += (sender, e) =>
            {
                if (int.TryParse(tz跳轉步驟.Text, out int value))
                {
                    NowWindow.bz步驟信息.跳轉步驟序號 = value;
                    txt標題.Text = "跳轉步驟到:".Gettext() + tz跳轉步驟.Text;
                    節點標題 = txt標題.Text;
                    NowWindow.bt標題 = txt標題.Text;
                }
            };
            gbNG.Controls.Add(tz跳轉步驟);
            NowWindow.bt標題 = "跳轉步驟到:" + tz跳轉步驟.Text;
            txt標題.Text = NowWindow.bt標題.Gettext();
            節點標題 = txt標題.Text;
        }
        private void init步驟結束()
        {
            ControlPanel.Controls.Clear();
            txt標題.Text = "步驟結束".Gettext();
            NowWindow.bt標題 = "步驟結束";
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.StepOver;
            FWcheckBox.Enabled = false;
        }
        private void init繼電器操作()
        {
            ControlPanel.Controls.Clear();
            var gb = CreateGroupBox("繼電器操作", 10, 10, 420, 160);
            var lblRelayInfo = CreateLabel("lblRelayInfo", "未選擇繼電器", 120, 20, 280, 30, Color.Blue);
            var btnRelay = CreateButton("btnRelay", "選擇繼電器", 10, 20, 100, 30, (sender, e) =>
            {
                繼電器類型 jdq = new 繼電器類型();
                jdq.ShowDialog();
                NowWindow.bt標題 = jdq.繼電器;
                NowWindow.bz步驟信息.bzlx步驟類型 = JobType.Relay_Action;
                NowWindow.bz步驟信息.jdq繼電器序號 = jdq.序號;
                NowWindow.bz步驟信息.fw復位標識 = FWcheckBox.Checked;
                NowWindow.bz步驟信息.斷開繼電器 = jdq.動作 ? true : false;
                string actionText = jdq.動作 ? "斷開" : "閉合";
                節點標題 = jdq.繼電器 + "_" + actionText + ":" + jdq.序號;
                txt標題.Text = 節點標題.Gettext();
                lblRelayInfo.Text = $"選擇: {jdq.繼電器} (動作: {actionText}, 序號: {jdq.序號})";
            });
            gb.Controls.Add(btnRelay);
            gb.Controls.Add(lblRelayInfo);
        }
        private void init延遲()
        {
            ControlPanel.Controls.Clear();
            var gbNG = CreateGroupBox("延時參數".Gettext(), 10, 90, 420, 80);
            var tb = CreateTextBox("tb", 10, 30, 100, 30);
            tb.Text = "1500";
            tb.TextChanged += (sender, e) =>
            {
                if (int.TryParse(tb.Text, out int value))
                {
                    NowWindow.bz步驟信息.ms秒數 = value;
                    txt標題.Text = "延時:".Gettext() + tb.Text + "毫秒".Gettext();
                }
            };
            gbNG.Controls.Add(tb);
            var ltb = CreateLabel("ltb", "毫秒".Gettext(), 120, 30, 100, 30);
            gbNG.Controls.Add(ltb);
            NowWindow.bz步驟信息.ms秒數 = tb.Text.toint();
            NowWindow.bt標題 = "延時:" + tb.Text + "毫秒";
            txt標題.Text = NowWindow.bt標題;
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.Delay;
            節點標題 = txt標題.Text;
        }
        private void init判斷測試結果()
        {
            ControlPanel.Controls.Clear();
            測試項清單 csx = new 測試項清單();
            csx.ShowDialog();
            節點標題 = "判讀: " + csx.測試項;
            txt標題.Text = 節點標題.Gettext();
            NowWindow.bz步驟信息.bzlx步驟類型 = JobType.JudgeTestResult;
            var gbPass = CreateGroupBox("Pass", 10, 10, 300, 60);
            var gbNG = CreateGroupBox("NG", 10, 70, 300, 60);
            var gbRejudge = CreateGroupBox("复判".Gettext(), 10, 130, 300, 100);
            var gbNGJump = CreateGroupBox("NG后跳转".Gettext(), 10, 230, 300, 100);
            var gbMagnifier = CreateGroupBox("放大鏡".Gettext(), 320, 10, 220, 320);
            pb = CreatePictureBox("pic1", 10, 10, 60, 60, PictureBoxSizeMode.StretchImage);
            gbMagnifier.Controls.Add(pb);
            // 将已有的控件放入Pass GroupBox
            var lblControlName = CreateLabel("an11",
                  (NowWindow.kj控件信息字典?.ContainsKey("ok") == true && NowWindow.kj控件信息字典["ok"].HSWZ滑鼠位置顏色 != null) ? "控件名稱" : "未抓取",
                  120, 45, 200, 20, Color.Green);
            lblControlName.Visible = true;
            gbPass.Controls.Add(lblControlName);
            lblUI標題 = CreateLabel("zq11",
                (NowWindow.kj控件信息字典?.ContainsKey("ok") == true && NowWindow.kj控件信息字典["ok"].HSWZ滑鼠位置顏色 != null) ? NowWindow.kj控件信息字典["ok"].HSWZ滑鼠位置顏色 : "未抓取",
                120, 20, 200, 20, Color.Blue);
            lblUI標題.Visible = true;
            gbPass.Controls.Add(lblUI標題);
            btn抓取UI = CreateButton("an1", "抓取OK標籤".Gettext(), 10, 20, 100, 30, Btn抓取UI_Click);
            gbPass.Controls.Add(btn抓取UI);
            var lblNGColor = CreateLabel("zq1", "未抓取", 120, 20, 200, 20, Color.Blue);
            lblNGColor.Visible = true;
            gbNG.Controls.Add(lblNGColor);
            btn抓取NG = CreateButton("ng1", "抓取NG標籤".Gettext(), 10, 20, 100, 30, Btn抓取NG_Click);
            gbNG.Controls.Add(btn抓取NG);
            var btnRejudge = CreateButton("btnRejudge", "选择复判次数".Gettext(), 10, 20, 100, 30, null);
            gbRejudge.Controls.Add(btnRejudge);
            var lblRejudgeResult = CreateLabel("lblRejudgeResult", "复判次数: " + NowWindow.bz步驟信息.cf重複次數.ToString(), 120, 20, 150, 20, Color.Blue);
            gbRejudge.Controls.Add(lblRejudgeResult);
            btnRejudge.Click += (sender, e) =>
            {
                復判次數選擇 fpwd = new 復判次數選擇();
                fpwd.ShowDialog();
                NowWindow.bz步驟信息.cf重複次數 = fpwd.times;
                lblRejudgeResult.Text = "复判次数: " + NowWindow.bz步驟信息.cf重複次數.ToString();
                if (fpwd.times > 0)
                {
                    // 从thislist中提取SaveFile对象并转换为ImmutableList<SaveFile>
                    List<SaveFile> saveFiles = new List<SaveFile>();
                    foreach (var 節點 in Mylist)
                    {
                        if (節點 != null)
                        {
                            saveFiles.Add(節點);
                        }
                    }
                    List<SaveFile> immutableSaveFiles = saveFiles.ToList();
                    // 选择复判步骤
                    當前腳本顯示選擇 dqwd = new 當前腳本顯示選擇(immutableSaveFiles);
                    dqwd.ShowDialog();
                    NowWindow.bz步驟信息.cf需重複的步驟序號 = dqwd.steps;
                    if (dqwd.steps == null)
                        return;
                    // 更新复判步骤显示
                    if (lblUI標題cs != null)
                    {
                        lblUI標題cs.Text = string.Join(",", dqwd.steps);
                    }
                }
            };
            // NG后跳转 GroupBox 内容
            var btnNGJump = CreateButton("btnNGJump", "设置NG后跳转".Gettext(), 10, 20, 100, 30, null);
            gbNGJump.Controls.Add(btnNGJump);
            var lblNGJumpResult = CreateLabel("lblNGJumpResult",
                NowWindow.bz步驟信息.ngNG后下一步 == 999 ? "未设置跳转" : "跳转到: " + NowWindow.bz步驟信息.ngNG后下一步.ToString(),
                120, 20, 200, 20, Color.Blue);
            gbNGJump.Controls.Add(lblNGJumpResult);
            btnNGJump.Click += (sender, e) =>
            {
                string istr = Interaction.InputBox("NG后跳转到哪一步", "请输入", Mylist.Count.ToString());
                if (istr.IsnullorEmpty())
                {
                    NowWindow.bz步驟信息.ngNG后下一步 = 999;
                    lblNGJumpResult.Text = "未设置跳转";
                }
                else
                {
                    NowWindow.bz步驟信息.ngNG后下一步 = istr.toint();
                    lblNGJumpResult.Text = "跳转到: " + istr;
                }
            };
            var btnBadMode = CreateButton("btnBadMode", "输入不良模式".Gettext(), 15, 220, 100, 30, (sender, e) =>
            {
                string istr = Interaction.InputBox("请输入不良模式", "请输入", this.Text);
                if (istr.IsnullorEmpty())
                    istr = Interaction.InputBox("不能為空,请输入不良模式!!!!", "请输入", this.Text);
                NowWindow.bt標題 = "判讀:" + istr;
                txt標題.Text = "判讀:".Gettext() + istr;
                節點標題 = "判讀:" + istr;
            });
            ControlPanel.Controls.Add(btnBadMode);
            lblUI標題NG = CreateLabel("lblUI標題NG",
                (NowWindow.kj控件信息字典?.ContainsKey("ng") == true) ? NowWindow.kj控件信息字典["ng"].HSWZ滑鼠位置顏色 : "未抓取NG標籤",
                120, 20, 200, 20, Color.Blue);
            gbNG.Controls.Add(lblUI標題NG);
            var 選擇復判序號 = CreateButton("選擇復判序號", "選擇復判步驟".Gettext(), 10, 60, 100, 30, Btn選擇復判步驟);
            gbRejudge.Controls.Add(選擇復判序號);
            lblUI標題cs = CreateLabel("lblUI標題cs",
                NowWindow.bz步驟信息.cf需重複的步驟序號?.Length > 0 ? string.Join(",", NowWindow.bz步驟信息.cf需重複的步驟序號) : "無",
                120, 60, 250, 20, Color.Blue);
            gbRejudge.Controls.Add(lblUI標題cs);
            var tz跳轉步驟 = CreateTextBox("tz跳轉步驟", 10, 20, 100, 30);
            tz跳轉步驟.Text = NowWindow.bz步驟信息.ngNG后下一步.ToString();
            tz跳轉步驟.TextChanged += tz步驟變化;
            gbNGJump.Controls.Add(tz跳轉步驟);
        }
        private void tz步驟變化(object sender, EventArgs e)
        {
            NowWindow.bz步驟信息.ngNG后下一步 = ((TextBox)sender).Text.ToString().toint();
        }
        private void Btn選擇復判步驟(object sender, EventArgs e)
        {
            if (NowWindow.bz步驟信息.cf重複次數 > 0)
            {
                ImmutableList<SaveFile> slist = thislist.Select(t => t.當前動作).ToImmutableList();
                if (slist.Count > 0 && slist[0] != null)
                {
                    當前腳本顯示選擇 dqwd = new 當前腳本顯示選擇(Mylist);
                    dqwd.ShowDialog();
                    NowWindow.bz步驟信息.cf需重複的步驟序號 = dqwd.steps;
                    if (dqwd.steps == null)
                        return;
                    lblUI標題cs.Text = string.Join(",", dqwd.steps);
                }
            }
        }
        private void fu復判變化(object sender, EventArgs e)
        {
            NowWindow.bz步驟信息.cf重複次數 = ((ComboBox)sender).SelectedIndex == 0 ? 999 : ((ComboBox)sender).SelectedIndex;
        }
        private void Btn抓取NG_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isSnapMode)
                {
                    isngsnap = true;
                    isSnapMode = true;
                    ((Button)sender).Text = "退出抓取模式";
                    var cts = new CancellationTokenSource();
                    if (pb != null)
                    {
                        我的放大機 = new 放大鏡(cts.Token, pb, 5, 5f, 6, Color.Yellow);
                        我的放大機.Start();
                    }
                    InstallMouseHook();
                }
                else
                {
                    if (我的放大機 != null)
                        我的放大機.Stop();
                    ExitSnapMode(((Button)sender).Name);
                    ((Button)sender).Text = "抓取NG標籤";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"抓取UI时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void Btn抓取UI_Click(object sender, EventArgs e)
        {
            try
            {
                if (!isSnapMode)
                {
                    isngsnap = false;
                    isSnapMode = true;
                    ((Button)sender).Text = "退出抓取模式";
                    var cts = new CancellationTokenSource();
                    if (pb != null)
                    {
                        我的放大機 = new 放大鏡(cts.Token, pb, 5, 5f, 6, Color.Yellow);
                        我的放大機.Start();
                    }
                    InstallMouseHook();
                }
                else
                {
                    if (我的放大機 != null)
                        我的放大機.Stop();
                    ExitSnapMode(((Button)sender).Name);
                    ((Button)sender).Text = "抓取OK標籤";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"抓取UI时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private InputRecorder recorder = new InputRecorder();
        private bool isRecording = false;
        private bool isSnapMode = false;
        private IntPtr mouseHookHandle = IntPtr.Zero;
        private winapi.HookProc mouseHookProc;
        private void InstallMouseHook()
        {
            try
            {
                if (mouseHookHandle != IntPtr.Zero)
                {
                    winapi.UnhookWindowsHookEx(mouseHookHandle);
                    mouseHookHandle = IntPtr.Zero;
                }
                mouseHookProc = new winapi.HookProc(MouseHookCallback);
                mouseHookHandle = winapi.SetWindowsHookEx(
                    winapi.WH_MOUSE_LL,
                    mouseHookProc,
                    winapi.GetModuleHandle(null),
                    0);
                if (mouseHookHandle == IntPtr.Zero)
                {
                    int errorCode = System.Runtime.InteropServices.Marshal.GetLastWin32Error();
                    MessageBox.Show($"安装鼠标钩子失败，错误代码: {errorCode}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    ExitSnapMode(null);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"安装鼠标钩子时发生异常: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExitSnapMode(null);
            }
        }
        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && isSnapMode)
            {
                if (wParam.ToInt32() == winapi.WM_RBUTTONDOWN)
                {
                    winapi.MSLLHOOKSTRUCT mouseStruct = (winapi.MSLLHOOKSTRUCT)System.Runtime.InteropServices.Marshal.PtrToStructure(lParam, typeof(winapi.MSLLHOOKSTRUCT));
                    // 确保窗口句柄已创建
                    if (!this.IsHandleCreated)
                    {
                        return new IntPtr(1);
                    }
                    this.Invoke(new Action(() =>
                    {
                        SnapUI(mouseStruct.pt.x, mouseStruct.pt.y);
                        ExitSnapMode(null);
                    }));
                    return new IntPtr(1);
                }
                if (wParam.ToInt32() == winapi.WM_RBUTTONUP)
                {
                    return winapi.CallNextHookEx(mouseHookHandle, nCode, wParam, lParam);
                }
            }
            return winapi.CallNextHookEx(mouseHookHandle, nCode, wParam, lParam);
        }
        private void ExitSnapMode(string controlname)
        {
            // 确保在UI线程中执行
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)delegate
                {
                    ExitSnapModeInternal(controlname);
                });
            }
            else
            {
                ExitSnapModeInternal(controlname);
            }
        }
        private void ExitSnapModeInternal(string controlname)
        {
            try
            {
                isSnapMode = false;
                if (mouseHookHandle != IntPtr.Zero)
                {
                    winapi.UnhookWindowsHookEx(mouseHookHandle);
                    mouseHookHandle = IntPtr.Zero;
                }
                // 重置按钮文本
                if (btn抓取UI != null)
                {
                    btn抓取UI.Text = "抓取OK標籤";
                }
                if (!controlname.IsnullorEmpty())
                {
                    SetControlTextByName(controlname, controlname);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"退出抓取模式时发生错误: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        bool ifruning = false;
        private async void SnapUI(int mouseX, int mouseY)
        {
            if (ifruning == true)
                return;
            ifruning = true;
            try
            {
                var request = new Auto_Test.Requests.UI.SnapUIRequest
                {
                    MouseX = mouseX,
                    MouseY = mouseY,
                    IsCaptureMode = isCapture,
                    StepType = NowWindow.bz步驟信息.bzlx步驟類型,
                    NowWindow = NowWindow,
                    IsNgSnap = isngsnap,
                    NowLabel = nowlabel
                };
                var response = await _mediator.Send(request);
                if (response.Success)
                {
                    NowWindow = response.NowWindow;
                    if (NowWindow.bz步驟信息.bzlx步驟類型 == JobType.PressArea || isCapture == true)
                    {
                        this.WindowState = FormWindowState.Normal;
                        if (pb != null)
                        {
                            string base64Image = string.Empty;
                            if (isCapture)
                                base64Image = NowWindow.窗口完成圖片;
                            else
                                base64Image = NowWindow.kj控件信息字典["ok"].JTLJ截圖Base64;
                            if (!string.IsNullOrEmpty(base64Image))
                            {
                                try
                                {
                                    if (pb.Image != null)
                                    {
                                        pb.Image.Dispose();
                                        pb.Image = null;
                                    }
                                    Bitmap bitmap = UIZDGUI自動化工具.JQHY從Base64恢復截圖(base64Image);
                                    pb.Image = bitmap;
                                }
                                catch (Exception)
                                {
                                }
                            }
                        }
                        if (rtb区域信息 != null)
                        {
                            UpdateRichTextBox();
                        }
                        isCapture = false;
                    }
                    else
                    {
                        if (isngsnap == false)
                        {
                            if (nowlabel == "ui窗口")
                            {
                                SetControlTextByName("lblUI窗口", response.WindowTitle ?? "未抓取");
                                SetControlTextByName("ui窗口", response.WindowTitle ?? "未抓取");
                                SetControlTextByName("抓取窗口", "抓取窗口");
                            }
                            else
                            {
                                SetControlTextByName("an11", response.ControlName);
                                SetControlTextByName("zq11", response.ControlMousePositionColor);
                                SetControlTextByName("an1", "抓取按鈕UI");
                            }
                        }
                        else
                        {
                            SetControlTextByName("ng1", "抓取NG標籤");
                            SetControlTextByName("zq1", response.ControlMousePositionColor);
                        }
                        UI標題 = response.WindowTitle;
                        this.TopMost = true;
                        this.TopMost = false;
                    }
                }
                else
                {
                    ShowNonModalTooltip(response.Message, 0, 5);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"SnapUI 操作失败: {ex.Message}", "错误");
            }
            finally
            {
                ifruning = false;
                if (btn抓取UI != null)
                {
                    btn抓取UI.Text = "抓取OK標籤";
                }
                if (btn抓取NG != null)
                {
                    btn抓取NG.Text = "抓取NG標籤";
                }
                if (我的放大機 != null)
                    我的放大機.Stop();
            }
            void UpdateRichTextBox()
            {
                rtb区域信息.Clear();
                string base64Image = string.Empty;
                if (isCapture)
                    base64Image = NowWindow.窗口完成圖片;
                else
                    base64Image = NowWindow.kj控件信息字典["ok"].JTLJ截圖Base64;
                if (!string.IsNullOrEmpty(base64Image))
                {
                    try
                    {
                        using (Bitmap bitmap = UIZDGUI自動化工具.JQHY從Base64恢復截圖(base64Image))
                        {
                            using (MemoryStream ms = new MemoryStream())
                            {
                                bitmap.Save(ms, ImageFormat.Png);
                                byte[] imageBytes = ms.ToArray();
                                string rtfImage = @"{\rtf1{\pict\pngblip\picw" + bitmap.Width +
                                                @"\pich" + bitmap.Height +
                                                @"\picwgoal" + (bitmap.Width * 15) +
                                                @"\pichgoal" + (bitmap.Height * 15) +
                                                " " + BitConverter.ToString(imageBytes).Replace("-", "") + "}}";
                                rtb区域信息.Select(rtb区域信息.TextLength, 0);
                                rtb区域信息.SelectedRtf = rtfImage;
                                rtb区域信息.ScrollToCaret();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        rtb区域信息.AppendText($"无法显示截图: {ex.Message}");
                    }
                }
            }
        }
        public void ShowNonModalTooltip(string message, int startindex, int length)
        {
            Form tooltipForm = new Form
            {
                Text = "Auto_Tips",
                FormBorderStyle = FormBorderStyle.FixedSingle,
                StartPosition = FormStartPosition.CenterScreen,
                ShowInTaskbar = false,
                TopMost = true,
                ShowIcon = false,
                MinimizeBox = false,
                MaximizeBox = false,
                BackColor = Color.LemonChiffon,
                Size = new System.Drawing.Size(300, 150)
            };
            // 计算位置（通常在鼠标或控件附近）
            Point location = this.Location;
            location.Offset(this.Width - 320, this.Height - 150);
            tooltipForm.Location = location;
            // 使用 RichTextBox 替代 Label
            RichTextBox richTextBox = new RichTextBox
            {
                Dock = DockStyle.Fill,
                BorderStyle = BorderStyle.None,
                BackColor = Color.LemonChiffon,
                ReadOnly = true,
                ScrollBars = RichTextBoxScrollBars.None,
                Font = new Font("微软雅黑", 10),
                Margin = new Padding(10)
            };
            // 初始添加普通文本
            richTextBox.AppendText(message);
            // 高亮特定词汇
            richTextBox.Select(startindex, length);
            richTextBox.SelectionFont = new Font(richTextBox.Font, FontStyle.Bold);
            richTextBox.SelectionColor = Color.Red; // 高亮颜色
            // 取消选择
            richTextBox.Select(0, 0);
            tooltipForm.Controls.Add(richTextBox);
            // 添加关闭按钮
            Button closeButton = new Button
            {
                Text = "关闭".Gettext(),
                Dock = DockStyle.Bottom,
                Height = 30,
                BackColor = Color.Gray,
            };
            closeButton.Click += wclose;
            tooltipForm.Controls.Add(closeButton);
            void wclose(object sender, EventArgs e)
            {
                tooltipForm.Close();
            }
            // 显示非模态窗体
            tooltipForm.Show();
        }
        private void 節點編輯對話框_FormClosing_1(object sender, FormClosingEventArgs e)
        {
        }
        private void FWcheckBox_CheckedChanged(object sender, EventArgs e)
        {
            NowWindow.bz步驟信息.fw復位標識 = FWcheckBox.Checked;
        }
        /// <summary>
        /// 根据控件Name设置控件的Text属性
        /// </summary>
        /// <param name="controlName">控件名称</param>
        /// <param name="text">要设置的文本</param>
        /// <returns>是否成功设置</returns>
        public bool SetControlTextByName(string controlName, string text)
        {
            if (string.IsNullOrEmpty(controlName))
                return false;
            // 在当前窗体中查找控件
            Control foundControl = FindControlByName(this, controlName);
            if (foundControl != null)
            {
                // 确保在UI线程上更新控件
                if (foundControl.InvokeRequired)
                {
                    foundControl.Invoke(new Action(() => foundControl.Text = text));
                }
                else
                {
                    foundControl.Text = text;
                }
                return true;
            }
            return false;
        }
        public bool Setpic(string controlName, Bitmap bt)
        {
            if (string.IsNullOrEmpty(controlName))
                return false;
            // 在当前窗体中查找控件
            Control foundControl = (PictureBox)FindControlByName(this, controlName);
            if (foundControl != null)
            {
                // 确保在UI线程上更新控件
                if (foundControl.InvokeRequired)
                {
                    foundControl.Invoke(new Action(() => foundControl.BackgroundImage = bt));
                }
                else
                {
                    foundControl.BackgroundImage = bt;
                }
                return true;
            }
            return false;
        }
        /// <summary>
        /// 递归查找控件
        /// </summary>
        /// <param name="parent">父控件</param>
        /// <param name="controlName">要查找的控件名称</param>
        /// <returns>找到的控件，未找到则返回null</returns>
        private Control FindControlByName(Control parent, string controlName)
        {
            // 检查当前控件
            if (parent.Name == controlName)
                return parent;
            // 递归检查子控件
            foreach (Control child in parent.Controls)
            {
                Control found = FindControlByName(child, controlName);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}