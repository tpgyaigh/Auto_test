using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    partial class 繼電器類型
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
            this.kryptonButton1 = new System.Windows.Forms.Button();
            this.kryptonRadioButton1 = new System.Windows.Forms.RadioButton();
            this.kryptonRadioButton2 = new System.Windows.Forms.RadioButton();
            this.bkradio = new System.Windows.Forms.RadioButton();
            this.hkradio = new System.Windows.Forms.RadioButton();
            this.kryptonRadioButton3 = new System.Windows.Forms.RadioButton();
            this.kryptonRadioButton4 = new System.Windows.Forms.RadioButton();
            this.mz名字 = new System.Windows.Forms.GroupBox();
            this.kryptonRadioButton6 = new System.Windows.Forms.RadioButton();
            this.kryptonRadioButton5 = new System.Windows.Forms.RadioButton();
            this.Action動作 = new System.Windows.Forms.GroupBox();
            this.bh閉合 = new System.Windows.Forms.RadioButton();
            this.dk斷開 = new System.Windows.Forms.RadioButton();
            this.jdq序號 = new System.Windows.Forms.ComboBox();
            this.kryptonLabel1 = new System.Windows.Forms.Label();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.mz名字.SuspendLayout();
            this.Action動作.SuspendLayout();
            this.SuspendLayout();
            // 
            // kryptonButton1
            // 
            this.kryptonButton1.Location = new System.Drawing.Point(130, 289);
            this.kryptonButton1.Name = "kryptonButton1";
            this.kryptonButton1.Size = new System.Drawing.Size(90, 27);
            this.kryptonButton1.TabIndex = 1;
            this.kryptonButton1.Text = "OK";
            this.kryptonButton1.Click += new System.EventHandler(this.kryptonButton1_Click);
            // 
            // kryptonRadioButton1
            // 
            this.kryptonRadioButton1.Checked = true;
            this.kryptonRadioButton1.Location = new System.Drawing.Point(3, 21);
            this.kryptonRadioButton1.Name = "kryptonRadioButton1";
            this.kryptonRadioButton1.Size = new System.Drawing.Size(74, 20);
            this.kryptonRadioButton1.TabIndex = 2;
            this.kryptonRadioButton1.TabStop = true;
            this.kryptonRadioButton1.Text = "掃碼供電";
            // 
            // kryptonRadioButton2
            // 
            this.kryptonRadioButton2.Location = new System.Drawing.Point(83, 21);
            this.kryptonRadioButton2.Name = "kryptonRadioButton2";
            this.kryptonRadioButton2.Size = new System.Drawing.Size(74, 20);
            this.kryptonRadioButton2.TabIndex = 2;
            this.kryptonRadioButton2.Text = "產品供電";
            // 
            // bkradio
            // 
            this.bkradio.Location = new System.Drawing.Point(172, 21);
            this.bkradio.Name = "bkradio";
            this.bkradio.Size = new System.Drawing.Size(74, 20);
            this.bkradio.TabIndex = 2;
            this.bkradio.Text = "推出白卡";
            // 
            // hkradio
            // 
            this.hkradio.Location = new System.Drawing.Point(254, 21);
            this.hkradio.Name = "hkradio";
            this.hkradio.Size = new System.Drawing.Size(74, 20);
            this.hkradio.TabIndex = 2;
            this.hkradio.Text = "推出黑卡";
            // 
            // kryptonRadioButton3
            // 
            this.kryptonRadioButton3.Location = new System.Drawing.Point(83, 47);
            this.kryptonRadioButton3.Name = "kryptonRadioButton3";
            this.kryptonRadioButton3.Size = new System.Drawing.Size(74, 20);
            this.kryptonRadioButton3.TabIndex = 2;
            this.kryptonRadioButton3.Text = "產品斷電";
            // 
            // kryptonRadioButton4
            // 
            this.kryptonRadioButton4.Location = new System.Drawing.Point(3, 47);
            this.kryptonRadioButton4.Name = "kryptonRadioButton4";
            this.kryptonRadioButton4.Size = new System.Drawing.Size(74, 20);
            this.kryptonRadioButton4.TabIndex = 2;
            this.kryptonRadioButton4.Text = "掃碼斷電";
            // 
            // mz名字
            // 
            this.mz名字.Controls.Add(this.kryptonRadioButton2);
            this.mz名字.Controls.Add(this.kryptonRadioButton1);
            this.mz名字.Controls.Add(this.kryptonRadioButton3);
            this.mz名字.Controls.Add(this.kryptonRadioButton4);
            this.mz名字.Controls.Add(this.radioButton2);
            this.mz名字.Controls.Add(this.radioButton4);
            this.mz名字.Controls.Add(this.radioButton3);
            this.mz名字.Controls.Add(this.radioButton1);
            this.mz名字.Controls.Add(this.kryptonRadioButton6);
            this.mz名字.Controls.Add(this.hkradio);
            this.mz名字.Controls.Add(this.kryptonRadioButton5);
            this.mz名字.Controls.Add(this.bkradio);
            this.mz名字.Location = new System.Drawing.Point(5, -3);
            this.mz名字.Name = "mz名字";
            this.mz名字.Size = new System.Drawing.Size(348, 133);
            this.mz名字.TabIndex = 3;
            this.mz名字.TabStop = false;
            // 
            // kryptonRadioButton6
            // 
            this.kryptonRadioButton6.Location = new System.Drawing.Point(254, 47);
            this.kryptonRadioButton6.Name = "kryptonRadioButton6";
            this.kryptonRadioButton6.Size = new System.Drawing.Size(74, 20);
            this.kryptonRadioButton6.TabIndex = 2;
            this.kryptonRadioButton6.Text = "縮回黑卡";
            // 
            // kryptonRadioButton5
            // 
            this.kryptonRadioButton5.Location = new System.Drawing.Point(173, 47);
            this.kryptonRadioButton5.Name = "kryptonRadioButton5";
            this.kryptonRadioButton5.Size = new System.Drawing.Size(74, 20);
            this.kryptonRadioButton5.TabIndex = 2;
            this.kryptonRadioButton5.Text = "縮回白卡";
            // 
            // Action動作
            // 
            this.Action動作.Controls.Add(this.bh閉合);
            this.Action動作.Controls.Add(this.dk斷開);
            this.Action動作.Location = new System.Drawing.Point(5, 136);
            this.Action動作.Name = "Action動作";
            this.Action動作.Size = new System.Drawing.Size(176, 120);
            this.Action動作.TabIndex = 4;
            this.Action動作.TabStop = false;
            // 
            // bh閉合
            // 
            this.bh閉合.Location = new System.Drawing.Point(3, 62);
            this.bh閉合.Name = "bh閉合";
            this.bh閉合.Size = new System.Drawing.Size(87, 20);
            this.bh閉合.TabIndex = 0;
            this.bh閉合.Text = "閉合繼電器";
            // 
            // dk斷開
            // 
            this.dk斷開.Checked = true;
            this.dk斷開.Location = new System.Drawing.Point(3, 29);
            this.dk斷開.Name = "dk斷開";
            this.dk斷開.Size = new System.Drawing.Size(87, 20);
            this.dk斷開.TabIndex = 0;
            this.dk斷開.TabStop = true;
            this.dk斷開.Text = "斷開繼電器";
            // 
            // jdq序號
            // 
            this.jdq序號.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.jdq序號.DropDownWidth = 154;
            this.jdq序號.Items.AddRange(new object[] {
            "1",
            "2",
            "3",
            "4",
            "5",
            "6",
            "7",
            "8",
            "9",
            "10",
            "11",
            "12",
            "13",
            "14",
            "15"});
            this.jdq序號.Location = new System.Drawing.Point(196, 211);
            this.jdq序號.MaxDropDownItems = 10;
            this.jdq序號.Name = "jdq序號";
            this.jdq序號.Size = new System.Drawing.Size(154, 20);
            this.jdq序號.TabIndex = 5;
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(194, 188);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(70, 20);
            this.kryptonLabel1.TabIndex = 6;
            this.kryptonLabel1.Text = "Relay Num";
            // 
            // radioButton1
            // 
            this.radioButton1.Location = new System.Drawing.Point(4, 73);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(74, 20);
            this.radioButton1.TabIndex = 2;
            this.radioButton1.Text = "翻转向下";
            // 
            // radioButton2
            // 
            this.radioButton2.Location = new System.Drawing.Point(4, 99);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(74, 20);
            this.radioButton2.TabIndex = 2;
            this.radioButton2.Text = "翻转上来";
            // 
            // radioButton3
            // 
            this.radioButton3.Location = new System.Drawing.Point(83, 73);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Size = new System.Drawing.Size(107, 20);
            this.radioButton3.TabIndex = 2;
            this.radioButton3.Text = "推出扫码模组";
            // 
            // radioButton4
            // 
            this.radioButton4.Location = new System.Drawing.Point(83, 99);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Size = new System.Drawing.Size(107, 20);
            this.radioButton4.TabIndex = 2;
            this.radioButton4.Text = "缩回扫码模组";
            // 
            // 繼電器類型
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(398, 392);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.jdq序號);
            this.Controls.Add(this.Action動作);
            this.Controls.Add(this.mz名字);
            this.Controls.Add(this.kryptonButton1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "繼電器類型";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "繼電器類型";
            this.TopMost = true;
            this.mz名字.ResumeLayout(false);
            this.Action動作.ResumeLayout(false);
            this.ResumeLayout(false);
        }
        #endregion
        private Button kryptonButton1;
        private RadioButton kryptonRadioButton1;
        private RadioButton kryptonRadioButton2;
        private RadioButton bkradio;
        private RadioButton hkradio;
        private RadioButton kryptonRadioButton3;
        private RadioButton kryptonRadioButton4;
        private RadioButton kryptonRadioButton6;
        private RadioButton kryptonRadioButton5;
        private GroupBox mz名字;
        private GroupBox Action動作;
        private RadioButton bh閉合;
        private RadioButton dk斷開;
        private ComboBox jdq序號;
        private Label kryptonLabel1;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private RadioButton radioButton4;
        private RadioButton radioButton3;
    }
}