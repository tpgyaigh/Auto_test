using System.Runtime.InteropServices;
using WinFormedge;

namespace beautiful
{
    internal class MyFormedgeApp : AppStartup
    {
        protected override bool OnApplicationLaunched(string[] args)
        {
            return true;
        }

        protected override AppCreationAction? OnApplicationStartup(StartupSettings options)
        {
            return options.UseMainWindow(new Form1());
        }
    }

    public interface IWindowController
    {
        void minimize();
        void maximize();
        void close();
        int sum(int a, int b);
    }

    [ClassInterface(ClassInterfaceType.AutoDual)]
    [ComVisible(true)]
    public class JsBridge : IWindowController
    {
        private readonly Form1 _form;

        public JsBridge(Form1 form)
        {
            _form = form;
        }

        public int sum(int a, int b)
        {
            return a + b;
        }

        public void minimize()
        {
            _form.Invoke(new Action(() => _form.WindowState = System.Windows.Forms.FormWindowState.Minimized));
        }

        public void maximize()
        {
            _form.Invoke(new Action(() =>
            {
                _form.WindowState = _form.WindowState == System.Windows.Forms.FormWindowState.Maximized
                    ? System.Windows.Forms.FormWindowState.Normal
                    : System.Windows.Forms.FormWindowState.Maximized;
            }));
        }

        public void close()
        {
            _form.Invoke(new Action(() => _form.Close()));
        }
    }

    public partial class Form1 : Formedge
    {
        private readonly JsBridge _bridge;

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);

        [DllImport("user32.dll")]
        private static extern int SetWindowRgn(IntPtr hWnd, IntPtr hRgn, bool bRedraw);

        public Form1()
        {
            _bridge = new JsBridge(this);
            Size = new System.Drawing.Size(600, 500);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Shown += Form1_Shown;
            Resize += Form1_Resize;
            Url = "data:text/html;charset=utf-8," + Uri.EscapeDataString(GetHtmlContent());
        }

        protected override void OnLoad()
        {
            base.OnLoad();
            CoreWebView2?.AddHostObjectToScript("bridge", _bridge);
        }

        protected override void OnNavigationCompleted(object? sender, Microsoft.Web.WebView2.Core.CoreWebView2NavigationCompletedEventArgs args)
        {
            base.OnNavigationCompleted(sender, args);
            CoreWebView2?.ExecuteScriptAsync("setTimeout(function() { document.getElementById('messageInput').focus(); }, 100);");
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            ApplyRoundCorners();
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            ApplyRoundCorners();
        }

        private void ApplyRoundCorners()
        {
            try
            {
                var hwnd = this.Handle;
                if (hwnd != IntPtr.Zero)
                {
                    if (WindowState == System.Windows.Forms.FormWindowState.Maximized)
                    {
                        SetWindowRgn(hwnd, IntPtr.Zero, true);
                    }
                    else
                    {
                        IntPtr hRgn = CreateRoundRectRgn(0, 0, Width + 1, Height + 1, 20, 20);
                        SetWindowRgn(hwnd, hRgn, true);
                    }
                }
            }
            catch
            {
            }
        }

        protected override WindowSettings ConfigureWindowSettings(HostWindowBuilder opts)
        {
            var win = opts.UseDefaultWindow();
            win.ExtendsContentIntoTitleBar = true;
            win.SystemBackdropType = SystemBackdropType.None;
            return win;
        }

        private static string GetHtmlContent()
        {
            var wwwrootPath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
            var htmlPath = System.IO.Path.Combine(wwwrootPath, "index.html");
            var jsPath = System.IO.Path.Combine(wwwrootPath, "scripts.js");
            
            var htmlContent = System.IO.File.Exists(htmlPath) 
                ? System.IO.File.ReadAllText(htmlPath) 
                : "";
            
            var jsContent = System.IO.File.Exists(jsPath) 
                ? System.IO.File.ReadAllText(jsPath) 
                : "";
            
            return htmlContent.Replace("{{SCRIPT_CONTENT}}", jsContent);
        }
    }
}
