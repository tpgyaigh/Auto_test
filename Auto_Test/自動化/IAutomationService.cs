using System;
using System.Drawing;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.Services;

namespace Auto_Test.自動化
{
    public interface IAutomationService
    {
        ValueTask<Color> GetPixelColorAsync(int x, int y, CancellationToken cancellationToken = default);
        ValueTask<Color> GetPixelColorAsync(IntPtr windowHandle, int relativeX, int relativeY, CancellationToken cancellationToken = default);
        ValueTask<Rectangle> GetWindowRectAsync(IntPtr windowHandle, CancellationToken cancellationToken = default);
        ValueTask<Rectangle> GetClientRectAsync(IntPtr windowHandle, CancellationToken cancellationToken = default);
        ValueTask<Point> ClientToScreenAsync(IntPtr windowHandle, Point clientPoint, CancellationToken cancellationToken = default);
        ValueTask BringToFrontAsync(IntPtr windowHandle, CancellationToken cancellationToken = default);
        ValueTask SetCursorPosAsync(int x, int y, CancellationToken cancellationToken = default);
    }
}
