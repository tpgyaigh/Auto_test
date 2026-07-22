using HalconDotNet;
using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class 攝像頭列表窗口 : Form
    {
        public string camstr = string.Empty;
        public bool ifnum = false;
        public bool 白碼黑底=false;
        public bool 抑製反光 = false;
        System.Windows.Forms.CheckBox bmhdcheck = new CheckBox();
        System.Windows.Forms.CheckBox yzfgCheck = new CheckBox();
        public 攝像頭列表窗口()
        {
            InitializeComponent();
            try
            {
                HTuple hv_Information, hv_ValueList;
                HOperatorSet.InfoFramegrabber("DirectShow", "device", out hv_Information, out hv_ValueList);
if (hv_ValueList.Length > 0)
                {
                    for (int i = 0; i < hv_ValueList.Length; i++)
                    {
                        RadioButton bt = new RadioButton();
                        bt.Text = hv_ValueList[i].S;
                        bt.Name = "rd" + i.ToString();
                        bt.Location = new System.Drawing.Point(30, this.Top + 35 + i * 50);
                        this.Controls.Add(bt);
                        bt.Size = new System.Drawing.Size(200, 50);
                        bt.Visible = true;
                        bt.CheckedChanged += new EventHandler(r_CheckedChanged);
                    }
                    CheckBox cb = new CheckBox();
                    cb.Text = "指定相机序号";
                    cb.Name = "cb1";
                    cb.Location = new System.Drawing.Point(330, this.Top + 35);
                    cb.Size = new System.Drawing.Size(100, 30);
                    this.Controls.Add(cb);
                    cb.Visible = true;
                    cb.CheckedChanged += new EventHandler(c_CheckedChanged);
                }
                System.Windows.Forms.Button nbt = new System.Windows.Forms.Button();
                nbt.Text = "OK";
                nbt.Name = "OK1";
                nbt.Location = new Point(40, this.Top + 85 + hv_ValueList.Length * 50 + 50);
                nbt.Size = new Size(300, 40);
                this.Controls.Add(nbt);
                nbt.Visible = true;
                nbt.Click += new EventHandler(nbtclicked);
                bmhdcheck.Name = "checkbox";
                bmhdcheck.Location = new Point(40, this.Top + 35 + hv_ValueList.Length * 50 + 50);
                bmhdcheck.Size = new Size(80, 40);
                bmhdcheck.Text = "白碼黑底";
                this.Controls.Add(bmhdcheck);
                bmhdcheck.Visible = true;
                yzfgCheck.Name = "yzfgcheckbox";
                yzfgCheck.Location = new Point(120, this.Top + 35 + hv_ValueList.Length * 50 + 50);
                yzfgCheck.Size = new Size(80, 40);
                yzfgCheck.Text = "抑製反光";
                this.Controls.Add(yzfgCheck);
                yzfgCheck.Visible = true;
                //  HalconCpp::InfoFramegrabber("DirectShow", "device", &Information, &ValueList);
            }
            catch (System.Exception ex)
            {
                Debug.WriteLine(ex.ToString());
            }
        }
        public void r_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rd = sender as RadioButton;
            if (rd.Checked)
            {
                camstr = rd.Text;
            }
        }
        public void c_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox rd = sender as CheckBox;
            if (rd.Checked)
            {
                ifnum = true;
            }
        }
        public void nbtclicked(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(camstr))
            {
                MessageBox.Show("未选择摄像头".Gettext());
                return;
            }
            this.白碼黑底 = bmhdcheck.Checked;
            this.抑製反光=yzfgCheck.Checked;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
