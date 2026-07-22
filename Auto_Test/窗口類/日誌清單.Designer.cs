using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    partial class 日誌清單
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
            this.kryptonListBox1 = new ListBox();
            this.btn清空日誌 = new Button();
            this.SuspendLayout();
            // 
            // kryptonListBox1
            // 
            this.kryptonListBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.kryptonListBox1.Location = new System.Drawing.Point(0, 0);
            this.kryptonListBox1.Name = "kryptonListBox1";
            this.kryptonListBox1.Size = new System.Drawing.Size(272, 440);
            this.kryptonListBox1.TabIndex = 0;
            this.kryptonListBox1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.kryptonListBox1_MouseDoubleClick);
            // 
            // btn清空日誌
            // 
            this.btn清空日誌.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btn清空日誌.Location = new System.Drawing.Point(180, 446);
            this.btn清空日誌.Name = "btn清空日誌";
            this.btn清空日誌.Size = new System.Drawing.Size(80, 23);
            this.btn清空日誌.TabIndex = 1;
            this.btn清空日誌.Text = "清空日誌";
            this.btn清空日誌.UseVisualStyleBackColor = true;
            this.btn清空日誌.Click += new System.EventHandler(this.btn清空日誌_Click);
            // 
            // 日誌清單
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(272, 470);
            this.Controls.Add(this.btn清空日誌);
            this.Controls.Add(this.kryptonListBox1);
            this.Name = "日誌清單";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "日誌清單";
            this.ResumeLayout(false);
        }
        #endregion
        private ListBox kryptonListBox1;
        private Button btn清空日誌;
    }
}