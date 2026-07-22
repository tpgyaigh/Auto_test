using System;
using System.Windows.Forms;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class 復判次數選擇 : Form
    {
        public int times = 0;
        public 復判次數選擇()
        {
            InitializeComponent();
            kryptonComboBox1.SelectedIndex = 1;
        }
        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            times = kryptonComboBox1.SelectedIndex;
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
