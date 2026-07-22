using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class USB列表 : Form
    {
        public string usbsting = string.Empty;
        public USB列表(List<string> lusb)
        {
            InitializeComponent();
            if (lusb.Count > 0)
            {
                for (int i = 0; i < lusb.Count; i++)
                {
                    RadioButton bt = new RadioButton();
                    bt.Text = lusb[i];
                    bt.Name = "rd" + i.ToString();
                    bt.Location = new System.Drawing.Point(20, this.Top + 35 + i * 20);
                    this.Controls.Add(bt);
                    bt.Size = new System.Drawing.Size(200, 20);
                    bt.Visible = true;
                    bt.CheckedChanged += new EventHandler(r_CheckedChanged);
                }
            }
            System.Windows.Forms.Button nbt = new System.Windows.Forms.Button();
            nbt.Text = "OK";
            nbt.Name = "OK1";
            nbt.Location = new Point(40, this.Top + 35 + lusb.Count * 20 + 50);
            nbt.Size = new Size(200, 40);
            this.Controls.Add(nbt);
            nbt.Visible = true;
            nbt.Click += new EventHandler(nbtclicked);
            this.Height = lusb.Count * 20 + 200;
        }
        private void r_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton nbt = (RadioButton)sender;
            usbsting = nbt.Text;
        }
        private void nbtclicked(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
}
}
