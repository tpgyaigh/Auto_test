
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Windows.Forms;
using Auto_Test.Services;
using Auto_Test.輔助工具;
namespace Auto_Test.窗口類
{
    public partial class 當前腳本顯示選擇 : Form
    {
        public int[] steps;
        public 當前腳本顯示選擇(List<SaveFile> Mylist)
        {
            InitializeComponent();
            foreach (var item in Mylist)
            {
                alllistbox.Items.Add(item.bz步驟信息.wdxx我的序號.ToString() + ":  " + item.bz步驟信息.bzlx步驟類型.ToString());
            }
        }
        private void okbt_Click(object sender, EventArgs e)
        {
            steps = new int[chooselistbox.Items.Count];
            for (int i = 0; i < chooselistbox.Items.Count; i++)
            {
                steps[i] = chooselistbox.Items[i].ToString().截取str字符之前字符(":").toint();
            }
            this.Close();
        }
        private void alllistbox_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            ListBox box = sender as ListBox;
            if (box.SelectedIndex < 0)
            {
                return;
            }
            string item = box.SelectedItem.ToString();
            chooselistbox.Items.Add((string)item);
            chooselistbox.SortItemsByNumberPrefix();
        }
        private void chooselistbox_ValueMemberChanged(object sender, EventArgs e)
        {
}
    }
}
