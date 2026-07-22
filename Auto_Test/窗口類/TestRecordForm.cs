using System;
using System.Data;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
    public partial class TestRecordForm : Form
    {
        private readonly TestRecordManager _recordManager;
        private DateTimePicker dtpStartDate;
        private DateTimePicker dtpEndDate;
        private ComboBox cmbModel;
        private Button btnQuery;
        private DataGridView dgvDailyStats;
        private DataGridView dgvHourlyStats;
        private DataGridView dgvFailedSteps;
        private TabControl tabControl;
        public TestRecordForm()
        {
            _recordManager = new TestRecordManager();
            InitializeDynamicComponents();
            this.Shown += async (s, e) => await LoadDataAsync();
        }
        private void InitializeDynamicComponents()
        {
            this.Text = "測試記錄查詢".Gettext();
            this.Size = new Size(1000, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            // 日期选择区域
            var datePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 80,
                BackColor = Color.LightGray
            };
            var lblStartDate = new Label
            {
                Text = "開始日期:".Gettext(),
                Location = new Point(10, 15),
                Size = new Size(60, 20)
            };
            dtpStartDate = new DateTimePicker
            {
                Location = new Point(80, 12),
                Size = new Size(120, 20),
                Value = DateTime.Today.AddDays(-7)
            };
            var lblEndDate = new Label
            {
                Text = "結束日期:".Gettext(),
                Location = new Point(220, 15),
                Size = new Size(60, 20)
            };
            dtpEndDate = new DateTimePicker
            {
                Location = new Point(290, 12),
                Size = new Size(120, 20),
                Value = DateTime.Today
            };
            var lblModel = new Label
            {
                Text = "機種:".Gettext(),
                Location = new Point(430, 15),
                Size = new Size(40, 20)
            };
            cmbModel = new ComboBox
            {
                Location = new Point(480, 12),
                Size = new Size(150, 20),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbModel.Items.Add("全部機種".Gettext());
            btnQuery = new Button
            {
                Text = "查詢".Gettext(),
                Location = new Point(650, 10),
                Size = new Size(80, 30)
            };
            btnQuery.Click += BtnQuery_Click;
            datePanel.Controls.AddRange(new Control[] { lblStartDate, dtpStartDate, lblEndDate, dtpEndDate, lblModel, cmbModel, btnQuery });
            // 选项卡控件
            tabControl = new TabControl
            {
                Dock = DockStyle.Fill
            };
            // 日统计选项卡
            var tabDaily = new TabPage("日統計".Gettext());
            dgvDailyStats = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabDaily.Controls.Add(dgvDailyStats);
            // 小时统计选项卡
            var tabHourly = new TabPage("小時統計".Gettext());
            dgvHourlyStats = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabHourly.Controls.Add(dgvHourlyStats);
            // 失败步骤选项卡
            var tabFailedSteps = new TabPage("失敗步驟排名".Gettext());
            dgvFailedSteps = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            tabFailedSteps.Controls.Add(dgvFailedSteps);
            tabControl.TabPages.AddRange(new TabPage[] { tabDaily, tabHourly, tabFailedSteps });
            this.Controls.AddRange(new Control[] { tabControl, datePanel });
        }
        private void BtnQuery_Click(object sender, EventArgs e)
        {
            _ = LoadDataAsync();
        }
        private async Task LoadDataAsync()
        {
            try
            {
                var startDate = dtpStartDate.Value.Date;
                var endDate = dtpEndDate.Value.Date;
                var selectedModel = cmbModel.SelectedItem?.ToString();
                if (cmbModel.Items.Count == 1)
                {
                    await LoadModelListAsync(startDate, endDate);
                }
                var dailyStats = await _recordManager.GetDailyStatsAsync(startDate, endDate, selectedModel);
                AddDailyStatsSummaryRow(dailyStats);
                dgvDailyStats.DataSource = dailyStats;
                FormatDailyStatsGrid();
                var hourlyStats = await _recordManager.GetHourlyStatsAsync(DateTime.Today, selectedModel);
                AddHourlyStatsSummaryRow(hourlyStats);
                dgvHourlyStats.DataSource = hourlyStats;
                FormatHourlyStatsGrid();
                var failedSteps = await _recordManager.GetFailedStepStatsAsync(startDate, endDate, selectedModel);
                AddFailedStepsSummaryRow(failedSteps);
                dgvFailedSteps.DataSource = failedSteps;
                FormatFailedStepsGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查詢失敗: {ex.Message}".Gettext(), "錯誤".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        /// <summary>
        /// 添加日统计汇总行
        /// </summary>
        private void AddDailyStatsSummaryRow(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0)
                return;
            DataRow summaryRow = dataTable.NewRow();
            summaryRow["TestDate"] = "匯總".Gettext();
            summaryRow["TotalTests"] = dataTable.Compute("SUM(TotalTests)", "");
            summaryRow["PassCount"] = dataTable.Compute("SUM(PassCount)", "");
            summaryRow["FailedCount"] = dataTable.Compute("SUM(FailedCount)", "");
            summaryRow["BreakCount"] = dataTable.Compute("SUM(BreakCount)", "");
            // 计算平均耗时（总耗时/总测试数）
            int totalTests = Convert.ToInt32(summaryRow["TotalTests"]);
            if (totalTests > 0)
            {
                double totalDuration = 0;
                foreach (DataRow row in dataTable.Rows)
                {
                    if (!row.IsNull("AvgDuration"))
                    {
                        totalDuration += Convert.ToDouble(row["AvgDuration"]) * Convert.ToInt32(row["TotalTests"]);
                    }
                }
                summaryRow["AvgDuration"] = Math.Round(totalDuration / totalTests, 2);
            }
            // 计算通过率（通过数/总测试数）
            if (totalTests > 0)
            {
                int passCount = Convert.ToInt32(summaryRow["PassCount"]);
                summaryRow["PassRate"] = Math.Round((double)passCount / totalTests * 100, 2);
            }
            dataTable.Rows.InsertAt(summaryRow, 0);
        }
        /// <summary>
        /// 添加小时统计汇总行
        /// </summary>
        private void AddHourlyStatsSummaryRow(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0)
                return;
            DataRow summaryRow = dataTable.NewRow();
            summaryRow["TestHour"] = "匯總".Gettext();
            summaryRow["TotalTests"] = dataTable.Compute("SUM(TotalTests)", "");
            summaryRow["PassCount"] = dataTable.Compute("SUM(PassCount)", "");
            summaryRow["FailedCount"] = dataTable.Compute("SUM(FailedCount)", "");
            summaryRow["BreakCount"] = dataTable.Compute("SUM(BreakCount)", "");
            dataTable.Rows.InsertAt(summaryRow, 0);
        }
        /// <summary>
        /// 添加失败步骤统计汇总行
        /// </summary>
        private void AddFailedStepsSummaryRow(DataTable dataTable)
        {
            if (dataTable.Rows.Count == 0)
                return;
            DataRow summaryRow = dataTable.NewRow();
            summaryRow["StepName"] = "匯總".Gettext();
            summaryRow["FailureCount"] = dataTable.Compute("SUM(FailureCount)", "");
            // 计算总失败率（失败次数/总测试数）
            int totalFailures = Convert.ToInt32(summaryRow["FailureCount"]);
            summaryRow["FailureRate"] = Math.Round((double)totalFailures / totalFailures * 100, 2); // 100%，因为所有行都是失败的
            dataTable.Rows.InsertAt(summaryRow, 0);
        }
        private async Task LoadModelListAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                var models = await _recordManager.GetAllStationsAsync(startDate, endDate);
                foreach (var model in models)
                {
                    cmbModel.Items.Add(model);
                }
                cmbModel.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加載機種列表失敗: {ex.Message}".Gettext(), "錯誤".Gettext(), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FormatDailyStatsGrid()
        {
            if (dgvDailyStats.Columns.Count > 0)
            {
                dgvDailyStats.Columns["TestDate"].HeaderText = "測試日期".Gettext();
                dgvDailyStats.Columns["TotalTests"].HeaderText = "總測試數".Gettext();
                dgvDailyStats.Columns["PassCount"].HeaderText = "通過數".Gettext();
                dgvDailyStats.Columns["FailedCount"].HeaderText = "失敗數".Gettext();
                dgvDailyStats.Columns["BreakCount"].HeaderText = "中斷數".Gettext();
                dgvDailyStats.Columns["AvgDuration"].HeaderText = "平均耗時(秒)".Gettext();
                dgvDailyStats.Columns["PassRate"].HeaderText = "通過率(%)".Gettext();
                // 设置数字格式
                dgvDailyStats.Columns["PassRate"].DefaultCellStyle.Format = "F2";
                dgvDailyStats.Columns["AvgDuration"].DefaultCellStyle.Format = "F2";
            }
        }
        private void FormatHourlyStatsGrid()
        {
            if (dgvHourlyStats.Columns.Count > 0)
            {
                dgvHourlyStats.Columns["TestHour"].HeaderText = "小時".Gettext();
                dgvHourlyStats.Columns["TotalTests"].HeaderText = "總測試數".Gettext();
                dgvHourlyStats.Columns["PassCount"].HeaderText = "通過數".Gettext();
                dgvHourlyStats.Columns["FailedCount"].HeaderText = "失敗數".Gettext();
                dgvHourlyStats.Columns["BreakCount"].HeaderText = "中斷數".Gettext();
            }
        }
        private void FormatFailedStepsGrid()
        {
            if (dgvFailedSteps.Columns.Count > 0)
            {
                dgvFailedSteps.Columns["StepName"].HeaderText = "失敗步驟".Gettext();
                dgvFailedSteps.Columns["FailureCount"].HeaderText = "失敗次數".Gettext();
                dgvFailedSteps.Columns["FailureRate"].HeaderText = "失敗率(%)".Gettext();
                dgvFailedSteps.Columns["FailureRate"].DefaultCellStyle.Format = "F2";
            }
        }
    }
}