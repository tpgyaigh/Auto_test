using System;
using System.Windows.Forms;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class 按下按鈕類別 : Form
    {
        public bool 找圖 = false;
        public 按下按鈕類別()
        {
            InitializeComponent();
        }
private void kryptonButton1_Click(object sender, EventArgs e)
        {
            找圖 = true;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void kryptonButton2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void 按下按鈕類別_FormClosed(object sender, FormClosedEventArgs e)
        {
        }
    }
}
