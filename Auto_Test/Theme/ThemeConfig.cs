using System;
using System.Drawing;

namespace Auto_Test.Theme
{
    public static class ThemeConfig
    {
        public static class Fonts
        {
            public static Font Primary => new Font("Microsoft YaHei", 9F);
            public static Font Menu => new Font("Microsoft YaHei", 9F);
            public static Font Button => new Font("Microsoft YaHei", 9F);
            public static Font Label => new Font("Microsoft YaHei", 9F);
            public static Font DataGrid => new Font("Microsoft YaHei", 9F);
            public static Font Log => new Font("Consolas", 10F);
            public static Font Dialog => new Font("Microsoft YaHei", 9F);
            public static Font Title => new Font("Microsoft YaHei", 12F, FontStyle.Bold);
        }

        public static class Colors
        {
            public static Color Primary => Color.FromArgb(0, 120, 215);
            public static Color PrimaryLight => Color.FromArgb(0, 150, 255);
            public static Color PrimaryDark => Color.FromArgb(0, 90, 180);

            public static Color Success => Color.FromArgb(16, 124, 16);
            public static Color Error => Color.FromArgb(200, 16, 16);
            public static Color Warning => Color.FromArgb(255, 185, 0);

            public static Color Background => SystemColors.Control;
            public static Color PanelBackground => Color.White;
            public static Color HeaderBackground => Color.FromArgb(245, 245, 245);

            public static Color TextPrimary => Color.FromArgb(30, 30, 30);
            public static Color TextSecondary => Color.FromArgb(100, 100, 100);
            public static Color TextLink => Color.FromArgb(0, 100, 200);
        }
    }
}
