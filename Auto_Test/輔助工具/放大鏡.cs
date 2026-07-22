using Auto_Test;
using Auto_Test.基礎設施;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;
namespace Auto_Test.輔助工具
{
    public class 放大鏡 : IDisposable
    {
        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out Point lpPoint);
        [DllImport("gdi32.dll")]
        private static extern bool DeleteObject(IntPtr hObject);
        public event Action<Point, Bitmap> MagnifiedImageReady;
        private CancellationToken _cts;
        private PictureBox _targetBox;
        private Timer _captureTimer;
        private GraphicsPath _centerMarker;
        private float _zoomFactor;
        private int _captureRadius;
        private int _circleDiameter;
        private Pen _circlePen;
        private Pen _crosshairPen;
        public bool _isActive;
        public float ZoomFactor
        {
            get => _zoomFactor;
            set => _zoomFactor = Math.Max(1, value);
        }
        public int CaptureRadius
        {
            get => _captureRadius;
            set => _captureRadius = Math.Max(1, value);
        }
        public int CircleDiameter
        {
            get => _circleDiameter;
            set
            {
                _circleDiameter = Math.Max(1, value);
                InitializeCenterMarker();
            }
        }
        public Color MarkerColor
        {
            get => _circlePen.Color;
            set
            {
                _circlePen.Color = value;
                _crosshairPen.Color = Color.FromArgb(128, value);
            }
        }
        public 放大鏡(CancellationToken cts, PictureBox pictureBox,
                              int captureRadius = 10,
                              float zoomFactor = 10f,
                              int circleDiameter = 5,
                              Color? markerColor = null)
        {
            this._cts = cts;
            _targetBox = pictureBox ?? throw new ArgumentNullException(nameof(pictureBox));
            _targetBox.Paint += PictureBox_Paint;
            _captureRadius = captureRadius;
            _zoomFactor = zoomFactor;
            _circleDiameter = circleDiameter;
            Color color = markerColor ?? Color.Red;
            _circlePen = new Pen(color, 1);
            _crosshairPen = new Pen(Color.FromArgb(128, color), 1);
            InitializeCenterMarker();
            _captureTimer = new Timer();
            _captureTimer.Interval = 20;
            _captureTimer.Tick += CaptureTimer_Tick;
            _isActive = false;
        }
        public void Start()
        {
            if (_isActive) return;
            _isActive = true;
            _captureTimer.Start();
        }
        public void Stop()
        {
            if (!_isActive) return;
            _isActive = false;
            _captureTimer.Stop();
            Dispose();
        }
        private void InitializeCenterMarker()
        {
            _centerMarker?.Dispose();
            _centerMarker = new GraphicsPath();
            _centerMarker.AddEllipse(new Rectangle(-_circleDiameter / 2, -_circleDiameter / 2,
                                                _circleDiameter, _circleDiameter));
        }
        string bgrstring;
        private void CaptureTimer_Tick(object sender, EventArgs e)
        {
            if (!_isActive) return;
            if (_cts.IsCancellationRequested)
                this.Stop();
            if (!GetCursorPos(out Point cursorPos)) return;
            Rectangle captureRect = new Rectangle(
                cursorPos.X - _captureRadius,
                cursorPos.Y - _captureRadius,
                _captureRadius * 2 + 1,
                _captureRadius * 2 + 1
            );
            IntPtr hdc = winapi.GetDC(IntPtr.Zero);
            uint pixel = winapi.GetPixel(hdc, cursorPos.X, cursorPos.Y);
            winapi.ReleaseDC(IntPtr.Zero, hdc);
            Color color = Color.FromArgb(
                (int)(pixel & 0x000000FF),
                (int)(pixel & 0x0000FF00) >> 8,
                (int)(pixel & 0x00FF0000) >> 16);
            bgrstring = $"#{color.R:X2}{color.G:X2}{color.B:X2}";
            using (Bitmap screenCapture = CaptureScreenRegion(captureRect))
            {
                Bitmap magnified = MagnifyImage(screenCapture, _zoomFactor);
                UpdateTargetBox(magnified);
                MagnifiedImageReady?.Invoke(cursorPos, magnified);
            }
        }
        private Bitmap CaptureScreenRegion(Rectangle rect)
        {
            Rectangle screenBounds = Screen.PrimaryScreen.Bounds;
            rect.Intersect(screenBounds);
            if (rect.Width <= 0 || rect.Height <= 0)
                rect = new Rectangle(0, 0, 1, 1);
            Bitmap bmp = new Bitmap(rect.Width, rect.Height);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.CopyFromScreen(rect.Location, Point.Empty, rect.Size);
            }
            return bmp;
        }
        private Bitmap MagnifyImage(Bitmap original, float scale)
        {
            int newWidth = (int)(original.Width * scale);
            int newHeight = (int)(original.Height * scale);
            Bitmap scaledBmp = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(scaledBmp))
            {
                g.InterpolationMode = InterpolationMode.NearestNeighbor;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.SmoothingMode = SmoothingMode.None;
                Rectangle destRect = new Rectangle(0, 0, newWidth, newHeight);
                g.DrawImage(original, destRect, 0, 0, original.Width, original.Height, GraphicsUnit.Pixel);
            }
            return scaledBmp;
        }
        private void UpdateTargetBox(Bitmap newImage)
        {
            if (_targetBox != null)
                if (_targetBox.Image != null)
                {
                    if (!ReferenceEquals(_targetBox.Image, newImage))
                    {
                        _targetBox.Image.Dispose();
                    }
                }
            if(_targetBox != null) 
            _targetBox.Image = newImage;
            if(_targetBox != null)
            _targetBox.Invalidate();
        }
        Font ft = new Font("Arial", 10, FontStyle.Bold);
        SolidBrush br = (SolidBrush)Brushes.Blue;
        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            if (_targetBox.Image == null || !_isActive)
                return;
            int centerX = _targetBox.Width / 2;
            int centerY = _targetBox.Height / 2;
            e.Graphics.DrawLine(_crosshairPen, centerX, 0, centerX, _targetBox.Height);
            e.Graphics.DrawLine(_crosshairPen, 0, centerY, _targetBox.Width, centerY);
            e.Graphics.DrawString(bgrstring, ft, br, centerX - 15, centerY + 10);
            GraphicsState state = e.Graphics.Save();
            e.Graphics.TranslateTransform(centerX, centerY);
            e.Graphics.DrawPath(_circlePen, _centerMarker);
            e.Graphics.Restore(state);
        }
        public void Dispose()
        {
            Stop();
            _captureTimer?.Dispose();
            _centerMarker?.Dispose();
            _circlePen?.Dispose();
            _crosshairPen?.Dispose();
            if (_targetBox != null)
            {
                _targetBox.Paint -= PictureBox_Paint;
            }
            _targetBox = null;
        }
    }
}
