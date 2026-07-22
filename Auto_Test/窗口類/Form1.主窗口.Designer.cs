using System.Windows.Forms;
using Auto_Test.Theme;
namespace Auto_Test.窗口類
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
       
        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
#region Windows Form 設計工具產生的程式碼
        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.hWindowControl1 = new HalconDotNet.HWindowControl();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.刪除步驟 = new System.Windows.Forms.Button();
            this.清空 = new System.Windows.Forms.Button();
            this.保存腳本 = new System.Windows.Forms.Button();
            this.ActlistCombox = new System.Windows.Forms.ComboBox();
            this.kryptonTableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.kryptonTableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.kryptonTableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.刷新攝像頭 = new System.Windows.Forms.Button();
            this.打開攝像頭 = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.攝像頭combobox = new System.Windows.Forms.ComboBox();
            this.kryptonTableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.DataGridView1 = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kryptonTableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.復位 = new System.Windows.Forms.Button();
            this.kryptonPanel1 = new System.Windows.Forms.Panel();
            this.開始測試 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.kryptonTableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.kryptonStatusStrip1 = new System.Windows.Forms.StatusStrip();
            this.ResultLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.kryptonTableLayoutPanel1.SuspendLayout();
            this.kryptonTableLayoutPanel2.SuspendLayout();
            this.kryptonTableLayoutPanel6.SuspendLayout();
            this.panel1.SuspendLayout();
            this.kryptonTableLayoutPanel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1)).BeginInit();
            this.kryptonTableLayoutPanel4.SuspendLayout();
            this.kryptonPanel1.SuspendLayout();
            this.kryptonTableLayoutPanel5.SuspendLayout();
            this.kryptonStatusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.menuStrip.Location = new System.Drawing.Point(2, 2);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Padding = new System.Windows.Forms.Padding(4, 1, 0, 1);
            this.menuStrip.Size = new System.Drawing.Size(654, 24);
            this.menuStrip.TabIndex = 2;
            this.menuStrip.Text = "menuStrip1";
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Location = new System.Drawing.Point(2, 2);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(219, 282);
            this.tabControl1.TabIndex = 3;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.hWindowControl1);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(211, 256);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "掃碼影像";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // hWindowControl1
            // 
            this.hWindowControl1.BackColor = System.Drawing.Color.Black;
            this.hWindowControl1.BorderColor = System.Drawing.Color.Black;
            this.hWindowControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hWindowControl1.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hWindowControl1.Location = new System.Drawing.Point(2, 2);
            this.hWindowControl1.Name = "hWindowControl1";
            this.hWindowControl1.Size = new System.Drawing.Size(207, 252);
            this.hWindowControl1.TabIndex = 1;
            this.hWindowControl1.WindowSize = new System.Drawing.Size(207, 252);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.button1);
            this.tabPage2.Controls.Add(this.刪除步驟);
            this.tabPage2.Controls.Add(this.清空);
            this.tabPage2.Controls.Add(this.保存腳本);
            this.tabPage2.Controls.Add(this.ActlistCombox);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(211, 256);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "編輯步驟";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(9, 58);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(76, 23);
            this.button1.TabIndex = 10;
            this.button1.Text = "節點編輯";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // 刪除步驟
            // 
            this.刪除步驟.Location = new System.Drawing.Point(99, 56);
            this.刪除步驟.Margin = new System.Windows.Forms.Padding(2);
            this.刪除步驟.Name = "刪除步驟";
            this.刪除步驟.Size = new System.Drawing.Size(76, 27);
            this.刪除步驟.TabIndex = 4;
            this.刪除步驟.Text = "刪除步驟";
            this.刪除步驟.Click += new System.EventHandler(this.刪除步驟_Click);
            // 
            // 清空
            // 
            this.清空.Location = new System.Drawing.Point(99, 87);
            this.清空.Margin = new System.Windows.Forms.Padding(2);
            this.清空.Name = "清空";
            this.清空.Size = new System.Drawing.Size(76, 27);
            this.清空.TabIndex = 4;
            this.清空.Text = "清空步驟";
            this.清空.Click += new System.EventHandler(this.清空_Click);
            // 
            // 保存腳本
            // 
            this.保存腳本.Location = new System.Drawing.Point(11, 87);
            this.保存腳本.Margin = new System.Windows.Forms.Padding(2);
            this.保存腳本.Name = "保存腳本";
            this.保存腳本.Size = new System.Drawing.Size(74, 27);
            this.保存腳本.TabIndex = 4;
            this.保存腳本.Text = "保存腳本";
            this.保存腳本.Click += new System.EventHandler(this.保存腳本_Click);
            // 
            // ActlistCombox
            // 
            this.ActlistCombox.DropDownHeight = 420;
            this.ActlistCombox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.ActlistCombox.DropDownWidth = 200;
            this.ActlistCombox.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.ActlistCombox.IntegralHeight = false;
            this.ActlistCombox.ItemHeight = 17;
            this.ActlistCombox.Location = new System.Drawing.Point(4, 4);
            this.ActlistCombox.Margin = new System.Windows.Forms.Padding(2);
            this.ActlistCombox.MaxDropDownItems = 15;
            this.ActlistCombox.Name = "ActlistCombox";
            this.ActlistCombox.Size = new System.Drawing.Size(171, 25);
            this.ActlistCombox.TabIndex = 0;
            this.ActlistCombox.SelectedIndexChanged += new System.EventHandler(this.ActlistCombox_SelectedIndexChangedAsync);
            // 
            // kryptonTableLayoutPanel1
            // 
            this.kryptonTableLayoutPanel1.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.kryptonTableLayoutPanel1.ColumnCount = 2;
            this.kryptonTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.kryptonTableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.kryptonTableLayoutPanel1.Controls.Add(this.kryptonTableLayoutPanel2, 0, 0);
            this.kryptonTableLayoutPanel1.Controls.Add(this.kryptonTableLayoutPanel3, 1, 0);
            this.kryptonTableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonTableLayoutPanel1.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.kryptonTableLayoutPanel1.Location = new System.Drawing.Point(2, 2);
            this.kryptonTableLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonTableLayoutPanel1.Name = "kryptonTableLayoutPanel1";
            this.kryptonTableLayoutPanel1.RowCount = 1;
            this.kryptonTableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kryptonTableLayoutPanel1.Size = new System.Drawing.Size(650, 322);
            this.kryptonTableLayoutPanel1.TabIndex = 4;
            // 
            // kryptonTableLayoutPanel2
            // 
            this.kryptonTableLayoutPanel2.ColumnCount = 1;
            this.kryptonTableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kryptonTableLayoutPanel2.Controls.Add(this.tabControl1, 0, 0);
            this.kryptonTableLayoutPanel2.Controls.Add(this.kryptonTableLayoutPanel6, 0, 1);
            this.kryptonTableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonTableLayoutPanel2.Location = new System.Drawing.Point(2, 2);
            this.kryptonTableLayoutPanel2.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonTableLayoutPanel2.Name = "kryptonTableLayoutPanel2";
            this.kryptonTableLayoutPanel2.RowCount = 2;
            this.kryptonTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90F));
            this.kryptonTableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.kryptonTableLayoutPanel2.Size = new System.Drawing.Size(223, 318);
            this.kryptonTableLayoutPanel2.TabIndex = 4;
            // 
            // kryptonTableLayoutPanel6
            // 
            this.kryptonTableLayoutPanel6.ColumnCount = 3;
            this.kryptonTableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.kryptonTableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kryptonTableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.kryptonTableLayoutPanel6.Controls.Add(this.刷新攝像頭, 1, 0);
            this.kryptonTableLayoutPanel6.Controls.Add(this.打開攝像頭, 2, 0);
            this.kryptonTableLayoutPanel6.Controls.Add(this.panel1, 0, 0);
            this.kryptonTableLayoutPanel6.Location = new System.Drawing.Point(2, 288);
            this.kryptonTableLayoutPanel6.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonTableLayoutPanel6.Name = "kryptonTableLayoutPanel6";
            this.kryptonTableLayoutPanel6.RowCount = 1;
            this.kryptonTableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kryptonTableLayoutPanel6.Size = new System.Drawing.Size(219, 28);
            this.kryptonTableLayoutPanel6.TabIndex = 4;
            // 
            // 刷新攝像頭
            // 
            this.刷新攝像頭.Dock = System.Windows.Forms.DockStyle.Fill;
            this.刷新攝像頭.Location = new System.Drawing.Point(111, 2);
            this.刷新攝像頭.Margin = new System.Windows.Forms.Padding(2);
            this.刷新攝像頭.Name = "刷新攝像頭";
            this.刷新攝像頭.Size = new System.Drawing.Size(50, 24);
            this.刷新攝像頭.TabIndex = 1;
            this.刷新攝像頭.Text = "刷新";
            this.刷新攝像頭.Click += new System.EventHandler(this.刷新攝像頭_Click);
            // 
            // 打開攝像頭
            // 
            this.打開攝像頭.Location = new System.Drawing.Point(165, 2);
            this.打開攝像頭.Margin = new System.Windows.Forms.Padding(2);
            this.打開攝像頭.Name = "打開攝像頭";
            this.打開攝像頭.Size = new System.Drawing.Size(52, 24);
            this.打開攝像頭.TabIndex = 2;
            this.打開攝像頭.Text = "打開";
            this.打開攝像頭.Click += new System.EventHandler(this.打開攝像頭_ClickAsync);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.攝像頭combobox);
            this.panel1.Location = new System.Drawing.Point(3, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(103, 22);
            this.panel1.TabIndex = 3;
            // 
            // 攝像頭combobox
            // 
            this.攝像頭combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.攝像頭combobox.DropDownWidth = 206;
            this.攝像頭combobox.Location = new System.Drawing.Point(3, 2);
            this.攝像頭combobox.Margin = new System.Windows.Forms.Padding(2);
            this.攝像頭combobox.Name = "攝像頭combobox";
            this.攝像頭combobox.Size = new System.Drawing.Size(101, 20);
            this.攝像頭combobox.TabIndex = 0;
            // 
            // kryptonTableLayoutPanel3
            // 
            this.kryptonTableLayoutPanel3.ColumnCount = 2;
            this.kryptonTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 60F));
            this.kryptonTableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.kryptonTableLayoutPanel3.Controls.Add(this.DataGridView1, 0, 0);
            this.kryptonTableLayoutPanel3.Controls.Add(this.kryptonTableLayoutPanel4, 1, 0);
            this.kryptonTableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonTableLayoutPanel3.Location = new System.Drawing.Point(229, 2);
            this.kryptonTableLayoutPanel3.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonTableLayoutPanel3.Name = "kryptonTableLayoutPanel3";
            this.kryptonTableLayoutPanel3.RowCount = 1;
            this.kryptonTableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kryptonTableLayoutPanel3.Size = new System.Drawing.Size(419, 318);
            this.kryptonTableLayoutPanel3.TabIndex = 6;
            // 
            // DataGridView1
            // 
            this.DataGridView1.AllowUserToAddRows = false;
            this.DataGridView1.AllowUserToDeleteRows = false;
            this.DataGridView1.AllowUserToResizeColumns = false;
            this.DataGridView1.AllowUserToResizeRows = false;
            this.DataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells;
            this.DataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2});
            this.DataGridView1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.DataGridView1.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.DataGridView1.Location = new System.Drawing.Point(2, 2);
            this.DataGridView1.Margin = new System.Windows.Forms.Padding(2);
            this.DataGridView1.MultiSelect = false;
            this.DataGridView1.Name = "DataGridView1";
            this.DataGridView1.RowHeadersVisible = false;
            this.DataGridView1.RowHeadersWidth = 30;
            this.DataGridView1.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.DataGridView1.RowTemplate.Height = 31;
            this.DataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.DataGridView1.ShowCellToolTips = false;
            this.DataGridView1.ShowEditingIcon = false;
            this.DataGridView1.Size = new System.Drawing.Size(247, 314);
            this.DataGridView1.TabIndex = 0;
            this.DataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DataGridView1_CellClick);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "序號";
            this.Column1.MinimumWidth = 8;
            this.Column1.Name = "Column1";
            this.Column1.Resizable = System.Windows.Forms.DataGridViewTriState.False;
            this.Column1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column1.Width = 35;
            // 
            // Column2
            // 
            this.Column2.HeaderText = "步驟";
            this.Column2.MinimumWidth = 8;
            this.Column2.Name = "Column2";
            this.Column2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.Column2.Width = 35;
            // 
            // kryptonTableLayoutPanel4
            // 
            this.kryptonTableLayoutPanel4.ColumnCount = 1;
            this.kryptonTableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.kryptonTableLayoutPanel4.Controls.Add(this.復位, 0, 2);
            this.kryptonTableLayoutPanel4.Controls.Add(this.kryptonPanel1, 0, 1);
            this.kryptonTableLayoutPanel4.Controls.Add(this.button2, 0, 0);
            this.kryptonTableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonTableLayoutPanel4.Location = new System.Drawing.Point(253, 2);
            this.kryptonTableLayoutPanel4.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonTableLayoutPanel4.Name = "kryptonTableLayoutPanel4";
            this.kryptonTableLayoutPanel4.RowCount = 3;
            this.kryptonTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.kryptonTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 70F));
            this.kryptonTableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.kryptonTableLayoutPanel4.Size = new System.Drawing.Size(164, 314);
            this.kryptonTableLayoutPanel4.TabIndex = 1;
            // 
            // 復位
            // 
            this.復位.Dock = System.Windows.Forms.DockStyle.Fill;
            this.復位.Location = new System.Drawing.Point(2, 252);
            this.復位.Margin = new System.Windows.Forms.Padding(2);
            this.復位.Name = "復位";
            this.復位.Size = new System.Drawing.Size(160, 60);
            this.復位.TabIndex = 1;
            this.復位.Text = "復位";
            this.復位.Click += new System.EventHandler(this.復位Click);
            // 
            // kryptonPanel1
            // 
            this.kryptonPanel1.Controls.Add(this.開始測試);
            this.kryptonPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonPanel1.Location = new System.Drawing.Point(2, 33);
            this.kryptonPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonPanel1.Name = "kryptonPanel1";
            this.kryptonPanel1.Size = new System.Drawing.Size(160, 215);
            this.kryptonPanel1.TabIndex = 2;
            // 
            // 開始測試
            // 
            this.開始測試.Dock = System.Windows.Forms.DockStyle.Fill;
            this.開始測試.Location = new System.Drawing.Point(0, 0);
            this.開始測試.Margin = new System.Windows.Forms.Padding(2);
            this.開始測試.Name = "開始測試";
            this.開始測試.Size = new System.Drawing.Size(160, 215);
            this.開始測試.TabIndex = 0;
            this.開始測試.Text = "開始測試";
            this.開始測試.Click += new System.EventHandler(this.開始測試_Click);
            // 
            // button2
            // 
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.Location = new System.Drawing.Point(3, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(158, 25);
            this.button2.TabIndex = 3;
            this.button2.Text = "故障";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // kryptonTableLayoutPanel5
            // 
            this.kryptonTableLayoutPanel5.ColumnCount = 1;
            this.kryptonTableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.kryptonTableLayoutPanel5.Controls.Add(this.kryptonTableLayoutPanel1, 0, 0);
            this.kryptonTableLayoutPanel5.Controls.Add(this.kryptonStatusStrip1, 0, 1);
            this.kryptonTableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonTableLayoutPanel5.Location = new System.Drawing.Point(2, 26);
            this.kryptonTableLayoutPanel5.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonTableLayoutPanel5.Name = "kryptonTableLayoutPanel5";
            this.kryptonTableLayoutPanel5.RowCount = 2;
            this.kryptonTableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 90.09009F));
            this.kryptonTableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 9.90991F));
            this.kryptonTableLayoutPanel5.Size = new System.Drawing.Size(654, 362);
            this.kryptonTableLayoutPanel5.TabIndex = 7;
            // 
            // kryptonStatusStrip1
            // 
            this.kryptonStatusStrip1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.kryptonStatusStrip1.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.kryptonStatusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ResultLabel});
            this.kryptonStatusStrip1.Location = new System.Drawing.Point(0, 326);
            this.kryptonStatusStrip1.Name = "kryptonStatusStrip1";
            this.kryptonStatusStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.ManagerRenderMode;
            this.kryptonStatusStrip1.Size = new System.Drawing.Size(654, 36);
            this.kryptonStatusStrip1.TabIndex = 10;
            this.kryptonStatusStrip1.Text = "kryptonStatusStrip1";
            // 
            // ResultLabel
            // 
            this.ResultLabel.Name = "ResultLabel";
            this.ResultLabel.Size = new System.Drawing.Size(43, 31);
            this.ResultLabel.Text = "Status";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(658, 390);
            this.Controls.Add(this.kryptonTableLayoutPanel5);
            this.Controls.Add(this.menuStrip);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Padding = new System.Windows.Forms.Padding(2);
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Show;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Auto_Test";
            this.Activated += new System.EventHandler(this.Form1激活);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.tabPage2.ResumeLayout(false);
            this.kryptonTableLayoutPanel1.ResumeLayout(false);
            this.kryptonTableLayoutPanel2.ResumeLayout(false);
            this.kryptonTableLayoutPanel6.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.kryptonTableLayoutPanel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DataGridView1)).EndInit();
            this.kryptonTableLayoutPanel4.ResumeLayout(false);
            this.kryptonPanel1.ResumeLayout(false);
            this.kryptonTableLayoutPanel5.ResumeLayout(false);
            this.kryptonTableLayoutPanel5.PerformLayout();
            this.kryptonStatusStrip1.ResumeLayout(false);
            this.kryptonStatusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.TableLayoutPanel kryptonTableLayoutPanel1;
        private System.Windows.Forms.TableLayoutPanel kryptonTableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel kryptonTableLayoutPanel3;
        public DataGridView DataGridView1;
        private System.Windows.Forms.TableLayoutPanel kryptonTableLayoutPanel4;
        private Button 開始測試;
        private Button 復位;
        private ComboBox ActlistCombox;
        private Button 刪除步驟;
        private Button 清空;
        private Button 保存腳本;
        private System.Windows.Forms.TableLayoutPanel kryptonTableLayoutPanel5;
        private Panel kryptonPanel1;
        private System.Windows.Forms.TableLayoutPanel kryptonTableLayoutPanel6;
        private ComboBox 攝像頭combobox;
        private Button 刷新攝像頭;
        private Button 打開攝像頭;
        private StatusStrip kryptonStatusStrip1;
        public System.Windows.Forms.ToolStripStatusLabel ResultLabel;
        private DataGridViewTextBoxColumn Column1;
        private DataGridViewTextBoxColumn Column2;
        private Panel panel1;
        private Button button1;
        private HalconDotNet.HWindowControl hWindowControl1;
        private Button button2;
    }
}
