using Auto_Test.基礎設施;
using Auto_Test.Configuration;
using Auto_Test.輔助工具;
using Auto_Test.Services;
using Auto_Test.窗口類;
using Auto_Test.輔助類;
using HalconDotNet;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Collections.Immutable;
namespace Auto_Test.窗口類
{
    public partial class Form1 : Form
    {
        private void Load腳本(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Title = "請選擇要導入的腳本".Gettext();
            ofd.Filter = "json|*.json|所有文件|*.*";
            ofd.InitialDirectory = Environment.CurrentDirectory;
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                string istr = Interaction.InputBox("請輸入要導入腳本的辨識碼".Gettext(), "請輸入".Gettext(), this.Text);
                if (string.IsNullOrEmpty(istr))
                    return;
                Mylist = xlh序列化.LoadFromFile(ofd.FileName);
                if (Mylist.Count == 0)
                {
                    return;
                }
                if (!Mylist[0].Mark_Verision.Equals(istr))
                {
                    ResultLabel.Text = "辨識碼不對!".Gettext();
                    Mylist = Mylist.Clear();
                    return;
                }
                ConfigurationJiaoben.Write辨识码(istr);
                DataGridView1.Rows.Clear();
                Logger.Info("選擇腳本:".Gettext() + ofd.FileName);
                Mylist.ForEach(x => 裝載DatagridView(DataGridView1, x));
                if (tabControl1.TabPages.Count != 2)
                    tabControl1.TabPages.Add(tabPage2);
                tabControl1.SelectedIndex = 1;
                foreach (var bb in Mylist)
                {
                    if (bb.bz步驟信息.bzlx步驟類型 == JobType.VisualInspectionBlemish)
                    {
                        jk監控文件 = new 監控文件夾文件("C:/AUTO", bb.EMESReturnPath);
                        bb.hylj黑印路徑.删除此路径下最旧的bmp文件();
                    }
                    else if (bb.bz步驟信息.bzlx步驟類型 == JobType.OpenCameraforScanning)
                    {
                        bb.hv_handle = hv_DataCodeHandle1;
                        bb.WindowID = hWindowControl1.HalconID;
                    }
                }
                ToolStripMenuItem tim = UniversalMenuBuilder.CreateMenu(menuStrip.Items, new string[] { "菜單", "編輯新腳本", }, Load腳本);
                UniversalMenuBuilder.改菜單名字(tim, "退出編輯模式");
                SystemLanguage.Instance.Init初始化菜單名字(menuStrip);
            }
        }
        private void 保存腳本_Click(object sender, EventArgs e)
        {
            string jiaoben脚本名称 = ConfigurationJiaoben.GetJiaoben脚本名称();
            if (string.IsNullOrEmpty(jiaoben脚本名称))
            {
                string tname = string.Empty;
                foreach (var sf in Mylist)
                {
                    var windowTitle = sf.kj控件信息字典?.FirstOrDefault().Value?.CK窗口?.BT標題;
                    if (!string.IsNullOrEmpty(windowTitle) && (windowTitle.Contains("CKF") || windowTitle.Contains("CKA")))
                    {
                        int a = windowTitle.IndexOf("CKA") + windowTitle.IndexOf("CKF") + 1;
                        tname = windowTitle.Substring(a + 3, 4) + "_";
                        break;
                    }
                }
                string istr = Interaction.InputBox("请输入保存文件名称,此名称必須与所在文件夹名称一致".Gettext(), "请输入".Gettext(), tname.IsnullorEmpty() ? "Auto_Test" : tname);
                while (istr.IndexOf("_") != 4 || istr.Length < 7)
                {
                    System.Windows.MessageBox.Show("必須以 機種(4碼)_(站別) 來命名,比如:OE60_FQC".Gettext());
                    istr = Interaction.InputBox("请输入保存文件名称,此名称必須与所在文件夹名称一致".Gettext(), "请输入".Gettext(), GetProgramDirectoryName());
                }
                ;
                if (string.IsNullOrEmpty(istr))
                {
                    System.Windows.MessageBox.Show("请输入脚本名称，本次未保存".Gettext());
                    return;
                }
                ConfigurationJiaoben.Write脚本名称(istr + ".json");
                this.Text = istr;
                for (int i = 0; i < Mylist.Count; i++)
                {
                    Mylist[i].md程式名字 = istr;
                    Mylist[i].bz步驟信息.wdxx我的序號 = i;
                }
                序號化Datagridview(DataGridView1);
                xlh序列化.SaveToFile(Mylist, istr + ".json");
                ResultLabel.Text = istr + "      已保存!".Gettext();
            }
            else
            {
                for (int i = 0; i < Mylist.Count; i++)
                {
                    Mylist[i].md程式名字 = jiaoben脚本名称;
                }
                ConfigurationJiaoben.Write脚本名称(jiaoben脚本名称);
                xlh序列化.SaveToFile(Mylist, jiaoben脚本名称);
                ResultLabel.Text = jiaoben脚本名称 + "      已保存!".Gettext();
            }
        }
        private void 清空_Click(object sender, EventArgs e)
        {
            Mylist = Mylist.Clear();
            DataGridView1.Rows.Clear();
        }
        private void ActlistCombox_SelectedIndexChangedAsync(object sender, EventArgs e)
        {
            cts.Cancel();
            ComboBox cb = sender as ComboBox;
            string seltext = cb.SelectedItem.ToString().Gettext();
            if (seltext.Contains("---"))
            {
                NowWindow = null;
                return;
            }
            NowWindow = new SaveFile();
            NowWindow.Mark_Verision = ConfigurationJiaoben.GetJiaoben辨识码();
            NowWindow.bz步驟信息.bzlx步驟類型 = seltext.GetJobtype();
            NowWindow.bt標題 = seltext;
            節點結構 nowstruct = new 節點結構() { 當前動作 = NowWindow };
            LinkedList<節點結構> 節點列表 = new LinkedList<節點結構>();
            節點列表.AddLast(nowstruct);
           var templist = Mylist.ToList();
           NowWindow.bz步驟信息.wdxx我的序號=Mylist.Count;
            templist.Add(NowWindow);
            nowstruct.節點內容 = NowWindow.bt標題;
            nowstruct.動作類型 = NowWindow.bz步驟信息.bzlx步驟類型;
            nowstruct.UI標題 = NowWindow.bt標題;
            nowstruct.節點ID = 0;
            using (var 編輯窗口 = new 節點編輯對話框(templist, 節點列表, nowstruct, hWindowControl1.HalconID, hv_DataCodeHandle1))
            {
                if (編輯窗口.ShowDialog() == DialogResult.OK)
                {
                    NowWindow = 編輯窗口.NowWindow.Clone();
                    NowWindow.Mark_Verision = ConfigurationJiaoben.GetJiaoben辨识码();
                    NowWindow.md程式名字 = ConfigurationJiaoben.GetJiaoben脚本名称();
                    NowWindow.hv_handle = hv_DataCodeHandle1;
                    NowWindow.WindowID = hWindowControl1.HalconID;
                    if (NowWindow.白碼黑底)
                    {
                        HOperatorSet.SetDataCode2dParam(hv_DataCodeHandle1, "polarity", "light_on_dark");
                    }
                    if (NowWindow.抑製反光)
                    {
                        HOperatorSet.SetDataCode2dParam(hv_DataCodeHandle1, "contrast_tolerance", "high");
                        HOperatorSet.SetDataCode2dParam(hv_DataCodeHandle1, "default_parameters", "enhanced_recognition");
                    }
                    插入datagridview(DataGridView1, NowWindow);
                    NowWindow = null;
                    ActlistCombox.SelectedIndex = 0;
                }
                else
                    return;
            }
            return;
        }
    }
}
