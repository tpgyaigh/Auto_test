using Auto_Test.基礎設施;
using Auto_Test.Services;
using Auto_Test.輔助工具;

using System;
using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    public partial class 繼電器類型 : Form
    {
        public string 繼電器 = string.Empty;
        public bool 動作 = false;
        public int 序號 = 1;
        public 繼電器類型()
        {
            InitializeComponent();
            SystemLanguage.Instance.Init每個控件(this);
            繼電器 = kryptonRadioButton1.Text;
            jdq序號.SelectedIndex = 0;
        }
        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            // 检查继电器类型选择
            if (kryptonRadioButton1.Checked)
                繼電器 = kryptonRadioButton1.Text;
            else if (kryptonRadioButton2.Checked)
                繼電器 = kryptonRadioButton2.Text;
            else if (bkradio.Checked)
                繼電器 = bkradio.Text;
            else if (hkradio.Checked)
                繼電器 = hkradio.Text;
            else if (kryptonRadioButton3.Checked)
                繼電器 = kryptonRadioButton3.Text;
            else if (kryptonRadioButton4.Checked)
                繼電器 = kryptonRadioButton4.Text;
            else if (kryptonRadioButton5.Checked)
                繼電器 = kryptonRadioButton5.Text;
            else if (kryptonRadioButton6.Checked)
                繼電器 = kryptonRadioButton6.Text;
            else if (radioButton1.Checked)
                繼電器 = radioButton1.Text;
            else if (radioButton2.Checked)
                繼電器 = radioButton2.Text;
            else if (radioButton3.Checked)
                繼電器 = radioButton3.Text;
            else if (radioButton4.Checked)
                繼電器 = radioButton4.Text;
            else
            {
                // 如果没有选择任何继电器类型，显示错误信息
                MessageBox.Show("請選擇繼電器類型".Gettext(), "錯誤".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // 检查动作选择
            if (dk斷開.Checked)
                動作 = true;
            else
                動作 = false;
            // 验证继电器序号
            if (string.IsNullOrEmpty(jdq序號.Text))
            {
                MessageBox.Show("請輸入繼電器序號".Gettext(), "錯誤".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            try
            {
                序號 = jdq序號.Text.toint();
                // 验证序号范围（可根据实际需求调整）
                if (序號 < 0 || 序號 > 999)
                {
                    MessageBox.Show("繼電器序號範圍應為0-999".Gettext(), "錯誤".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"繼電器序號格式錯誤: ".Gettext() + ex.Message, "錯誤".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            // 设置对话框结果并关闭窗口
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
