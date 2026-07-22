using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    partial class 服務器選擇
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
            this.IPbox = new System.Windows.Forms.TextBox();
            this.Portbox = new System.Windows.Forms.MaskedTextBox();
            this.kryptonLabel1 = new System.Windows.Forms.Label();
            this.kryptonLabel2 = new System.Windows.Forms.Label();
            this.save = new System.Windows.Forms.Button();
            this.cancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // IPbox
            // 
            this.IPbox.Location = new System.Drawing.Point(161, 25);
            this.IPbox.Name = "IPbox";
            this.IPbox.Size = new System.Drawing.Size(100, 21);
            this.IPbox.TabIndex = 0;
            this.IPbox.Text = "127.0.0.1";
            // 
            // Portbox
            // 
            this.Portbox.Location = new System.Drawing.Point(161, 75);
            this.Portbox.Name = "Portbox";
            this.Portbox.Size = new System.Drawing.Size(100, 21);
            this.Portbox.TabIndex = 1;
            this.Portbox.Text = "12345";
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(60, 25);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(78, 20);
            this.kryptonLabel1.TabIndex = 2;
            this.kryptonLabel1.Text = "服務器IP:";
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(60, 75);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(78, 20);
            this.kryptonLabel2.TabIndex = 2;
            this.kryptonLabel2.Text = "服務器端口:";
            // 
            // save
            // 
            this.save.Location = new System.Drawing.Point(71, 128);
            this.save.Name = "save";
            this.save.Size = new System.Drawing.Size(90, 25);
            this.save.TabIndex = 3;
            this.save.Text = "保存";
            this.save.Click += new System.EventHandler(this.save_Click);
            // 
            // cancel
            // 
            this.cancel.Location = new System.Drawing.Point(201, 128);
            this.cancel.Name = "cancel";
            this.cancel.Size = new System.Drawing.Size(90, 25);
            this.cancel.TabIndex = 3;
            this.cancel.Text = "取消";
            this.cancel.Click += new System.EventHandler(this.cancel_Click);
            // 
            // 服務器選擇
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(353, 172);
            this.Controls.Add(this.cancel);
            this.Controls.Add(this.save);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.Portbox);
            this.Controls.Add(this.IPbox);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "服務器選擇";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "服務器選擇";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
        #endregion
        private TextBox IPbox;
        private MaskedTextBox Portbox;
        private Label kryptonLabel1;
        private Label kryptonLabel2;
        private Button save;
        private Button cancel;
    }
}