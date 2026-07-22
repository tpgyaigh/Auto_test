using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Auto_Test.基礎設施;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
public class JTXZ截图选择工具 : Form
{
    private Rectangle XZQY选区矩形;
    private Point QD起点;
    private bool SFXZ是否选择中 = false;
    private Bitmap PMTZ屏幕图像;
    private float AMHX暗化系数 = 0.7f;
    private Button ANQR按钮确认;
    private Button ANQX按钮取消;
    public Bitmap TXyx已选择图像;
    public Point 截图Position = new Point();
    // Windows API导入
    [DllImport("user32.dll")]
    private static extern IntPtr GetDC(IntPtr hwnd);
    [DllImport("user32.dll")]
    private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);
    [DllImport("gdi32.dll")]
    private static extern bool BitBlt(IntPtr hdcDest, int nXDest, int nYDest,
                                    int nWidth, int nHeight, IntPtr hdcSrc,
                                    int nXSrc, int nYSrc, int dwRop);
    public JTXZ截图选择工具()
    {
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.TopMost = true;
        this.DoubleBuffered = true;
        // 获取屏幕截图（使用跨窗口方式）
        HQPM获取屏幕截图();
        // 初始化按钮
        CSHJ初始化按钮();
        this.MouseDown += JQXT_MouseDown;
        this.MouseMove += JQXT_MouseMove;
        this.MouseUp += JQXT_MouseUp;
        this.Paint += JQXT_Paint;
        this.KeyDown += JQXT_KeyDown;
    }
    /// <summary>
    /// 使用跨窗口方式获取屏幕截图
    /// </summary>
    private void HQPM获取屏幕截图()
    {
        // 获取主屏幕尺寸
        Rectangle PMFJ屏幕范围 = Screen.PrimaryScreen.Bounds;
        PMTZ屏幕图像 = new Bitmap(PMFJ屏幕范围.Width, PMFJ屏幕范围.Height);
        // 使用跨窗口截图方式
        using (Graphics HT绘图 = Graphics.FromImage(PMTZ屏幕图像))
        {
            // 直接从屏幕复制，而不是从单个窗口复制
            IntPtr HDC屏幕 = GetDC(IntPtr.Zero);
            IntPtr HDC内存 = HT绘图.GetHdc();
            BitBlt(HDC内存, 0, 0, PMTZ屏幕图像.Width, PMTZ屏幕图像.Height,
                  HDC屏幕, 0, 0, 0x00CC0020); // SRCCOPY
            HT绘图.ReleaseHdc(HDC内存);
            ReleaseDC(IntPtr.Zero, HDC屏幕);
        }
    }
    private void CSHJ初始化按钮()
    {
        ANQR按钮确认 = new Button
        {
            Text = "V",
            Font = new Font("Arial", 16),
            Size = new Size(50, 50),
            BackColor = Color.LimeGreen,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Visible = false
        };
        ANQR按钮确认.FlatAppearance.BorderSize = 0;
        ANQR按钮确认.Click += ANQR按钮确认_Click;
        this.Controls.Add(ANQR按钮确认);
        ANQX按钮取消 = new Button
        {
            Text = "X",
            Font = new Font("Arial", 16),
            Size = new Size(50, 50),
            BackColor = Color.Red,
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Visible = false
        };
        ANQX按钮取消.FlatAppearance.BorderSize = 0;
        ANQX按钮取消.Click += ANQX按钮取消_Click;
        this.Controls.Add(ANQX按钮取消);
    }
    private void ANQX按钮取消_Click(object sender, EventArgs e)
    {
        QXXZ取消选择();
    }
    private void ANQR按钮确认_Click(object sender, EventArgs e)
    {
        QRXZ确认选择();
    }
    private void JQXT_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            SFXZ是否选择中 = true;
            QD起点 = e.Location;
            XZQY选区矩形 = new Rectangle(e.Location, Size.Empty);
        }
    }
    private void JQXT_MouseMove(object sender, MouseEventArgs e)
    {
        if (SFXZ是否选择中)
        {
            // 更新选区矩形
            int x = Math.Min(QD起点.X, e.X);
            int y = Math.Min(QD起点.Y, e.Y);
            int width = Math.Abs(QD起点.X - e.X);
            int height = Math.Abs(QD起点.Y - e.Y);
            XZQY选区矩形 = new Rectangle(x, y, width, height);
            this.Invalidate();
            // 更新按钮位置
            GXWZ更新按钮位置();
        }
    }
    private void JQXT_MouseUp(object sender, MouseEventArgs e)
    {
        SFXZ是否选择中 = false;
        if (XZQY选区矩形.Width < 5 || XZQY选区矩形.Height < 5)
        {
            XZQY选区矩形 = Rectangle.Empty;
            ANQR按钮确认.Visible = false;
            ANQX按钮取消.Visible = false;
        }
        else
        {
            ANQR按钮确认.Visible = true;
            ANQX按钮取消.Visible = true;
        }
        this.Invalidate();
    }
    private void GXWZ更新按钮位置()
    {
        if (XZQY选区矩形.IsEmpty)
        {
            ANQR按钮确认.Visible = false;
            ANQX按钮取消.Visible = false;
            return;
        }
        // 将按钮放在选区下方中间位置
        int centerX = XZQY选区矩形.Left + (XZQY选区矩形.Width / 2);
        int buttonY = XZQY选区矩形.Bottom + 10;
        ANQR按钮确认.Location = new Point(centerX - 60, buttonY);
        ANQX按钮取消.Location = new Point(centerX + 10, buttonY);
    }
    private void JQXT_Paint(object sender, PaintEventArgs e)
    {
        // 绘制屏幕截图
        e.Graphics.DrawImage(PMTZ屏幕图像, 0, 0);
        // 创建暗化效果
        using (Brush darkBrush = new SolidBrush(Color.FromArgb((int)(AMHX暗化系数 * 255), Color.Black)))
        {
            // 绘制暗化背景（选区外部分）
            Region darkRegion = new Region(this.ClientRectangle);
            darkRegion.Exclude(XZQY选区矩形);
            e.Graphics.FillRegion(darkBrush, darkRegion);
        }
        // 绘制选区边框
        using (Pen borderPen = new Pen(Color.Red, 1))
        {
            borderPen.DashStyle = DashStyle.Dash;
            e.Graphics.DrawRectangle(borderPen, XZQY选区矩形);
        }
        // 绘制选区大小提示
        string sizeText = $"{XZQY选区矩形.Width} × {XZQY选区矩形.Height}";
        SizeF textSize = e.Graphics.MeasureString(sizeText, this.Font);
        PointF textLocation = new PointF(
            XZQY选区矩形.Right + 5,
            XZQY选区矩形.Bottom - textSize.Height - 5);
        e.Graphics.FillRectangle(Brushes.Black,
            textLocation.X - 2, textLocation.Y - 2,
            textSize.Width + 4, textSize.Height + 4);
        e.Graphics.DrawString(sizeText, this.Font, Brushes.White, textLocation);
    }
    private void JQXT_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            QXXZ取消选择();
        }
        else if (e.KeyCode == Keys.Enter && !XZQY选区矩形.IsEmpty)
        {
            QRXZ确认选择();
        }
    }
    /// <summary>
    /// 使用跨窗口方式捕获选区图像
    /// </summary>
    private void QRXZ确认选择()
    {
        if (!XZQY选区矩形.IsEmpty)
        {
            if (XZQY选区矩形.Width > 200 || XZQY选区矩形.Height > 200)
            {
                FloatingBubble.Show("所選區域過大，長寬需小於100".Gettext());
                return;
            }
            XZQY选区矩形.X = XZQY选区矩形.X + 1;
            XZQY选区矩形.Y = XZQY选区矩形.Y + 1;
            XZQY选区矩形.Width = XZQY选区矩形.Width - 2;
            XZQY选区矩形.Height = XZQY选区矩形.Height - 2;
            // 使用跨窗口方式截图
            Bitmap KJQY跨窗口截图 = KJQY跨窗口截图方法(XZQY选区矩形);
            // 复制到剪贴板
            //Clipboard.SetImage(KJQY跨窗口截图);
            // 保存文件（可选）
            //KJQY跨窗口截图.Save("截图244.png", ImageFormat.Png);
            TXyx已选择图像 = (Bitmap)KJQY跨窗口截图.Clone();
            KJQY跨窗口截图.Dispose();
        }
        this.Close();
    }
    /// <summary>
    /// 跨窗口截图核心方法
    /// </summary>
    private Bitmap KJQY跨窗口截图方法(Rectangle QY区域)
    {
        Bitmap 截图 = new Bitmap(QY区域.Width, QY区域.Height);
        using (Graphics HT绘图 = Graphics.FromImage(截图))
        {
            // 直接从屏幕复制，确保捕获实际显示内容
            HT绘图.CopyFromScreen(QY区域.Location, Point.Empty, QY区域.Size);
        }
        截图Position = new Point(QY区域.Location.X + QY区域.Width / 2, QY区域.Location.Y + QY区域.Height / 2);
        return 截图;
    }
    private void QXXZ取消选择()
    {
        XZQY选区矩形 = Rectangle.Empty;
        ANQR按钮确认.Visible = false;
        ANQX按钮取消.Visible = false;
        this.Invalidate();
    }
    [STAThread]
    public static void YSCL运行示例()
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        Application.Run(new JTXZ截图选择工具());
    }
}
}