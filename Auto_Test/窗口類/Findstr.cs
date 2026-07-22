using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class MainForm : Form
    {
        private string currentFilePath = "";
        private bool isModified = false;
        public MainForm()
        {
            SetupUI();
            SetupEventHandlers();
            UpdateTitle();
        }
        private void SetupUI()
        {
            // 主界面设置
            this.Text = "C# 文件搜索工具";
            this.Size = new Size(900, 600);
            this.Font = new Font("Segoe UI", 10);
            // 菜单栏
            var menuStrip = new MenuStrip();
            var fileMenu = new ToolStripMenuItem("文件(&F)");
            var openMenuItem = new ToolStripMenuItem("打开(&O)...", null, (s, e) => OpenFile(), Keys.Control | Keys.O);
            var saveMenuItem = new ToolStripMenuItem("保存(&S)", null, (s, e) => SaveFile(), Keys.Control | Keys.S);
            var saveAsMenuItem = new ToolStripMenuItem("另存为(&A)...", null, (s, e) => SaveFileAs());
            var exitMenuItem = new ToolStripMenuItem("退出(&X)", null, (s, e) => this.Close());
            fileMenu.DropDownItems.AddRange(new ToolStripItem[]
       {
    openMenuItem,
    saveMenuItem,
    saveAsMenuItem,
    new ToolStripSeparator(),
    exitMenuItem
       }); menuStrip.Items.Add(fileMenu);
            this.Controls.Add(menuStrip);
            // 工具栏
            var toolStrip = new ToolStrip();
            var openButton = new ToolStripButton("打开", null, (s, e) => OpenFile());
            var saveButton = new ToolStripButton("保存", null, (s, e) => SaveFile());
            toolStrip.Items.AddRange(new ToolStripItem[] { openButton, saveButton });
            this.Controls.Add(toolStrip);
            // 状态栏
            statusBar = new StatusStrip();
            fileStatusLabel = new ToolStripStatusLabel();
            modStatusLabel = new ToolStripStatusLabel();
            searchStatusLabel = new ToolStripStatusLabel();
            statusBar.Items.AddRange(new ToolStripItem[] {
                fileStatusLabel,
                modStatusLabel,
                searchStatusLabel
            });
            this.Controls.Add(statusBar);
            // 文本编辑区
            txtCode = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Both,
                Font = new Font("Consolas", 11),
                AcceptsTab = true,
                WordWrap = false
            };
            // 搜索控制区
            pnlSearch = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.Lavender,
                Padding = new Padding(10)
            };
            lblSearch = new Label { Text = "搜索字符串:", AutoSize = true, Location = new Point(15, 15) };
            txtSearch = new TextBox { Size = new Size(300, 30), Location = new Point(120, 12) };
            chkCase = new CheckBox { Text = "区分大小写", AutoSize = true, Location = new Point(15, 55) };
            chkWholeWord = new CheckBox { Text = "全词匹配", AutoSize = true, Location = new Point(150, 55) };
            btnSearch = new Button { Text = "搜索", Size = new Size(100, 30), Location = new Point(430, 12) };
            btnExport = new Button { Text = "导出结果", Size = new Size(100, 30), Location = new Point(430, 55) };
            btnCopyAll = new Button { Text = "复制所有结果", Size = new Size(120, 30), Location = new Point(550, 55) };
            // 结果展示区
            splitContainer = new SplitContainer
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = 300
            };
            resultsList = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                Dock = DockStyle.Fill,
                MultiSelect = true
            };
            resultsList.Columns.Add("行号", 80, HorizontalAlignment.Left);
            resultsList.Columns.Add("位置", 80, HorizontalAlignment.Left);
            resultsList.Columns.Add("匹配内容", 600, HorizontalAlignment.Left);
            // 添加控件
            pnlSearch.Controls.AddRange(new Control[] {
                lblSearch, txtSearch, chkCase, chkWholeWord,
                btnSearch, btnExport, btnCopyAll
            });
            splitContainer.Panel1.Controls.Add(resultsList);
            splitContainer.Panel2.Controls.Add(txtCode);
            // 设置控件层次结构
            this.Controls.Add(splitContainer);
            this.Controls.Add(pnlSearch);
            this.Controls.Add(toolStrip);
            this.Controls.Add(menuStrip);
            this.Controls.Add(statusBar);
        }
        private void SetupEventHandlers()
        {
            btnSearch.Click += (s, e) => Search();
            btnExport.Click += (s, e) => ExportResults();
            btnCopyAll.Click += (s, e) => CopyAllResults();
            resultsList.SelectedIndexChanged += ResultsList_SelectedIndexChanged;
            txtCode.TextChanged += (s, e) =>
            {
                isModified = true;
                UpdateTitle();
            };
        }
        private void OpenFile()
        {
            using (var dialog = new OpenFileDialog())
            {
                dialog.Filter = "C# 文件|*.cs|所有文件|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        currentFilePath = dialog.FileName;
                        txtCode.Text = File.ReadAllText(currentFilePath, Encoding.UTF8);
                        isModified = false;
                        UpdateTitle();
                        UpdateStatusBar();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"打开文件时出错: {ex.Message}", "错误",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void SaveFile()
        {
            if (string.IsNullOrEmpty(currentFilePath))
            {
                SaveFileAs();
                return;
            }
            try
            {
                File.WriteAllText(currentFilePath, txtCode.Text, Encoding.UTF8);
                isModified = false;
                UpdateTitle();
                UpdateStatusBar();
                MessageBox.Show("文件保存成功".Gettext(), "保存".Gettext(),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"保存文件时出错: ".Gettext() + ex.Message, "错误".Gettext(),
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SaveFileAs()
        {
            using (var dialog = new SaveFileDialog())
            {
                dialog.Filter = "C# 文件|*.cs|所有文件|*.*";
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = dialog.FileName;
                    SaveFile();
                }
            }
        }
        private void Search()
        {
            // 重置状态
            searchResults.Clear();
            resultsList.Items.Clear();
            searchStatusLabel.Text = "";
            string searchText = txtSearch.Text;
            string fileContent = txtCode.Text;
            if (string.IsNullOrWhiteSpace(searchText))
            {
                MessageBox.Show("请输入要搜索的字符串".Gettext(), "提示".Gettext(),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (string.IsNullOrEmpty(fileContent))
            {
                MessageBox.Show("没有内容可搜索".Gettext(), "提示".Gettext(),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            bool matchCase = chkCase.Checked;
            bool wholeWord = chkWholeWord.Checked;
            // 执行搜索
            FindAllOccurrences(fileContent, searchText, matchCase, wholeWord);
            if (searchResults.Count == 0)
            {
                resultsList.Items.Add(new ListViewItem(new[] { "无", "结果", "未找到匹配项" }));
                searchStatusLabel.Text = "未找到匹配项";
                return;
            }
            // 在列表视图中显示结果
            foreach (var result in searchResults)
            {
                string lineText = fileContent.Substring(result.LineStartIndex, result.LineEndIndex - result.LineStartIndex);
                string matchInContext = GetMatchContext(lineText, result.LinePosition);
                string[] row = {
                    $"{result.LineNumber}",
                    $"{result.LinePosition}",
                    matchInContext
                };
                resultsList.Items.Add(new ListViewItem(row) { Tag = result });
            }
            searchStatusLabel.Text = $"找到 {searchResults.Count} 个匹配项";
        }
        private void FindAllOccurrences(string input, string search, bool matchCase, bool wholeWord)
        {
            StringComparison comparison = matchCase ?
                StringComparison.Ordinal :
                StringComparison.OrdinalIgnoreCase;
            string[] lines = input.Split('\n');
            for (int lineNum = 0; lineNum < lines.Length; lineNum++)
            {
                string line = lines[lineNum];
                int startIndex = 0;
                while (startIndex < line.Length)
                {
                    int matchIndex = line.IndexOf(search, startIndex, comparison);
                    if (matchIndex == -1) break;
                    // 全词匹配检查
                    if (wholeWord && !IsWholeWord(line, matchIndex, search.Length))
                    {
                        startIndex = matchIndex + 1;
                        continue;
                    }
                    // 计算实际位置
                    int lineStartPos = GetLineStartOffset(lines, lineNum);
                    int globalStartIndex = lineStartPos + matchIndex;
                    int lineStartIndex = lineStartPos;
                    int lineEndIndex = lineStartPos + line.Length;
                    // 添加结果
                    var searchResult = new SearchResult
                    {
                        StartIndex = globalStartIndex,
                        LineNumber = lineNum + 1,
                        LinePosition = matchIndex + 1,
                        LineStartIndex = lineStartIndex,
                        LineEndIndex = lineEndIndex,
                        MatchedText = search
                    };
                    searchResults.Add(searchResult);
                    // 移动到下一个位置
                    startIndex = matchIndex + search.Length;
                }
            }
        }
        private int GetLineStartOffset(string[] lines, int lineIndex)
        {
            int offset = 0;
            for (int i = 0; i < lineIndex; i++)
            {
                // +1 是用于换行符
                offset += lines[i].Length + 1;
            }
            return offset;
        }
        private bool IsWholeWord(string line, int start, int length)
        {
            // 检查左边字符
            if (start > 0 && char.IsLetterOrDigit(line[start - 1]))
                return false;
            // 检查右边字符
            int end = start + length;
            if (end < line.Length && char.IsLetterOrDigit(line[end]))
                return false;
            return true;
        }
        private string GetMatchContext(string line, int position)
        {
            // 将位置从1-based转为0-based
            int posIndex = position - 1;
            if (posIndex < 0 || posIndex >= line.Length)
                return "<位置错误>";
            // 限制最大显示长度
            const int maxContextLength = 100;
            int start = Math.Max(0, posIndex - (maxContextLength / 2));
            int end = Math.Min(line.Length, posIndex + (maxContextLength / 2));
            return line.Substring(start, end - start);
        }
        private void ResultsList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (resultsList.SelectedItems.Count > 0)
            {
                var selectedItem = resultsList.SelectedItems[0];
                if (selectedItem.Tag is SearchResult result)
                {
                    // 定位到文本框中的位置
                    txtCode.SelectionStart = result.StartIndex;
                    txtCode.SelectionLength = result.MatchedText.Length;
                    txtCode.ScrollToCaret();
                    txtCode.Focus();
                }
            }
        }
        private void ExportResults()
        {
            if (searchResults.Count == 0)
            {
                MessageBox.Show("没有可导出的结果".Gettext(), "导出".Gettext(),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            StringBuilder output = new StringBuilder();
            output.AppendLine($"搜索字符串: \"{txtSearch.Text}\"");
            output.AppendLine($"文件: {currentFilePath}");
            output.AppendLine($"时间: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            output.AppendLine($"匹配数量: {searchResults.Count}");
            output.AppendLine();
            output.AppendLine("详细匹配结果:");
            output.AppendLine();
            string inputText = txtCode.Text;
            foreach (var result in searchResults)
            {
                int lineStart = result.LineStartIndex;
                int lineEnd = result.LineEndIndex;
                if (lineEnd > inputText.Length)
                    lineEnd = inputText.Length;
                int lineLength = lineEnd - lineStart;
                string lineText = inputText.Substring(lineStart, lineLength)
                    .Replace("\r", "")
                    .Replace("\n", "");
                output.AppendLine($"行号: {result.LineNumber}, 位置: {result.LinePosition}");
                output.AppendLine(lineText);
                // 添加一个指示器标记匹配位置
                output.Append(new string(' ', Math.Max(0, result.LinePosition - 1)));
                output.AppendLine(new string('^', result.MatchedText.Length));
                output.AppendLine();
            }
            // 提示用户选择保存位置
            using (var saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "文本文件|*.txt|所有文件|*.*";
                saveDialog.Title = "导出搜索结果";
                saveDialog.FileName = $"SearchResults_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        File.WriteAllText(saveDialog.FileName, output.ToString());
                        MessageBox.Show("导出成功！".Gettext(), "完成".Gettext(),
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"导出失败: ".Gettext() + ex.Message, "错误".Gettext(),
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
        private void CopyAllResults()
        {
            if (searchResults.Count == 0)
            {
                MessageBox.Show("没有可导出的结果".Gettext(), "导出".Gettext(),
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            StringBuilder output = new StringBuilder();
            string inputText = txtCode.Text;
            foreach (var result in searchResults)
            {
                int lineStart = result.LineStartIndex;
                int lineEnd = result.LineEndIndex;
                if (lineEnd > inputText.Length)
                    lineEnd = inputText.Length;
                int lineLength = lineEnd - lineStart;
                string lineText = inputText.Substring(lineStart, lineLength)
                    .Replace("\r", "")
                    .Replace("\n", "");
                output.AppendLine(lineText);
            }
            Clipboard.SetText(output.ToString());
            MessageBox.Show($"{searchResults.Count} " + "个匹配行的内容已复制到剪贴板".Gettext(), "复制成功".Gettext(),
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void UpdateTitle()
        {
            string fileName = Path.GetFileName(currentFilePath);
            if (string.IsNullOrEmpty(fileName)) fileName = "新文件";
            this.Text = $"{fileName}{(isModified ? "*" : "")} - C# 文件搜索工具";
        }
        private void UpdateStatusBar()
        {
            // 更新文件状态标签
            if (!string.IsNullOrEmpty(currentFilePath))
            {
                fileStatusLabel.Text = Path.GetFileName(currentFilePath);
                fileStatusLabel.ToolTipText = currentFilePath;
            }
            else
            {
                fileStatusLabel.Text = "无文件打开";
                fileStatusLabel.ToolTipText = "";
            }
            // 更新修改状态标签
            modStatusLabel.Text = isModified ? "已修改" : "未修改";
            // 确保状态栏项目保持适当宽度
            fileStatusLabel.Width = 200;
            modStatusLabel.Width = 100;
            searchStatusLabel.Spring = true; // 填充剩余空间
        }
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isModified)
            {
                var result = MessageBox.Show("文件已修改，是否保存？".Gettext(), "保存文件".Gettext(),
                    MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    SaveFile();
                }
                else if (result == DialogResult.Cancel)
                {
                    e.Cancel = true;
                }
            }
        }
        // UI 控件声明
        private StatusStrip statusBar;
        private ToolStripStatusLabel fileStatusLabel;
        private ToolStripStatusLabel modStatusLabel;
        private ToolStripStatusLabel searchStatusLabel;
        private TextBox txtCode;
        private Panel pnlSearch;
        private Label lblSearch;
        private TextBox txtSearch;
        private CheckBox chkCase;
        private CheckBox chkWholeWord;
        private Button btnSearch;
        private Button btnExport;
        private Button btnCopyAll;
        private SplitContainer splitContainer;
        private ListView resultsList;
        // 数据存储
        private List<SearchResult> searchResults = new List<SearchResult>();
        // 搜索结果内部类
        private class SearchResult
        {
            public int StartIndex { get; set; }
            public int LineNumber { get; set; }
            public int LinePosition { get; set; }
            public int LineStartIndex { get; set; }
            public int LineEndIndex { get; set; }
            public string MatchedText { get; set; }
        }
    }
}