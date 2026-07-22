using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Auto_Test.基礎設施
{
    public class 監控文件夾文件 : IDisposable
    {
        public EventHandler<string> handler;
        private FileSystemWatcher watcher;
        private string _Topath = string.Empty;
        public 監控文件夾文件(string path, string Topath)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
            _Topath = Topath;
            if (!Directory.Exists(Topath))
            {
                Directory.CreateDirectory(Topath);
            }
            watcher = new FileSystemWatcher(path);
            watcher.EnableRaisingEvents = true;
            watcher.Created -= Watcher_Created;
            watcher.Created += Watcher_Created;
        }
        private void Watcher_Created(object sender, FileSystemEventArgs e)
        {
            Logger.Info(e.ChangeType.ToString()+"#"+e.FullPath);
            if (e.ChangeType != WatcherChangeTypes.Created)
            {
                return;
            }
            Task.Run(() =>
            {
                Task.Delay(200).Wait();
                try
                {
                    string frompath = Path.GetDirectoryName(e.FullPath);
                    string readtxt = File.ReadAllText(e.FullPath);
                    if (readtxt.ToUpper().Contains("NG"))
                    {
                        string toPath = Path.Combine(_Topath, e.Name);
                        System.IO.File.Move(e.FullPath, toPath);
                        Logger.Info("測試結果拋出NG,異動到:"+toPath);
                    }
                    else
                    {
                        Logger.Info("測試結果拋出Pass,Over");
                    }
                }
                catch (Exception ex)
                {
                    System.Windows.Forms.MessageBox.Show(ex.Message);
                    Logger.Info(ex.Message);
                }
            });
        }
        public void Dispose()
        {
            if (watcher != null)
                watcher.Created -= Watcher_Created;
        }
    }
}
