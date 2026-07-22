using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Services;

namespace Auto_Test.自動化
{
    public class AutomationService : IAutomationService
    {
        [DllImport("user32.dll")]
        private static extern IntPtr GetDC(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

        [DllImport("gdi32.dll")]
        private static extern uint GetPixel(IntPtr hdc, int nXPos, int nYPos);

        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out Rect lpRect);

        [DllImport("user32.dll")]
        private static extern bool GetClientRect(IntPtr hWnd, out Rect lpRect);

        [DllImport("user32.dll")]
        private static extern bool ClientToScreen(IntPtr hWnd, ref Point lpPoint);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int X, int Y);

        [StructLayout(LayoutKind.Sequential)]
        private struct Rect
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;

            public Rectangle ToRectangle() => Rectangle.FromLTRB(Left, Top, Right, Bottom);
        }

        public ValueTask<Color> GetPixelColorAsync(int x, int y, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            IntPtr hdc = GetDC(IntPtr.Zero);
            try
            {
                uint pixel = GetPixel(hdc, x, y);
                return new ValueTask<Color>(Color.FromArgb(
                    (int)(pixel & 0x000000FF),
                    (int)(pixel & 0x0000FF00) >> 8,
                    (int)(pixel & 0x00FF0000) >> 16));
            }
            finally
            {
                ReleaseDC(IntPtr.Zero, hdc);
            }
        }

        public async ValueTask<Color> GetPixelColorAsync(IntPtr windowHandle, int relativeX, int relativeY, CancellationToken cancellationToken = default)
        {
            await BringToFrontAsync(windowHandle, cancellationToken).ConfigureAwait(false);
            if (!GetWindowRect(windowHandle, out Rect windowRect))
            {
                throw new InvalidOperationException($"無法獲取窗口矩形: {windowHandle}");
            }
            int screenX = windowRect.Left + relativeX;
            int screenY = windowRect.Top + relativeY;
            return await GetPixelColorAsync(screenX, screenY, cancellationToken).ConfigureAwait(false);
        }

        public ValueTask<Rectangle> GetWindowRectAsync(IntPtr windowHandle, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!GetWindowRect(windowHandle, out Rect rect))
            {
                throw new InvalidOperationException($"無法獲取窗口矩形: {windowHandle}");
            }
            return new ValueTask<Rectangle>(rect.ToRectangle());
        }

        public ValueTask<Rectangle> GetClientRectAsync(IntPtr windowHandle, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!GetClientRect(windowHandle, out Rect rect))
            {
                throw new InvalidOperationException($"無法獲取客戶端矩形: {windowHandle}");
            }
            return new ValueTask<Rectangle>(rect.ToRectangle());
        }

        public ValueTask<Point> ClientToScreenAsync(IntPtr windowHandle, Point clientPoint, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Point point = clientPoint;
            if (!ClientToScreen(windowHandle, ref point))
            {
                throw new InvalidOperationException($"無法轉換坐標: {windowHandle}");
            }
            return new ValueTask<Point>(point);
        }

        public ValueTask BringToFrontAsync(IntPtr windowHandle, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SetForegroundWindow(windowHandle);
            return default;
        }

        public ValueTask SetCursorPosAsync(int x, int y, CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            SetCursorPos(x, y);
            return default;
        }
    }
}
