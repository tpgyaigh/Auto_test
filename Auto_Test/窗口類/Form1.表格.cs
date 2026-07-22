using System;
using System.Collections.Immutable;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.Services;
using Auto_Test.自動化;
namespace Auto_Test.窗口類
{
    public partial class Form1 : Form
    {
        private void 初始化Datagrid(DataGridView dv)
        {
            DataGridViewButtonColumn bbtn = new DataGridViewButtonColumn();
            bbtn.Width = 50;
            bbtn.Name = "bbtn";
            bbtn.HeaderText = "操作".Gettext();
            bbtn.DefaultCellStyle.NullValue = "->";
            bbtn.ToolTipText = string.Empty;
            dv.Columns.Add(bbtn);
            dv.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
private void 裝載DatagridView(DataGridView dataGridView1, SaveFile sf)
        {
            // 确保只添加新行，不重复添加
            DataGridViewRow row = new DataGridViewRow();
            row.CreateCells(dataGridView1);
            int Selindex = sf.bz步驟信息.wdxx我的序號;
            row.Cells[0].Value = Selindex.ToString();
            row.Cells[1].Value = sf.bt標題;
            dataGridView1.Rows.Add(row);
        }
private void 插入datagridview(DataGridView dataGridView1, SaveFile sf)
        {
            DataGridViewRow dr = new DataGridViewRow();
            string Actionname = string.Empty;
            if (Actionname.IsnullorEmpty())
                Actionname = sf.bt標題;
            int Selindex = 0;
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (dataGridView1.SelectedCells.Count == 0)
                    Selindex = dataGridView1.Rows.Count - 1;
                else
                    Selindex = dataGridView1.SelectedCells[0].RowIndex;
                if (Selindex < dataGridView1.Rows.Count - 1)
                {
                    dataGridView1.Rows.Insert(Selindex + 1, dr);
                    dataGridView1.Rows[Selindex + 1].Cells[0].Value = (Selindex + 1).ToString();
                    dataGridView1.Rows[Selindex + 1].Cells[1].Value = Actionname;
                    Mylist = Mylist.Insert(Selindex + 1, sf);
                    序號化Datagridview(DataGridView1);
                    return;
                }
                dataGridView1.Rows.Add();
                Selindex = dataGridView1.Rows.Count - 1;
                dataGridView1.Rows[Selindex].Cells[0].Value = (Selindex).ToString();
                dataGridView1.Rows[Selindex].Cells[1].Value = Actionname;
                Mylist = Mylist.Add(sf);
            }
            else
            {
                if (dataGridView1.Rows.Count == 1)
                {
                    if (dataGridView1.Rows[Selindex].Cells[0].Value == null)
                    {
                        Selindex = 0;
                        dataGridView1.Rows[Selindex].Cells[0].Value = (Selindex).ToString();
                        dataGridView1.Rows[Selindex].Cells[1].Value = Actionname;
                        序號化Datagridview(DataGridView1);
                        return;
                    }
                }
                dataGridView1.Rows.Add();
                Selindex = dataGridView1.Rows.Count - 1;
                dataGridView1.Rows[Selindex].Cells[0].Value = (Selindex).ToString();
                dataGridView1.Rows[Selindex].Cells[1].Value = Actionname;
                Mylist = Mylist.Add(sf);
            }
            DataGridView1.Rows[Selindex].Selected = true;
            DataGridView1.CurrentCell = DataGridView1.Rows[Selindex].Cells[1];
            EnsureRowVisible(DataGridView1, Selindex);
            序號化Datagridview(DataGridView1);
        }
private void 刪除datagridview步驟(DataGridView dataGridView1)
        {
            DataGridViewRow dr = new DataGridViewRow();
            int Selindex = 0;
            if (dataGridView1.SelectedRows.Count > 0)
            {
                if (dataGridView1.SelectedCells.Count == 0)
                    return;
                else
                    Selindex = dataGridView1.SelectedCells[0].RowIndex;
                dataGridView1.Rows.RemoveAt(Selindex);
                if (Mylist.ElementAt(Selindex).bz步驟信息.bzlx步驟類型 == JobType.VisualInspectionBlemish)
                {
                    if (jk監控文件 != null)
                        jk監控文件.Dispose();
                }
                Mylist = Mylist.RemoveAt(Selindex);
            }
            序號化Datagridview(DataGridView1);
        }
private void 刪除步驟_Click(object sender, EventArgs e)
        {
            刪除datagridview步驟(DataGridView1);
            序號化Datagridview(DataGridView1);
        }
private void 序號化Datagridview(DataGridView dv)
        {
            if (dv.Rows.Count == 0) return;
            for (int i = 0; i < dv.Rows.Count; i++)
            {
                dv.Rows[i].Cells[0].Value = i.ToString();
            }
            int j = 0;
            var newList = Mylist.Select(sf =>
            {
                var newSf = sf; // 结构体是值类型，创建副本
                newSf.bz步驟信息.wdxx我的序號 = j++;
                return newSf;
            }).ToImmutableList();
            Mylist = newList;
        }
private void 更新DataGridView()
        {
            DataGridView1.Rows.Clear();
            for (int i = 0; i < Mylist.Count; i++)
            {
                var sf = Mylist[i];
                DataGridViewRow row = new DataGridViewRow();
                row.CreateCells(DataGridView1);
                row.Cells[0].Value = i.ToString();
                row.Cells[1].Value = sf.bt標題;
                DataGridView1.Rows.Add(row);
            }
        }
public void EnsureRowVisible(DataGridView _dataGridView, int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= _dataGridView.Rows.Count)
                return;
            // 如果行已经可见则不需要滚动
            if (IsRowVisible(_dataGridView, rowIndex))
                return;
            try
            {
                // 滚动到行位置
                // FirstDisplayedScrollingRowIndex 设置后会自动滚动到该行
                _dataGridView.FirstDisplayedScrollingRowIndex = rowIndex;
            }
            catch (Exception ex)
            {
                // 处理可能的异常
                Debug.WriteLine($"EnsureRowVisible error: {ex.Message}");
            }
        }
private bool IsRowVisible(DataGridView _dataGridView, int rowIndex)
        {
            if (_dataGridView.FirstDisplayedScrollingRowIndex == -1)
                return false;
            int firstVisible = _dataGridView.FirstDisplayedScrollingRowIndex;
            int lastVisible = firstVisible + _dataGridView.DisplayedRowCount(true) - 1;
            return rowIndex >= firstVisible && rowIndex <= lastVisible;
        }
        private async void DataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            if (tabControl1.TabPages.Count == 2 && e.ColumnIndex <= 1)
            {
                if (子窗口 == null || 子窗口.IsDisposed)
                {
                    子窗口 = new ZCK子窗口(this);
                    子窗口.Show();
                    GXWZ更新子窗口位置();
                    string base64 = Mylist.ElementAt(e.RowIndex).kj控件信息字典["ok"].JTLJ截圖Base64;
                    if (base64.IsnullorEmpty())
                        base64 = Mylist.ElementAt(e.RowIndex).窗口完成圖片;
                    if (base64.IsnullorEmpty())
                        子窗口.TJWB添加文本(Newtonsoft.Json.JsonConvert.SerializeObject(Mylist.ElementAt(e.RowIndex), Newtonsoft.Json.Formatting.Indented));
                    else
                    {
                        using (Bitmap bitmap = UIZDGUI自動化工具.JQHY從Base64恢復截圖(base64))
                        {
                            // 临时保存到内存流
                            using (MemoryStream ms = new MemoryStream())
                            {
                                bitmap.Save(ms, ImageFormat.Png);
                                byte[] imageBytes = ms.ToArray();
                                // 转换为RTF格式
                                string rtfImage = @"{\rtf1{\pict\pngblip\picw" + bitmap.Width +
                                                @"\pich" + bitmap.Height +
                                                @"\picwgoal" + (bitmap.Width * 15) +
                                                @"\pichgoal" + (bitmap.Height * 15) +
                                                " " + BitConverter.ToString(imageBytes).Replace("-", "") + "}}";
                                // 插入到RichTextBox
                                子窗口.TJFW添加富文本(rtfImage, Mylist.ElementAt(e.RowIndex).kj控件信息字典["ok"].CK窗口.BT標題);
                            }
                        }
                    }
                }
                else if (子窗口.Visible)
                {
                    string base64 = Mylist.ElementAt(e.RowIndex).kj控件信息字典["ok"].JTLJ截圖Base64;
                    if (base64.IsnullorEmpty())
                        base64 = Mylist.ElementAt(e.RowIndex).窗口完成圖片;
                    if (base64.IsnullorEmpty())
                        子窗口.TJWB添加文本(Newtonsoft.Json.JsonConvert.SerializeObject(Mylist.ElementAt(e.RowIndex), Newtonsoft.Json.Formatting.Indented));
                    else
                    {
                        using (Bitmap bitmap = UIZDGUI自動化工具.JQHY從Base64恢復截圖(base64))
                        {
                            // 临时保存到内存流
                            using (MemoryStream ms = new MemoryStream())
                            {
                                bitmap.Save(ms, ImageFormat.Png);
                                byte[] imageBytes = ms.ToArray();
                                // 转换为RTF格式
                                string rtfImage = @"{\rtf1{\pict\pngblip\picw" + bitmap.Width +
                                                @"\pich" + bitmap.Height +
                                                @"\picwgoal" + (bitmap.Width * 15) +
                                                @"\pichgoal" + (bitmap.Height * 15) +
                                                " " + BitConverter.ToString(imageBytes).Replace("-", "") + "}}";
                                // 插入到RichTextBox
                                子窗口.TJFW添加富文本(rtfImage, Mylist.ElementAt(e.RowIndex).kj控件信息字典["ok"].CK窗口.BT標題);
                            }
                        }
                    }
                }
                else
                {
                    子窗口.Show();
                    GXWZ更新子窗口位置();
                }
            }
            if (e.ColumnIndex != 2)
                return;
            SaveFile SF = Mylist.ElementAt(e.RowIndex);
            SF.hv_handle = hv_DataCodeHandle1;
            SF.WindowID = hWindowControl1.HalconID;
cts?.Dispose();
            cts = new CancellationTokenSource();
            var q = await hs函數調用.InvokeAsync(SF.bz步驟信息.bzlx步驟類型.ToString(), SF, cts);
            ResultLabel.Text = q.ToString();
            this.TopMost = true;
            this.TopMost = false;
            if (子窗口 != null)
                if (子窗口.Visible == true)
                {
                    子窗口.TopMost = true;
                    子窗口.TopMost = false;
                }
        }
    }
}
