using System.Windows.Forms;

namespace Auto_Test.Theme
{
    public static class ControlExtensions
    {
        public static void ApplyTheme(this Control control)
        {
            control.Font = ThemeConfig.Fonts.Primary;
            if (control is Label label)
            {
                label.ForeColor = ThemeConfig.Colors.TextPrimary;
            }
        }

        public static void ApplyDataGridTheme(this DataGridView dgv)
        {
            dgv.Font = ThemeConfig.Fonts.DataGrid;
            dgv.BackgroundColor = ThemeConfig.Colors.PanelBackground;
            dgv.ColumnHeadersDefaultCellStyle.Font = ThemeConfig.Fonts.DataGrid;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = ThemeConfig.Colors.TextPrimary;
            dgv.DefaultCellStyle.Font = ThemeConfig.Fonts.DataGrid;
            dgv.DefaultCellStyle.ForeColor = ThemeConfig.Colors.TextPrimary;
        }

        public static void ApplyMenuTheme(this MenuStrip menuStrip)
        {
            menuStrip.Font = ThemeConfig.Fonts.Menu;
        }

        public static void ApplyButtonTheme(this Button button)
        {
            button.Font = ThemeConfig.Fonts.Button;
        }

        public static void ApplyStatusLabelTheme(this ToolStripStatusLabel label)
        {
            label.Font = ThemeConfig.Fonts.Label;
            label.ForeColor = ThemeConfig.Colors.TextPrimary;
        }

        public static void ApplyComboBoxTheme(this ComboBox comboBox)
        {
            comboBox.Font = ThemeConfig.Fonts.Primary;
        }

        public static void ApplyTextBoxTheme(this TextBox textBox)
        {
            textBox.Font = ThemeConfig.Fonts.Primary;
        }

        public static void ApplyLogTheme(this RichTextBox richTextBox)
        {
            richTextBox.Font = ThemeConfig.Fonts.Log;
        }
    }
}
