using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Threading;
using System.Windows.Forms;
using Auto_Test.Services;
namespace Auto_Test.窗口類
{
public class FloatingBubble : Form
{
    private readonly System.Windows.Forms.Timer _disappearTimer;
    private float _opacity = 1.0f;
    private int _floatDistance = 0;
    private readonly bool _floatUpwards;
    private const int TotalFloatDistance = 100;
    private readonly string _message;
    private readonly Color _backColor;
    private readonly Color _textColor;
    private Font _textFont;
    private readonly int _radius = 15;
    private readonly int _duration;
    private readonly Stopwatch _lifeTimer = new Stopwatch();
    private readonly Point _initialLocation;
    private Bitmap _bufferBitmap; // 双缓冲位图
    public FloatingBubble(string message, Point startLocation, bool floatUpwards = true,
                          int duration = 2000, Color? backColor = null, Color? textColor = null)
    {
        // 启用双缓冲
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint, true);
        DoubleBuffered = true;
        // 窗体设置为透明、无边框
        FormBorderStyle = FormBorderStyle.None;
        ShowInTaskbar = false;
        TopMost = true;
        StartPosition = FormStartPosition.Manual;
        BackColor = Color.Lime;
        TransparencyKey = Color.Lime;
        // 存储参数
        _message = message;
        _floatUpwards = floatUpwards;
        _duration = duration;
        _backColor = backColor ?? Color.FromArgb(230, 50, 50, 180);
        _textColor = textColor ?? Color.White;
        // 设置字体
        _textFont = new Font("Arial", 11, FontStyle.Regular);
        // 计算初始位置
        Size bubbleSize = CalculateBubbleSize(message);
        Size = bubbleSize;
        // 调整位置使气泡出现在鼠标上方/下方
        if (_floatUpwards)
        {
            Location = new Point(startLocation.X - bubbleSize.Width / 2,
                               startLocation.Y - bubbleSize.Height);
        }
        else
        {
            Location = new Point(startLocation.X - bubbleSize.Width / 2,
                               startLocation.Y);
        }
        // 保存初始位置
        _initialLocation = Location;
        // 配置定时器
        _disappearTimer = new System.Windows.Forms.Timer();
        _disappearTimer.Interval = 40; // 从20ms改为40ms，减少刷新频率
        _disappearTimer.Tick += DisappearTimer_Tick;
        // 启动生命周期计时器
        _lifeTimer.Start();
        _disappearTimer.Start();
    }
    // 计时器事件处理方法 - 修复闪烁问题
    private void DisappearTimer_Tick(object sender, EventArgs e)
    {
        // 检查是否超过持续时间
        if (_lifeTimer.ElapsedMilliseconds >= _duration)
        {
            Close();
            return;
        }
        UpdateBubble();
    }
    private void UpdateBubble()
    {
        // 计算基于持续时间的动画进度
        float progress = Math.Min(1.0f, (float)_lifeTimer.ElapsedMilliseconds / _duration);
        // 更新漂浮位置和透明度
        _floatDistance = (int)(TotalFloatDistance * progress);
        _opacity = 1.0f - progress;
        // 设置新位置（根据方向向上或向下漂浮）
        int direction = _floatUpwards ? -1 : 1;
        int offset = (int)(TotalFloatDistance * progress * direction);
        // 使用BeginInvoke避免跨线程问题
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => {
                Location = new Point(_initialLocation.X, _initialLocation.Y + offset);
                Invalidate();
            }));
        }
        else
        {
            Location = new Point(_initialLocation.X, _initialLocation.Y + offset);
            Invalidate();
        }
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        // 使用双缓冲绘制
        if (_bufferBitmap == null || _bufferBitmap.Width != Width || _bufferBitmap.Height != Height)
        {
            _bufferBitmap?.Dispose();
            _bufferBitmap = new Bitmap(Width, Height);
        }
        using (Graphics bufferGraphics = Graphics.FromImage(_bufferBitmap))
        {
            bufferGraphics.Clear(BackColor);
            DrawBubble(bufferGraphics);
            e.Graphics.DrawImage(_bufferBitmap, Point.Empty);
        }
    }
    private void DrawBubble(Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        // 创建气泡路径（无尾巴）
        using (GraphicsPath path = CreateBubblePath())
        {
            // 设置带透明度的背景色
            int alpha = (int)(_opacity * 230);
            Color bubbleColor = Color.FromArgb(alpha, _backColor.R, _backColor.G, _backColor.B);
            // 绘制气泡背景
            using (SolidBrush brush = new SolidBrush(bubbleColor))
            {
                g.FillPath(brush, path);
            }
            // 绘制边框
            using (Pen pen = new Pen(Color.FromArgb((int)(_opacity * 150), Color.Black), 1))
            {
                g.DrawPath(pen, path);
            }
        }
        // 绘制消息文本
        int textAlpha = (int)(_opacity * 255);
        Color textColorWithOpacity = Color.FromArgb(textAlpha, _textColor);
        using (SolidBrush textBrush = new SolidBrush(textColorWithOpacity))
        using (StringFormat format = new StringFormat())
        {
            format.Alignment = StringAlignment.Center;
            format.LineAlignment = StringAlignment.Center;
            // 文本区域（无尾巴调整）
            RectangleF textRect = new RectangleF(
                _radius,
                _radius,
                Width - _radius * 2,
                Height - _radius * 2);
            g.DrawString(_message, _textFont, textBrush, textRect, format);
        }
    }
    // 创建无尾巴的气泡路径（纯圆角矩形）
    private GraphicsPath CreateBubblePath()
    {
        GraphicsPath path = new GraphicsPath();
        int width = Width;
        int height = Height;
        // 创建圆角矩形
        Rectangle rect = new Rectangle(0, 0, width, height);
        // 添加圆角矩形
        path.AddArc(rect.X, rect.Y, _radius * 2, _radius * 2, 180, 90);
        path.AddArc(rect.X + rect.Width - _radius * 2, rect.Y, _radius * 2, _radius * 2, 270, 90);
        path.AddArc(rect.X + rect.Width - _radius * 2, rect.Y + rect.Height - _radius * 2, _radius * 2, _radius * 2, 0, 90);
        path.AddArc(rect.X, rect.Y + rect.Height - _radius * 2, _radius * 2, _radius * 2, 90, 90);
        path.CloseFigure();
        return path;
    }
    // 计算气泡大小（无尾巴调整）
    private Size CalculateBubbleSize(string message)
    {
        const int minWidth = 100;
        const int maxWidth = 300;
        const int minHeight = 60;
        const int maxHeight = 200;
        int maxTextWidth = maxWidth - _radius * 2;
        // 文本内边距（无尾巴高度）
        int textPadding = _radius * 2;
        using (Bitmap bmp = new Bitmap(1, 1))
        using (Graphics g = Graphics.FromImage(bmp))
        {
            SizeF textSize = g.MeasureString(message, _textFont, maxTextWidth);
            // 计算气泡尺寸
            int width = (int)textSize.Width + _radius * 2 + 20; // 减少额外宽度
            int height = (int)textSize.Height + textPadding;
            // 确保最小尺寸
            if (width < minWidth) width = minWidth;
            if (height < minHeight) height = minHeight;
            // 确保不超过最大尺寸
            if (width > maxWidth) width = maxWidth;
            if (height > maxHeight) height = maxHeight;
            return new Size(width, height);
        }
    }
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // 初始化透明度和位置
        Opacity = 1;
    }
    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        if (_disappearTimer != null)
        {
            _disappearTimer.Stop();
            _disappearTimer.Dispose();
        }
        if (_textFont != null) _textFont.Dispose();
        _lifeTimer.Stop();
        _bufferBitmap?.Dispose();
    }
    // 静态方法显示气泡
    public static void Show(string message, Control relativeControl = null,
                           bool floatUpwards = true, int duration = 1000,
                           Color? backColor = null, Color? textColor = null)
    {
        // 确保在UI线程执行
        //if (Application.OpenForms.Count > 0)
        //{
        //    // 使用第一个打开的窗体作为UI线程上下文
        //    Form mainForm = Application.OpenForms[0];
        //    mainForm.BeginInvoke(new Action(() =>
        //    {
        //        ShowBubbleInternal(message, relativeControl, floatUpwards, duration, backColor, textColor);
        //    }));
        //}
        //else
        //{
            // 如果没有打开的窗体，创建新的UI线程
            Thread uiThread = new Thread(() =>
            {
                ShowBubbleInternal(message, relativeControl, floatUpwards, duration, backColor, textColor);
                Application.Run(); // 启动消息循环
            });
            uiThread.SetApartmentState(ApartmentState.STA);
            uiThread.IsBackground = true;
            uiThread.Start();
      //  }
    }
    // 内部方法，实际显示气泡
    private static void ShowBubbleInternal(string message, Control relativeControl,
                                          bool floatUpwards, int duration,
                                          Color? backColor, Color? textColor)
    {
        Point location;
        if (relativeControl != null)
        {
            // 在控件上方或下方显示
            if (floatUpwards)
            {
                // 显示在控件上方中间
                location = new Point(
                    relativeControl.Left + relativeControl.Width / 2,
                    relativeControl.Top);
            }
            else
            {
                // 显示在控件下方中间
                location = new Point(
                    relativeControl.Left + relativeControl.Width / 2,
                    relativeControl.Bottom);
            }
            location = relativeControl.Parent.PointToScreen(location);
        }
        else
        {
            // 显示在鼠标位置
            location = Control.MousePosition;
        }
        // 创建并显示气泡
        FloatingBubble bubble = new FloatingBubble(message, location, floatUpwards, duration, backColor, textColor);
        bubble.Show();
    }
    // 重写Show方法确保线程安全
    public new void Show()
    {
        if (InvokeRequired)
        {
            BeginInvoke(new Action(() => base.Show()));
        }
        else
        {
            base.Show();
        }
    }
}
}