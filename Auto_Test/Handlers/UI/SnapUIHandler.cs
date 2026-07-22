using Auto_Test.基礎設施;
using Auto_Test.Requests.UI;
using Auto_Test.Services;
using Auto_Test.窗口類;
using MediatR;
using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
namespace Auto_Test.Handlers.UI
{
    public class SnapUIHandler : IRequestHandler<SnapUIRequest, SnapUIResponse>
    {
        private ILogger _logger;
        public SnapUIHandler()
        {
            _logger = ServiceFactory.GetLogger();
        }
        public Task<SnapUIResponse> Handle(SnapUIRequest request, CancellationToken cancellationToken)
        {
            var response = new SnapUIResponse { NowWindow = request.NowWindow };
            bool ifruning = false;
            try
            {
                if (ifruning)
                    return Task.FromResult(new SnapUIResponse { Success = false, Message = "抓取操作已在进行中", NowWindow = request.NowWindow });
                ifruning = true;
                IntPtr tipshwnd = winapi.FindWindow(null, "Auto_Tips");
                if (tipshwnd != IntPtr.Zero)
                    winapi.PostMessage(tipshwnd, winapi.WM_CLOSE, 0, 0);
                var nowWindow = request.NowWindow;
                if (request.StepType == JobType.PressArea || request.IsCaptureMode)
                {
                    JTXZ截图选择工具 fm = null;
                    try
                    {
                        fm = new JTXZ截图选择工具();
                        fm.ShowDialog();
                    }
                    catch (Exception ex)
                    {
                        _logger.Error($"截图工具显示失败: {ex.Message}");
                        return Task.FromResult(new SnapUIResponse { Success = false, Message = $"截图工具显示失败: {ex.Message}", NowWindow = request.NowWindow });
                    }
                    finally
                    {
                        ifruning = false;
                    }
                    if (fm != null)
                    {
                        winapi.getwindowFromPoint(ref nowWindow, fm.截图Position);
                        Bitmap nbit = fm.TXyx已选择图像;
                        if (nbit == null)
                        {
                            return Task.FromResult(new SnapUIResponse { Success = false, Message = "选择图像为空,请重新选择", NowWindow = request.NowWindow });
                        }
                        using (MemoryStream ms = new MemoryStream())
                        {
                            nbit.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                            string base64Image = Convert.ToBase64String(ms.ToArray());
                            if (request.IsCaptureMode)
                            {
                                response.WindowImageBase64 = base64Image;
                                nowWindow.窗口完成圖片 = base64Image;
                            }
                            else
                            {
                                response.ControlImageBase64 = base64Image;
                                nowWindow.kj控件信息字典["ok"].JTLJ截圖Base64 = base64Image;
                            }
                        }
                        nbit.Dispose();
                        response.NowWindow = nowWindow;
                    }
                }
                else if (request.IsNgSnap)
                {
                    winapi.getnowselectwindow(ref nowWindow, "ng");
                    if (nowWindow.kj控件信息字典.ContainsKey("ng"))
                    {
                        response.ControlMousePositionColor = nowWindow.kj控件信息字典["ng"].HSWZ滑鼠位置顏色;
                    }
                    response.NowWindow = nowWindow;
                }
                else
                {
                    winapi.getnowselectwindow(ref nowWindow);
                    if (nowWindow.kj控件信息字典.ContainsKey("ok"))
                    {
                        response.WindowTitle = nowWindow.kj控件信息字典["ok"].CK窗口.BT標題;
                        response.ControlName = nowWindow.kj控件信息字典["ok"].MC名稱;
                        response.ControlMousePositionColor = nowWindow.kj控件信息字典["ok"].HSWZ滑鼠位置顏色;
                    }
                    response.NowWindow = nowWindow;
                }
                response.Success = true;
                return Task.FromResult(response);
            }
            catch (Exception ex)
            {
                _logger.Error($"SnapUI 操作失败: {ex.Message}", ex);
                return Task.FromResult(new SnapUIResponse { Success = false, Message = $"操作失败: {ex.Message}", NowWindow = request.NowWindow });
            }
            finally
            {
                ifruning = false;
            }
        }
    }
}
