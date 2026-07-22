using Microsoft.VisualBasic;
using System;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class 測試項清單 : Form
    {
        public string 測試項;
        public 測試項清單()
        {
            InitializeComponent();
        }
        private void FQCDoubleClick(object sender, MouseEventArgs e)
        {
            if (FQCLIST.SelectedIndex >= 0)
            {
                測試項 = FQCLIST.SelectedItem.ToString();
                this.Close();
            }
        }
        private void IRDoubleclick(object sender, MouseEventArgs e)
        {
            if (IRLIST.SelectedIndex >= 0)
            {
                測試項 = IRLIST.SelectedItem.ToString();
                this.Close();
            }
        }
        private void LEDDoubleclick(object sender, MouseEventArgs e)
        {
            if (LEDlist.SelectedIndex >= 0)
            {
                測試項 = LEDlist.SelectedItem.ToString();
                this.Close();
            }
        }
        private void MICDoubleclick(object sender, MouseEventArgs e)
        {
            if (miclist.SelectedIndex >= 0)
            {
                測試項 = miclist.SelectedItem.ToString();
                this.Close();
            }
        }
        private void FWDoubleclick(object sender, MouseEventArgs e)
        {
            if (FWbox.SelectedIndex >= 0)
            {
                測試項 = FWbox.SelectedItem.ToString();
                this.Close();
            }
        }
        private void ZDYDoubleclick(object sender, MouseEventArgs e)
        {
            string istr = Interaction.InputBox("請輸入測試項名稱".Gettext(), "請輸入".Gettext(), "");
            if (!istr.IsnullorEmpty())
            {
                測試項 = istr;
            }
            else
            {
            }
            this.Close();
        }
        private void 測試項清單_Load(object sender, EventArgs e)
        {
        }
    }
}
