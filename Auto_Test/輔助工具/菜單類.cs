using System;
using System.Drawing;
using System.Windows.Forms;
namespace Auto_Test.輔助工具
{
    public class UniversalMenuBuilder
    {
        public static ToolStripMenuItem CreateMenu(
            ToolStripItemCollection parent,
            string[] menuPath,
            EventHandler clickHandler = null,
            MenuConfig config = null)
        {
            if (parent == null || menuPath == null || menuPath.Length < 1 || menuPath.Length > 3)
                throw new ArgumentException("菜单路径参数无效");
            config = config ?? new MenuConfig();
            ToolStripItemCollection currentLevel = parent;
            ToolStripMenuItem lastCreatedItem = null;
            try
            {
                for (int level = 0; level < menuPath.Length; level++)
                {
                    string itemText = menuPath[level];
                    ToolStripMenuItem existingItem = FindMenuItem(currentLevel, itemText);
                    if (existingItem != null)
                    {
                        currentLevel = existingItem.DropDownItems;
                        lastCreatedItem = existingItem;
                        continue;
                    }
                    ToolStripMenuItem newItem = new ToolStripMenuItem(itemText)
                    {
                        Enabled = config.Enabled,
                        Visible = true,
                        AutoSize = true,
                        ShortcutKeys = config.ShortcutKeys,
                        ShowShortcutKeys = config.ShowShortcut,
                        ToolTipText = config.Tooltip,
                        Checked = config.isSelected,
                    };
                    ApplyMenuItemStyle(newItem, level, config);
                    currentLevel.Add(newItem);
                    currentLevel = newItem.DropDownItems;
                    lastCreatedItem = newItem;
                    if (level == menuPath.Length - 1 && clickHandler != null)
                        newItem.Click += clickHandler;
                }
                return lastCreatedItem;
            }
            catch (Exception ex)
            {
                throw new MenuCreationException("菜单创建失败", ex);
            }
        }
        public static void SetMESelected(ToolStripMenuItem tm)
        {
            ToolStripMenuItem tparant = tm.OwnerItem as ToolStripMenuItem;
            if (tparant != null)
            {
                foreach (var item in tparant.DropDownItems)
                {
                    if (item is ToolStripMenuItem menuSibling)
                    {
                        menuSibling.Checked = (menuSibling.Text == tm.Text);
                    }
                }
            }
        }
        public static void SetMEUnSelected(ToolStripMenuItem tm)
        {
            ToolStripMenuItem tparant = tm.OwnerItem as ToolStripMenuItem;
            if (tparant != null)
            {
                foreach (var item in tparant.DropDownItems)
                {
                    if (item is ToolStripMenuItem menuSibling)
                    {
                        if(menuSibling.Text == tm.Text)
                            menuSibling.Checked = false;
                    }
                }
            }
        }
        public static void 改菜單名字(ToolStripMenuItem tm, string 改後名字)
        {
            ToolStripMenuItem tparant = tm.OwnerItem as ToolStripMenuItem;
            if (tparant != null)
            {
                foreach (var item in tparant.DropDownItems)
                {
                    if (item is ToolStripMenuItem menuSibling)
                    {
                        if (tm.Text.Equals(menuSibling.Text))
                            tm.Text = 改後名字;
                    }
                }
            }
        }
        public static void ClearMenuItem(ToolStripMenuItem tm)
        {
            ToolStripMenuItem tparant = tm.OwnerItem as ToolStripMenuItem;
            if (tparant != null)
            {
                tparant.DropDownItems.Clear();
            }
        }
        #region 辅助方法
        private static ToolStripMenuItem FindMenuItem(ToolStripItemCollection items, string name)
        {
            foreach (ToolStripItem item in items)
            {
                if (item is ToolStripMenuItem menuItem &&
                    string.Equals(menuItem.Text, name, StringComparison.OrdinalIgnoreCase))
                {
                    return menuItem;
                }
            }
            return null;
        }
        private static void ApplyMenuItemStyle(ToolStripMenuItem item, int level, MenuConfig config)
        {
            Font baseFont = new Font("微软雅黑", 9 + level);
            switch (level)
            {
                case 0:
                    item.Font = new Font(baseFont, FontStyle.Bold);
                    item.ForeColor = Color.Navy;
                    break;
                case 1:
                    item.Font = new Font(baseFont, FontStyle.Regular);
                    item.ForeColor = Color.DarkGreen;
                    break;
                case 2:
                    item.Font = new Font(baseFont, FontStyle.Regular);
                    item.ForeColor = Color.Black;
                    break;
            }
            if (item.Image != null)
            {
                item.ImageScaling = ToolStripItemImageScaling.SizeToFit;
                item.Padding = new Padding(2);
            }
        }
        #endregion 辅助方法
        public static ToolStripMenuItem GetMenuItem(MenuStrip ms, string text, int matchMode = 0)
        {
            if (ms == null || string.IsNullOrWhiteSpace(text)) return null;
            foreach (ToolStripItem item in ms.Items)
            {
                if (item is ToolStripMenuItem menuItem)
                {
                    var result = SearchMenuItem(menuItem, text, matchMode);
                    if (result != null) return result;
                }
            }
            return null;
        }
        public static ToolStripMenuItem SearchMenuItem(
            ToolStripMenuItem currentItem,
            string targetText,
            int matchMode)
        {
            if (MatchText(currentItem.Text, targetText, matchMode))
                return currentItem;
            foreach (ToolStripItem childItem in currentItem.DropDownItems)
            {
                if (childItem is ToolStripMenuItem childMenuItem)
                {
                    var found = SearchMenuItem(childMenuItem, targetText, matchMode);
                    if (found != null) return found;
                }
            }
            return null;
        }
        private static bool MatchText(string menuText, string targetText, int mode)
        {
            menuText = menuText?.Trim();
            targetText = targetText?.Trim();
            switch (mode)
            {
                case 1:
                    return menuText.IndexOf(targetText, System.StringComparison.OrdinalIgnoreCase) >= 0;
                case 2:
                    return new System.Text.RegularExpressions.Regex(
                          "^" + targetText.Replace("*", ".*") + "$",
                          System.Text.RegularExpressions.RegexOptions.IgnoreCase)
                      .IsMatch(menuText);
                default: return string.Equals(menuText, targetText, System.StringComparison.OrdinalIgnoreCase);
            };
        }
    }
    public class MenuConfig
    {
        public bool Enabled { get; set; } = true;
        public bool ShowShortcut { get; set; } = true;
        public Keys ShortcutKeys { get; set; } = Keys.None;
        public string Tooltip { get; set; }
        public bool isSelected { get; set; } = false;
        public Image GetIcon(int level)
        {
            switch (level)
            {
                case 0: return SystemIcons.Information.ToBitmap();
                case 1: return SystemIcons.Asterisk.ToBitmap();
                case 2: return SystemIcons.WinLogo.ToBitmap();
                default: return null;
            }
        }
    }
    public class MenuCreationException : Exception
    {
        public MenuCreationException(string message, Exception inner)
            : base(message, inner) { }
    }
}
