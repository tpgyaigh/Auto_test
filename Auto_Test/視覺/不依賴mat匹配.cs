using HalconDotNet;
using System;
using System.Drawing;
using System.Drawing.Imaging;
namespace Auto_Test.視覺
{
    public class HalconGrayTemplateMatcher
    {
        private HTuple _modelID = new HTuple();
        public bool CreateGrayTemplate(Bitmap templateBmp)
        {
            try
            {
                if (_modelID.TupleLength() > 0 && _modelID.I != -1)
                {
                    ClearTemplate();
                }
                HImage templateImage = new HImage();
                IntPtr hBmp = templateBmp.GetHbitmap();
                templateImage = ConvertToHImage(templateBmp);
                HOperatorSet.CreateTemplate(templateImage, 255, 4, "sort", "original", out _modelID);
                templateImage.Dispose();
                return true;
            }
            catch (HalconException hex)
            {
                Console.WriteLine($"Halcon Error in CreateGrayTemplate: {hex.Message}");
                _modelID = new HTuple();
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in CreateGrayTemplate: {ex.Message}");
                _modelID = new HTuple();
                return false;
            }
        }
        public Point FindGrayTemplate(Bitmap searchBmp)
        {
            HTuple row = new HTuple(), column = new HTuple(), error = new HTuple();
            try
            {
                if (_modelID.TupleLength() == 0)
                {
                    Console.WriteLine("Error: Template model has not been created. Call CreateGrayTemplate first.");
                    return new Point();
                }
                HImage searchImage = new HImage();
                searchImage = ConvertToHImage(searchBmp);
                HOperatorSet.BestMatch(searchImage, _modelID, 5, "false", out row, out column, out error);
                searchImage.Dispose();
                ClearTemplate();
                if (error.TupleLength() > 0 && error[0].D >= 0)
                {
                    return new Point((int)column.D, (int)row.D);
                }
                else
                {
                    Console.WriteLine("No match found.");
                    return new Point();
                }
            }
            catch (HalconException hex)
            {
                Console.WriteLine($"Halcon Error in FindGrayTemplate: {hex.Message}");
                return new Point();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in FindGrayTemplate: {ex.Message}");
                return new Point();
            }
        }
        public static HImage ConvertToHImage(Bitmap sourceBmp)
        {
            if (sourceBmp == null) throw new ArgumentNullException("sourceBmp");
            switch (sourceBmp.PixelFormat)
            {
                case PixelFormat.Format8bppIndexed:
                    return Convert8bppToHImage(sourceBmp);
                case PixelFormat.Format24bppRgb:
                    return Convert24bppToHImage(sourceBmp);
                case PixelFormat.Format32bppArgb:
                case PixelFormat.Format32bppRgb:
                    return Convert32bppToHImage(sourceBmp);
                default:
                    using (Bitmap convertedBmp = new Bitmap(sourceBmp.Width, sourceBmp.Height, PixelFormat.Format24bppRgb))
                    {
                        using (Graphics g = Graphics.FromImage(convertedBmp))
                        {
                            g.DrawImage(sourceBmp, 0, 0);
                        }
                        return Convert24bppToHImage(convertedBmp);
                    }
            }
        }
        private static HImage Convert8bppToHImage(Bitmap bmp)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format8bppIndexed);
            HImage hImage = new HImage();
            hImage.GenImage1("byte", bmp.Width, bmp.Height, bmpData.Scan0);
            bmp.UnlockBits(bmpData);
            return hImage;
        }
        private static HImage Convert24bppToHImage(Bitmap bmp)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, PixelFormat.Format24bppRgb);
            HObject tempObj;
            HOperatorSet.GenImageInterleaved(out tempObj,
                bmpData.Scan0,
                "bgr",
                bmp.Width,
                bmp.Height,
                0,
                "byte",
                0, 0, 0, 0, -1, 0);
            bmp.UnlockBits(bmpData);
            return new HImage(tempObj);
        }
        private static HImage Convert32bppToHImage(Bitmap bmp)
        {
            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, bmp.PixelFormat);
            HImage hImage = new HImage();
            hImage.GenImageInterleaved(
                bmpData.Scan0,
                "bgrx",
                bmp.Width,
                bmp.Height,
                0,
                "byte",
                bmp.Width,
                bmp.Height,
                0, 0, -1, 0);
            bmp.UnlockBits(bmpData);
            return hImage;
        }
        public void ClearTemplate()
        {
            try
            {
                if (_modelID.TupleLength() > 0 && _modelID.I != -1)
                {
                    HOperatorSet.ClearTemplate(_modelID);
                    _modelID = new HTuple();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error during ClearTemplate: {ex.Message}");
            }
        }
        ~HalconGrayTemplateMatcher()
        {
            ClearTemplate();
        }
    }
}
