using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class NextForm : Form
    {
        public NextForm(double 運行時間,double 空閒時間)
        {
            InitializeComponent();
            // 确保时间值为非负数
            空閒時間 = Math.Max(0, 空閒時間);
            運行時間 = Math.Max(0, 運行時間);
            // 根据定义：总时间 = 運行時間 + 空閒時間
            // 運行時間：从测试开始到测试完成的时间
            // 空閒時間：从上一次测试完成到本次测试开始的时间
            double 总时间 = 運行時間 + 空閒時間;
            // 四舍五入所有值
            空閒時間 = Math.Round(空閒時間,0);
            運行時間 = Math.Round(運行時間,0);
            总时间 = Math.Round(总时间,0);                        
            kryptonButton1.Font = new Font("Arial", 30);
            statuslabel.Text = "等待:" + 空閒時間.ToString() + "s+運行:" + 運行時間.ToString() + "s   =  總時間:" + 总时间.ToString() + "s";
        }
        private void kryptonButton1_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void NextForm_Load(object sender, EventArgs e)
        {
            this.TopMost = true;
            this.TopMost=false;
        }
    }
}
