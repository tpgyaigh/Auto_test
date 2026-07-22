using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    partial class 當前腳本顯示選擇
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(當前腳本顯示選擇));
            this.alllistbox = new System.Windows.Forms.ListBox();
            this.chooselistbox = new System.Windows.Forms.ListBox();
            this.kryptonLabel1 = new System.Windows.Forms.Label();
            this.kryptonLabel2 = new System.Windows.Forms.Label();
            this.okbt = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // alllistbox
            // 
            this.alllistbox.ItemHeight = 12;
            this.alllistbox.Location = new System.Drawing.Point(24, 49);
            this.alllistbox.Name = "alllistbox";
            this.alllistbox.Size = new System.Drawing.Size(367, 364);
            this.alllistbox.TabIndex = 0;
            this.alllistbox.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.alllistbox_MouseDoubleClick);
            // 
            // chooselistbox
            // 
            this.chooselistbox.ItemHeight = 12;
            this.chooselistbox.Location = new System.Drawing.Point(397, 49);
            this.chooselistbox.Name = "chooselistbox";
            this.chooselistbox.Size = new System.Drawing.Size(382, 364);
            this.chooselistbox.TabIndex = 1;
            this.chooselistbox.ValueMemberChanged += new System.EventHandler(this.chooselistbox_ValueMemberChanged);
            // 
            // kryptonLabel1
            // 
            this.kryptonLabel1.Location = new System.Drawing.Point(24, 24);
            this.kryptonLabel1.Name = "kryptonLabel1";
            this.kryptonLabel1.Size = new System.Drawing.Size(88, 20);
            this.kryptonLabel1.TabIndex = 2;
            this.kryptonLabel1.Text = "所有腳本步驟";
            // 
            // kryptonLabel2
            // 
            this.kryptonLabel2.Location = new System.Drawing.Point(397, 24);
            this.kryptonLabel2.Name = "kryptonLabel2";
            this.kryptonLabel2.Size = new System.Drawing.Size(62, 20);
            this.kryptonLabel2.TabIndex = 2;
            this.kryptonLabel2.Text = "復判步驟";
            // 
            // okbt
            // 
            this.okbt.Location = new System.Drawing.Point(350, 439);
            this.okbt.Name = "okbt";
            this.okbt.Size = new System.Drawing.Size(90, 25);
            this.okbt.TabIndex = 3;
            this.okbt.Text = "OK";
            this.okbt.Click += new System.EventHandler(this.okbt_Click);
            // 
            // 當前腳本顯示選擇
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 476);
            this.Controls.Add(this.okbt);
            this.Controls.Add(this.kryptonLabel2);
            this.Controls.Add(this.kryptonLabel1);
            this.Controls.Add(this.chooselistbox);
            this.Controls.Add(this.alllistbox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "當前腳本顯示選擇";
            this.Text = "當前腳本顯示選擇";
            this.ResumeLayout(false);
        }
        #endregion
        private ListBox alllistbox;
        private ListBox chooselistbox;
        private Label kryptonLabel1;
        private Label kryptonLabel2;
        private Button okbt;
    }
}