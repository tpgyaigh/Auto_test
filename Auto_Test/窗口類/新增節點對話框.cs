using Auto_Test.基礎設施;
using Auto_Test.Services;
using System;
using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    public partial class 新增節點對話框 : Form
    {
        public JobType 選定的動作類型 { get; private set; }
        public string 節點標題 { get; private set; }
        public string UI標題 { get; private set; }
        public 新增節點對話框()
        {
            InitializeComponent();
            初始化動作類型下拉框();
            SystemLanguage.Instance.Init每個控件(this);
        }
        private void 初始化動作類型下拉框()
        {
            var displayList = Extentions.GetJobTypeDisplayList();
            foreach (var item in displayList)
            {
                cmbActionType.Items.Add(item.Gettext());
            }
            if (cmbActionType.Items.Count > 0)
            {
                cmbActionType.SelectedIndex = 0;
            }
        }
        private void btnOk_Click(object sender, EventArgs e)
        {
            選定的動作類型 = cmbActionType.SelectedItem.ToString().GetJobtype();
            節點標題 = "新步驟".Gettext();
            UI標題 = "待編輯".Gettext();
DialogResult = DialogResult.OK;
            Close();
        }
        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}