using Auto_Test.基礎設施;
using Auto_Test.Services;
using HalconDotNet;
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
namespace Auto_Test.窗口類
{
    public partial class 黑印窗口 : Form
    {
        string _returnpath = string.Empty;
        public 黑印窗口(string path, string returnpath)
        {
            InitializeComponent();
            _returnpath = returnpath;
            FileInfo fi = FindNewestFile(path);
            if (fi != null)
            {
                if (fi.Exists)
                {
                    if (pictureBox1.Image != null)
                    {
                        pictureBox1.Image.Dispose();
                    }
                    // 使用 using 块加载新图片
                    using (Image tempImage = Image.FromFile(fi.FullName))
                    {
                        pictureBox1.Image = new Bitmap(tempImage); // 创建新副本
                    }
                    using (Image tempImage = action(fi.FullName))
                    {
                        pictureBox2.Image = new Bitmap(tempImage); // 创建新副本
                    }
                }
            }
            this.TopMost = true;
        }
        public Bitmap HalconToBitmap(HImage halconImage)
        {
            // 获取图像指针（Halcon 12兼容方式）
            HTuple pointer, width, height;
            pointer = halconImage.GetImagePointer1(out pointer, out width, out height);
            // 转换为IntPtr
            IntPtr ptr = new IntPtr(pointer.L);
            // 创建8位灰度Bitmap
            Bitmap bitmap = new Bitmap(width, height, PixelFormat.Format8bppIndexed);
            // 设置灰度调色板
            ColorPalette palette = bitmap.Palette;
            for (int i = 0; i < 256; i++)
                palette.Entries[i] = Color.FromArgb(i, i, i);
            bitmap.Palette = palette;
            // 锁定Bitmap数据
            BitmapData bmpData = bitmap.LockBits(
                new Rectangle(0, 0, width, height),
                ImageLockMode.WriteOnly,
                PixelFormat.Format8bppIndexed);
            // 分配缓冲区并复制数据
            byte[] buffer = new byte[width * height];
            Marshal.Copy(ptr, buffer, 0, buffer.Length);
            // 考虑Stride可能不等于Width的情况
            for (int y = 0; y < height; y++)
            {
                IntPtr dstPtr = IntPtr.Add(bmpData.Scan0, y * bmpData.Stride);
                Marshal.Copy(buffer, y * width, dstPtr, width);
            }
            bitmap.UnlockBits(bmpData);
            return bitmap;
        }
        private Image action(string filename)
        {
// Local iconic variables 
            HObject ho_Image, ho_ImageInvert1, ho_ImageResult;
            HObject ho_ImageBandpass, ho_ImageFFT, ho_ImageConvol, ho_Lines;
            HObject ho_ImageTexture, ho_GaussFilter1, ho_GaussFilter2;
            HObject ho_Filter, ho_GrayImage, ho_ImageFiltered, ho_ImageScaled;
            HObject ho_HighContrast, ho_WhitePixels, ho_EnhancedContour;
            // Local control variables 
            HTuple hv_Width = null, hv_Height = null, hv_Sigma1 = null;
            HTuple hv_Sigma2 = null;
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_Image);
            HOperatorSet.GenEmptyObj(out ho_ImageInvert1);
            HOperatorSet.GenEmptyObj(out ho_ImageResult);
            HOperatorSet.GenEmptyObj(out ho_ImageBandpass);
            HOperatorSet.GenEmptyObj(out ho_ImageFFT);
            HOperatorSet.GenEmptyObj(out ho_ImageConvol);
            HOperatorSet.GenEmptyObj(out ho_Lines);
            HOperatorSet.GenEmptyObj(out ho_ImageTexture);
            HOperatorSet.GenEmptyObj(out ho_GaussFilter1);
            HOperatorSet.GenEmptyObj(out ho_GaussFilter2);
            HOperatorSet.GenEmptyObj(out ho_Filter);
            HOperatorSet.GenEmptyObj(out ho_GrayImage);
            HOperatorSet.GenEmptyObj(out ho_ImageFiltered);
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);
            HOperatorSet.GenEmptyObj(out ho_HighContrast);
            HOperatorSet.GenEmptyObj(out ho_WhitePixels);
            HOperatorSet.GenEmptyObj(out ho_EnhancedContour);
            //1. 读取图像并转换为灰度
            ho_Image.Dispose();
            HOperatorSet.ReadImage(out ho_Image, filename);
            ho_ImageInvert1.Dispose();
            HOperatorSet.InvertImage(ho_Image, out ho_ImageInvert1);
            ho_ImageResult.Dispose();
            HOperatorSet.MultImage(ho_ImageInvert1, ho_ImageInvert1, out ho_ImageResult,
                0.01, 0);
            HOperatorSet.GetImageSize(ho_ImageResult, out hv_Width, out hv_Height);
            ho_ImageBandpass.Dispose();
            HOperatorSet.GenSinBandpass(out ho_ImageBandpass, 0.6, "none", "rft", hv_Width,
                hv_Height);
            ho_ImageFFT.Dispose();
            HOperatorSet.RftGeneric(ho_ImageResult, out ho_ImageFFT, "to_freq", "none", "complex",
                hv_Width);
            ho_ImageConvol.Dispose();
            HOperatorSet.ConvolFft(ho_ImageFFT, ho_ImageBandpass, out ho_ImageConvol);
            ho_Lines.Dispose();
            HOperatorSet.RftGeneric(ho_ImageConvol, out ho_Lines, "from_freq", "n", "byte",
                hv_Width);
            ho_ImageTexture.Dispose();
            HOperatorSet.TextureLaws(ho_Lines, out ho_ImageTexture, "el", 3, 5);
            hv_Sigma1 = 30.0;
            hv_Sigma2 = 5.0;
            ho_GaussFilter1.Dispose();
            HOperatorSet.GenGaussFilter(out ho_GaussFilter1, hv_Sigma1, hv_Sigma1, 0.0, "none",
                "rft", hv_Width, hv_Height);
            ho_GaussFilter2.Dispose();
            HOperatorSet.GenGaussFilter(out ho_GaussFilter2, hv_Sigma2, hv_Sigma2, 0.0, "none",
                "rft", hv_Width, hv_Height);
            ho_Filter.Dispose();
            HOperatorSet.SubImage(ho_GaussFilter1, ho_GaussFilter2, out ho_Filter, 1, 0);
            ho_GrayImage.Dispose();
            HOperatorSet.Rgb1ToGray(ho_Image, out ho_GrayImage);
            ho_ImageFFT.Dispose();
            HOperatorSet.RftGeneric(ho_Image, out ho_ImageFFT, "to_freq", "none", "complex",
                hv_Width);
            ho_ImageConvol.Dispose();
            HOperatorSet.ConvolFft(ho_ImageFFT, ho_Filter, out ho_ImageConvol);
            ho_ImageFiltered.Dispose();
            HOperatorSet.RftGeneric(ho_ImageConvol, out ho_ImageFiltered, "from_freq", "n",
                "real", hv_Width);
            ho_ImageScaled.Dispose();
            scale_image_range(ho_ImageFiltered, out ho_ImageScaled, 0, 255);
            ho_GrayImage.Dispose();
            HOperatorSet.AccessChannel(ho_ImageScaled, out ho_GrayImage, 2);
            //2. 高对比度拉伸
            ho_HighContrast.Dispose();
            HOperatorSet.ScaleImageMax(ho_GrayImage, out ho_HighContrast);
            HOperatorSet.InvertImage(ho_HighContrast, out ho_HighContrast);
            ho_ImageInvert1.Dispose();
            ho_ImageResult.Dispose();
            ho_ImageBandpass.Dispose();
            ho_ImageFFT.Dispose();
            ho_ImageConvol.Dispose();
            ho_Lines.Dispose();
            ho_ImageTexture.Dispose();
            ho_GaussFilter1.Dispose();
            ho_GaussFilter2.Dispose();
            ho_Filter.Dispose();
            ho_GrayImage.Dispose();
            ho_ImageFiltered.Dispose();
            ho_ImageScaled.Dispose();
            ho_WhitePixels.Dispose();
            ho_EnhancedContour.Dispose();
            ho_WhitePixels.Dispose();
            return HalconToBitmap(new HImage(ho_HighContrast));
}
        public void scale_image_range(HObject ho_Image, out HObject ho_ImageScaled, HTuple hv_Min,
    HTuple hv_Max)
        {
// Stack for temporary objects 
            HObject[] OTemp = new HObject[20];
            // Local iconic variables 
            HObject ho_ImageSelected = null, ho_SelectedChannel = null;
            HObject ho_LowerRegion = null, ho_UpperRegion = null, ho_ImageSelectedScaled = null;
            // Local copy input parameter variables 
            HObject ho_Image_COPY_INP_TMP;
            ho_Image_COPY_INP_TMP = ho_Image.CopyObj(1, -1);
// Local control variables 
            HTuple hv_LowerLimit = new HTuple(), hv_UpperLimit = new HTuple();
            HTuple hv_Mult = null, hv_Add = null, hv_NumImages = null;
            HTuple hv_ImageIndex = null, hv_Channels = new HTuple();
            HTuple hv_ChannelIndex = new HTuple(), hv_MinGray = new HTuple();
            HTuple hv_MaxGray = new HTuple(), hv_Range = new HTuple();
            HTuple hv_Max_COPY_INP_TMP = hv_Max.Clone();
            HTuple hv_Min_COPY_INP_TMP = hv_Min.Clone();
            // Initialize local and output iconic variables 
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);
            HOperatorSet.GenEmptyObj(out ho_ImageSelected);
            HOperatorSet.GenEmptyObj(out ho_SelectedChannel);
            HOperatorSet.GenEmptyObj(out ho_LowerRegion);
            HOperatorSet.GenEmptyObj(out ho_UpperRegion);
            HOperatorSet.GenEmptyObj(out ho_ImageSelectedScaled);
            if ((int)(new HTuple((new HTuple(hv_Min_COPY_INP_TMP.TupleLength())).TupleEqual(
                2))) != 0)
            {
                hv_LowerLimit = hv_Min_COPY_INP_TMP.TupleSelect(1);
                hv_Min_COPY_INP_TMP = hv_Min_COPY_INP_TMP.TupleSelect(0);
            }
            else
            {
                hv_LowerLimit = 0.0;
            }
            if ((int)(new HTuple((new HTuple(hv_Max_COPY_INP_TMP.TupleLength())).TupleEqual(
                2))) != 0)
            {
                hv_UpperLimit = hv_Max_COPY_INP_TMP.TupleSelect(1);
                hv_Max_COPY_INP_TMP = hv_Max_COPY_INP_TMP.TupleSelect(0);
            }
            else
            {
                hv_UpperLimit = 255.0;
            }
            //
            //Calculate scaling parameters.
            hv_Mult = (((hv_UpperLimit - hv_LowerLimit)).TupleReal()) / (hv_Max_COPY_INP_TMP - hv_Min_COPY_INP_TMP);
            hv_Add = ((-hv_Mult) * hv_Min_COPY_INP_TMP) + hv_LowerLimit;
            //
            //Scale image.
            {
                HObject ExpTmpOutVar_0;
                HOperatorSet.ScaleImage(ho_Image_COPY_INP_TMP, out ExpTmpOutVar_0, hv_Mult, hv_Add);
                ho_Image_COPY_INP_TMP.Dispose();
                ho_Image_COPY_INP_TMP = ExpTmpOutVar_0;
            }
            //
            //Clip gray values if necessary.
            //This must be done for each image and channel separately.
            ho_ImageScaled.Dispose();
            HOperatorSet.GenEmptyObj(out ho_ImageScaled);
            HOperatorSet.CountObj(ho_Image_COPY_INP_TMP, out hv_NumImages);
            HTuple end_val49 = hv_NumImages;
            HTuple step_val49 = 1;
            for (hv_ImageIndex = 1; hv_ImageIndex.Continue(end_val49, step_val49); hv_ImageIndex = hv_ImageIndex.TupleAdd(step_val49))
            {
                ho_ImageSelected.Dispose();
                HOperatorSet.SelectObj(ho_Image_COPY_INP_TMP, out ho_ImageSelected, hv_ImageIndex);
                HOperatorSet.CountChannels(ho_ImageSelected, out hv_Channels);
                HTuple end_val52 = hv_Channels;
                HTuple step_val52 = 1;
                for (hv_ChannelIndex = 1; hv_ChannelIndex.Continue(end_val52, step_val52); hv_ChannelIndex = hv_ChannelIndex.TupleAdd(step_val52))
                {
                    ho_SelectedChannel.Dispose();
                    HOperatorSet.AccessChannel(ho_ImageSelected, out ho_SelectedChannel, hv_ChannelIndex);
                    HOperatorSet.MinMaxGray(ho_SelectedChannel, ho_SelectedChannel, 0, out hv_MinGray,
                        out hv_MaxGray, out hv_Range);
                    ho_LowerRegion.Dispose();
                    HOperatorSet.Threshold(ho_SelectedChannel, out ho_LowerRegion, ((hv_MinGray.TupleConcat(
                        hv_LowerLimit))).TupleMin(), hv_LowerLimit);
                    ho_UpperRegion.Dispose();
                    HOperatorSet.Threshold(ho_SelectedChannel, out ho_UpperRegion, hv_UpperLimit,
                        ((hv_UpperLimit.TupleConcat(hv_MaxGray))).TupleMax());
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.PaintRegion(ho_LowerRegion, ho_SelectedChannel, out ExpTmpOutVar_0,
                            hv_LowerLimit, "fill");
                        ho_SelectedChannel.Dispose();
                        ho_SelectedChannel = ExpTmpOutVar_0;
                    }
                    {
                        HObject ExpTmpOutVar_0;
                        HOperatorSet.PaintRegion(ho_UpperRegion, ho_SelectedChannel, out ExpTmpOutVar_0,
                            hv_UpperLimit, "fill");
                        ho_SelectedChannel.Dispose();
                        ho_SelectedChannel = ExpTmpOutVar_0;
                    }
                    if ((int)(new HTuple(hv_ChannelIndex.TupleEqual(1))) != 0)
                    {
                        ho_ImageSelectedScaled.Dispose();
                        HOperatorSet.CopyObj(ho_SelectedChannel, out ho_ImageSelectedScaled, 1,
                            1);
                    }
                    else
                    {
                        {
                            HObject ExpTmpOutVar_0;
                            HOperatorSet.AppendChannel(ho_ImageSelectedScaled, ho_SelectedChannel,
                                out ExpTmpOutVar_0);
                            ho_ImageSelectedScaled.Dispose();
                            ho_ImageSelectedScaled = ExpTmpOutVar_0;
                        }
                    }
                }
                {
                    HObject ExpTmpOutVar_0;
                    HOperatorSet.ConcatObj(ho_ImageScaled, ho_ImageSelectedScaled, out ExpTmpOutVar_0
                        );
                    ho_ImageScaled.Dispose();
                    ho_ImageScaled = ExpTmpOutVar_0;
                }
            }
            ho_Image_COPY_INP_TMP.Dispose();
            ho_ImageSelected.Dispose();
            ho_SelectedChannel.Dispose();
            ho_LowerRegion.Dispose();
            ho_UpperRegion.Dispose();
            ho_ImageSelectedScaled.Dispose();
            return;
        }
        private void OKBtn_Click(object sender, EventArgs e)
        {
            FileInfo fi = FindTXTfile("C:/AUTO");
            if (fi != null)
            {
                if (fi.Exists)
                {
                    try
                    {
                        string nfile = Path.Combine(_returnpath, fi.Name);
                        fi.MoveTo(nfile);
                        this.DialogResult = DialogResult.OK;
                        Logger.Info("File Move To" + nfile);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message);
                        Logger.Info(ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("测试程序未抛值".Gettext(), "提醒".Gettext());
            }
            this.Close();
        }
        public static string CombineFilePath(string folderPath, string fileName, string fileExtension)
        {
            // 规范化扩展名格式（确保以点开头）
            string normalizedExtension = fileExtension.StartsWith(".")
                ? fileExtension
                : "." + fileExtension;
            // 合并路径的三个部分
            return Path.Combine(folderPath, fileName + normalizedExtension);
        }
        private void CancleBtn_Click(object sender, EventArgs e)
        {
            FileInfo fi = FindTXTfile("C:/AUTO");
            if (fi != null)
            {
                if (fi.Exists)
                {
                    try
                    {
                        string nfile = Path.Combine(_returnpath, fi.Name);
                        string alltext = File.ReadAllText(fi.FullName);
                        alltext = alltext.Replace("PASS", "NG,P0001");
                        alltext = alltext.Replace("Pass", "NG,P0001");
                        File.WriteAllText(fi.FullName, alltext);
                        Thread.Sleep(100);
                        fi.MoveTo(nfile);
                        Logger.Info("NG File Move To" + nfile);
                    }
                    catch (Exception er)
                    {
                        Logger.Info(er.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("C:/AUTO中无文件".Gettext());
            }
            this.Close();
        }
        public static FileInfo FindTXTfile(string folderPath)
        {
            DirectoryInfo directory = new DirectoryInfo(folderPath);
            FileInfo latestFile = directory.EnumerateFiles()
           .Where(file => file.Name.IndexOf(".txt", StringComparison.OrdinalIgnoreCase) >= 0)
           .OrderByDescending(file => file.CreationTime)
           .FirstOrDefault();
            return latestFile;
        }
        public static FileInfo FindNewestFile(string folderPath)
        {
            if (!Directory.Exists(folderPath))
            {
                throw new DirectoryNotFoundException($"指定的目录不存在: {folderPath}");
            }
            try
            {
                DirectoryInfo directory = new DirectoryInfo(folderPath);
                FileInfo latestFile = directory.EnumerateFiles()
               .Where(file => file.Name.IndexOf("Shading", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             file.Name.IndexOf("DarkPixel", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             file.Name.IndexOf("Blemish", StringComparison.OrdinalIgnoreCase) >= 0
                             )
               .OrderByDescending(file => file.CreationTime)
               .FirstOrDefault();
                return latestFile;
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException($"访问目录被拒绝: {folderPath}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"查找文件时出错: {ex.Message}", ex);
            }
        }
        private void 黑印窗口_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox2.Image.Dispose();
                pictureBox1.Image = null;
                pictureBox2.Image = null;
            }
        }
    }
}
