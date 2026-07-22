using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.窗口類;
using DirectShowLib;
using HalconDotNet;
using static Auto_Test.基礎設施.winapi;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.JudgeScan)]
        public async Task<string> JudgeScan(SaveFile fl, CancellationTokenSource cts)
        {
            if (!Directory.Exists(fl.EMESPath))
            {
                return "No Emes_Path,Failed";
            }
            int retrycount = 0;
            DirectoryInfo di = new DirectoryInfo(fl.EMESPath);
            while (!cts.IsCancellationRequested && retrycount < 10)
            {
                await Task.Delay(200, cts.Token);
                FileInfo[] fi = di.GetFiles("*.txt");
                if (fi != null)
                {
                    if (fi.Length > 0)
                        break;
                }
                retrycount++;
            }
            if (retrycount >= 10)
                return "无效条码，Failed";
            if (cts.IsCancellationRequested)
                return "Break";
            return "已掃碼,Pass".Gettext();
        }

        [JobHandler(JobType.InputBarcodeToTextBox)]
        public async Task<string> InputBarcodeToTextBox(SaveFile SF, CancellationTokenSource cts)
        {
            if (cts.IsCancellationRequested)
                return "取消輸入條碼,Break;";
            if (string.IsNullOrEmpty(SF.tm條碼))
            {
                return "无条码Failed";
            }
            if (string.IsNullOrEmpty(SF.kj控件信息字典["ok"].CK窗口.LM類名))
                return "無窗口類名Failed";
            IntPtr tarhw = IntPtr.Zero;
            int pid = 0;
            tarhw = winapi.myfindhwnd(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名, SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑, SF.kj控件信息字典["ok"].kjnum, ref pid);
            if (tarhw == IntPtr.Zero)
            {
                return "没有ATE窗口Failed";
            }
            winapi.SendMessage(tarhw, winapi.WM_SETTEXT, 50, SF.tm條碼);
            winapi.PostMessage(tarhw, winapi.WM_KEYDOWN, winapi.VK_RETURN, 0);
            await Task.Delay(10, cts.Token);
            winapi.PostMessage(tarhw, winapi.WM_KEYUP, winapi.VK_RETURN, 0);
            return SF.tm條碼 + "Pass";
        }

        [JobHandler(JobType.OpenCameraforScanning)]
        public async Task<string> OpenCameraforScanning(SaveFile SF, CancellationTokenSource cts)
        {
            SF.tm條碼 = string.Empty;
            if (SF.bz步驟信息.jdq繼電器序號 != 999)
            {
                if (SF.bz步驟信息.斷開繼電器 == true)
                {
                    if (IsConnected)
                        await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 0");
                    else
                        return "串口未連接Failed";
                }
                else
                {
                    if (IsConnected)
                        await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 1");
                    else
                        return "串口未連接Failed";
                }
            }
            if (string.IsNullOrEmpty(SF.sxt攝像頭))
            {
                if (SF.bz步驟信息.jdq繼電器序號 != 999)
                {
                    if (SF.bz步驟信息.斷開繼電器 == true)
                    {
                        if (IsConnected)
                            await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 1");
                        else
                            return "串口未連接,Failed";
                    }
                    else
                    {
                        if (IsConnected)
                            await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 0");
                        else
                            return "串口未連接,Failed";
                    }
                }
                return "無此相機.Failed" + ":" + SF.sxt攝像頭;
            }
            string barcodeResult = string.Empty;
            HTuple acqHandle = new HTuple();
            HObject image = new HObject();
            HObject region = new HObject();
            HObject decodedData = new HObject();
            HObject ho_SymbolXLDs1 = new HObject();
            HTuple hv_ResultHandles1 = new HTuple();
            HTuple hv_DecodedDataStrings1 = new HTuple();
            HTuple decodedStrings = new HTuple();
            HTuple quality = new HTuple();
            try
            {
                HTuple horizontalResolution = 1;
                HTuple verticalResolution = 1;
                HTuple imageWidth = 0;
                HTuple imageHeight = 0;
                HTuple startRow = 0;
                HTuple startColumn = 0;
                HTuple field = "default";
                HTuple bitsPerChannel = -1;
                HTuple colorSpace = "rgb";
                HTuple generic = -1;
                HTuple externalTrigger = "false";
                HTuple cameraType = "default";
                HTuple deviceInfo = SF.sxt攝像頭;
                HTuple portInfo = 0;
                HTuple lineIn = -1;
                HOperatorSet.OpenFramegrabber("DirectShow",
                        horizontalResolution, verticalResolution,
                        imageWidth, imageHeight,
                        startRow, startColumn,
                        field,
                        bitsPerChannel,
                        colorSpace,
                        generic,
                        externalTrigger,
                        cameraType,
                        deviceInfo,
                        portInfo,
                        lineIn,
                        out acqHandle);
                HTuple initialWidth = 0, initialHeight = 0;
                if (SF.WindowID != null && SF.WindowID != IntPtr.Zero)
                {
                    HObject testImage = new HObject();
                    HOperatorSet.GrabImageAsync(out testImage, acqHandle, -1);
                    HOperatorSet.GetImageSize(testImage, out initialWidth, out initialHeight);
                    HOperatorSet.SetPart(SF.WindowID, 0, 0, initialHeight - 1, initialWidth - 1);
                    testImage.Dispose();
                }
                int timeout = 3000;
                DateTime startTime = DateTime.Now;
                while ((DateTime.Now - startTime).TotalMilliseconds < timeout && string.IsNullOrEmpty(barcodeResult))
                {
                    if (cts.Token.IsCancellationRequested)
                    {
                        throw new TaskCanceledException();
                    }
                    HOperatorSet.GrabImageAsync(out image, acqHandle, -1);
                    HOperatorSet.DispObj(image, SF.WindowID);
                    HOperatorSet.SetTposition(SF.WindowID, 10, 10);
                    HOperatorSet.WriteString(SF.WindowID, "識別中:");
                    HOperatorSet.FindDataCode2d(image, out ho_SymbolXLDs1, SF.hv_handle, new HTuple(), new HTuple(), out hv_ResultHandles1, out hv_DecodedDataStrings1);
                    image.Dispose();
                    if (hv_DecodedDataStrings1.Length > 0)
                    {
                        barcodeResult = hv_DecodedDataStrings1[0].S;
                        SF.tm條碼 = barcodeResult;
                        HOperatorSet.SetTposition(SF.WindowID, 100, 60);
                        HOperatorSet.WriteString(SF.WindowID, barcodeResult);
                    }
                    if (ho_SymbolXLDs1 != null)
                    {
                        ho_SymbolXLDs1.Dispose();
                        ho_SymbolXLDs1 = new HObject();
                    }
                    await Task.Delay(20, cts.Token);
                }
                HOperatorSet.ClearWindow(SF.WindowID);
                if (SF.tm條碼.IsnullorEmpty())
                {
                    HOperatorSet.WriteString(SF.WindowID, "未識別到條碼");
                }
                else
                    HOperatorSet.WriteString(SF.WindowID, SF.tm條碼);
                if (acqHandle != null && acqHandle.Length > 0)
                {
                    HOperatorSet.CloseFramegrabber(acqHandle);
                }
                if (string.IsNullOrEmpty(barcodeResult))
                {
                    if (SF.bz步驟信息.jdq繼電器序號 != 999)
                    {
                        if (SF.bz步驟信息.斷開繼電器 == true)
                        {
                            if (IsConnected)
                                await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 1");
                            else
                                return "串口未連接,Failed";
                        }
                        else
                        {
                            if (IsConnected)
                                await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 0");
                            else
                                return "串口未連接,Failed";
                        }
                    }
                    return "未識別到條碼,Failed";
                }
                if (string.IsNullOrEmpty(SF.kj控件信息字典["ok"].CK窗口.LM類名))
                    return "無窗口類名,Failed";
                IntPtr tarhw = IntPtr.Zero;
                int pid = 0;
                tarhw = winapi.myfindhwnd(SF.kj控件信息字典["ok"].CK窗口.BT標題, SF.kj控件信息字典["ok"].CK窗口.LM類名, SF.kj控件信息字典["ok"].CK窗口.CKLJ窗口路徑, SF.kj控件信息字典["ok"].kjnum, ref pid);
                if (tarhw == IntPtr.Zero)
                {
                    if (SF.bz步驟信息.jdq繼電器序號 != 999)
                    {
                        if (SF.bz步驟信息.斷開繼電器 == true)
                        {
                            if (IsConnected)
                                await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 1");
                            else
                                return "串口未連接,Failed";
                        }
                        else
                        {
                            if (IsConnected)
                                await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 0");
                            else
                                return "串口未連接,Failed";
                        }
                    }
                    return "没有ATE窗口,Failed";
                }
                winapi.SendMessage(tarhw, winapi.WM_SETTEXT, 50, barcodeResult);
                SF.tm條碼 = barcodeResult;
                winapi.PostMessage(tarhw, winapi.WM_KEYDOWN, winapi.VK_RETURN, 0);
                await Task.Delay(10, cts.Token);
                winapi.PostMessage(tarhw, winapi.WM_KEYUP, winapi.VK_RETURN, 0);
                if (SF.bz步驟信息.jdq繼電器序號 != 999)
                {
                    if (SF.bz步驟信息.斷開繼電器 == true)
                    {
                        if (IsConnected)
                            await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 1");
                        else
                            return "串口未連接,Failed";
                    }
                    else
                    {
                        if (IsConnected)
                            await WriteToSerial("Setoio " + SF.bz步驟信息.jdq繼電器序號.ToString() + " 0");
                        else
                            return "串口未連接,Failed";
                    }
                }
                return "識別成功:" + SF.tm條碼 + ",Pass";
            }
            catch (Exception ex)
            {
                return "識別異常:" + ex.Message + ",Failed";
            }
            finally
            {
                if (acqHandle != null && acqHandle.Length > 0)
                {
                    try { HOperatorSet.CloseFramegrabber(acqHandle); } catch { }
                }
                if (image != null) image.Dispose();
                if (region != null) region.Dispose();
                if (decodedData != null) decodedData.Dispose();
                if (ho_SymbolXLDs1 != null) ho_SymbolXLDs1.Dispose();
            }
        }
    }
}
