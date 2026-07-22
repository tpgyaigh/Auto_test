using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Auto_Test.基礎設施;
using Auto_Test.輔助工具;
using Auto_Test.窗口類;

namespace Auto_Test.Services
{
    internal partial class ffl方法類
    {
        [JobHandler(JobType.VisualInspectionBlemish)]
        public string VisualInspectionBlemish(SaveFile fl, CancellationTokenSource cts)
        {
            if (fl.hylj黑印路徑.IsnullorEmpty())
                return "無效步驟Failed";
            try
            {
                FileInfo fi = 黑印窗口.FindNewestFile(fl.hylj黑印路徑);
                if (fi == null)
                {
                    return "無圖片NG_Failed";
                }
                else
                {
                    if (fi.Exists == false)
                        return "無圖片NG_Failed";
                }
                黑印窗口 hw = new 黑印窗口(fl.hylj黑印路徑, fl.EMESReturnPath);
                if (hw.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    return "OK,Pass";
                }
                else
                    return "NG,Failed";
            }
            catch (Exception adr)
            {
                return adr.Message + "Failed;";
            }
        }
    }
}
