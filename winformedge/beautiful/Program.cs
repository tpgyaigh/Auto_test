namespace beautiful
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            var app = WinFormedge.WinFormedgeApp.CreateAppBuilder()
                .UseDevTools()
                .UseWinFormedgeApp<MyFormedgeApp>()
                .Build();

            app.Run();
        }
    }
}
