using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    partial class 測試項清單
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }
        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(測試項清單));
            this.kryptonLabel1 = new System.Windows.Forms.Label();
            this.kryptonLabel2 = new System.Windows.Forms.Label();
            this.kryptonLabel3 = new System.Windows.Forms.Label();
            this.kryptonLabel4 = new System.Windows.Forms.Label();
            this.FQCLIST = new System.Windows.Forms.ListBox();
            this.IRLIST = new System.Windows.Forms.ListBox();
            this.LEDlist = new System.Windows.Forms.ListBox();
            this.miclist = new System.Windows.Forms.ListBox();
            this.FWbox = new System.Windows.Forms.ListBox();
            this.kryptonLabel5 = new System.Windows.Forms.Label();
            this.ZDYbox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(24, 16);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(98, 20);
            this.kryptonLabel1.TabIndex = 2;
            this.kryptonLabel1.Text = "RGB FQC測試項";
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(170, 16);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(86, 20);
            this.kryptonLabel2.TabIndex = 2;
            this.kryptonLabel2.Text = "IR FQC測試項";
            // 
            // kryptonLabel3
            // 
            this.kryptonLabel3.Location = new System.Drawing.Point(354, 16);
            this.kryptonLabel3.Name = "kryptonLabel3";
            this.kryptonLabel3.Size = new System.Drawing.Size(31, 20);
            this.kryptonLabel3.TabIndex = 2;
            this.kryptonLabel3.Text = "LED";
            // 
            // kryptonLabel4
            // 
            this.kryptonLabel4.Location = new System.Drawing.Point(479, 16);
            this.kryptonLabel4.Name = "kryptonLabel4";
            this.kryptonLabel4.Size = new System.Drawing.Size(71, 20);
            this.kryptonLabel4.TabIndex = 2;
            this.kryptonLabel4.Text = "其他測試項";
            // 
            // FQCLIST
            // 
            this.FQCLIST.ItemHeight = 12;
            this.FQCLIST.Items.AddRange(new object[] {
            "遠景",
            "中景",
            "近景",
            "SFR",
            "Black Level",
            "RGB",
            "Indicator LED",
            "GPIO_Switch",
            "Dummy_Frame",
            "Shading",
            "Color Shading",
            "HPD",
            "ALS",
            "暗角",
            "遮角",
            "偏色",
            "污跡",
            "黑點",
            "白點",
            "工作電流",
            "休眠電流"});
            this.FQCLIST.Location = new System.Drawing.Point(24, 62);
            this.FQCLIST.Name = "FQCLIST";
            this.FQCLIST.Size = new System.Drawing.Size(121, 316);
            this.FQCLIST.TabIndex = 3;
            this.FQCLIST.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.FQCDoubleClick);
            // 
            // IRLIST
            // 
            this.IRLIST.ItemHeight = 12;
            this.IRLIST.Items.AddRange(new object[] {
            "Shading",
            "Color_Shading",
            "Calib",
            "IR_LED",
            "漏光",
            "工作電流",
            "休眠電流"});
            this.IRLIST.Location = new System.Drawing.Point(170, 62);
            this.IRLIST.Name = "IRLIST";
            this.IRLIST.Size = new System.Drawing.Size(121, 316);
            this.IRLIST.TabIndex = 3;
            this.IRLIST.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.IRDoubleclick);
            // 
            // LEDlist
            // 
            this.LEDlist.ItemHeight = 12;
            this.LEDlist.Items.AddRange(new object[] {
            "LED"});
            this.LEDlist.Location = new System.Drawing.Point(316, 62);
            this.LEDlist.Name = "LEDlist";
            this.LEDlist.Size = new System.Drawing.Size(121, 316);
            this.LEDlist.TabIndex = 3;
            this.LEDlist.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.LEDDoubleclick);
            // 
            // miclist
            // 
            this.miclist.ItemHeight = 12;
            this.miclist.Items.AddRange(new object[] {
            "MIC",
            "FW檢測"});
            this.miclist.Location = new System.Drawing.Point(462, 62);
            this.miclist.Name = "miclist";
            this.miclist.Size = new System.Drawing.Size(121, 316);
            this.miclist.TabIndex = 3;
            this.miclist.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.MICDoubleclick);
            // 
            // FWbox
            // 
            this.FWbox.ItemHeight = 12;
            this.FWbox.Items.AddRange(new object[] {
            "FW"});
            this.FWbox.Location = new System.Drawing.Point(608, 62);
            this.FWbox.Name = "FWbox";
            this.FWbox.Size = new System.Drawing.Size(121, 316);
            this.FWbox.TabIndex = 3;
            this.FWbox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.FWDoubleclick);
            // 
            // kryptonLabel5
            // 
            this.kryptonLabel5.Location = new System.Drawing.Point(627, 16);
            this.kryptonLabel5.Name = "kryptonLabel5";
            this.kryptonLabel5.Size = new System.Drawing.Size(67, 20);
            this.kryptonLabel5.TabIndex = 2;
            this.kryptonLabel5.Text = "動作";
            // 
            // ZDYbox
            // 
            this.ZDYbox.ItemHeight = 12;
            this.ZDYbox.Items.AddRange(new object[] {
            "自定義輸入"});
            this.ZDYbox.Location = new System.Drawing.Point(762, 62);
            this.ZDYbox.Name = "ZDYbox";
            this.ZDYbox.Size = new System.Drawing.Size(121, 316);
            this.ZDYbox.TabIndex = 3;
            this.ZDYbox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.ZDYDoubleclick);
            // 
            // 測試項清單
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(913, 450);
            this.Controls.Add(this.ZDYbox);
            this.Controls.Add(this.FWbox);
            this.Controls.Add(this.miclist);
            this.Controls.Add(this.LEDlist);
            this.Controls.Add(this.IRLIST);
            this.Controls.Add(this.FQCLIST);
            this.Controls.Add(this.kryptonLabel5);
            this.Controls.Add(this.kryptonLabel4);
            this.Controls.Add(this.kryptonLabel3);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.kryptonLabel1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "測試項清單";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "測試項清單";
            this.Load += new System.EventHandler(this.測試項清單_Load);
            this.ResumeLayout(false);
        }
        #endregion
        private Label kryptonLabel1;
        private Label kryptonLabel2;
        private Label kryptonLabel3;
        private Label kryptonLabel4;
        private ListBox FQCLIST;
        private ListBox IRLIST;
        private ListBox LEDlist;
        private ListBox miclist;
        private ListBox FWbox;
        private Label kryptonLabel5;
        private ListBox ZDYbox;
    }
}