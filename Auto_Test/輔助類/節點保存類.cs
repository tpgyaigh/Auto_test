using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using Auto_Test.Services;
namespace Auto_Test.輔助類
{
    public class 節點保存類
    {
        LinkedList<節點結構> list = new LinkedList<節點結構>();
        public LinkedList<節點結構> 轉為節點(ImmutableList<SaveFile> saveFiles)
        {
            LinkedList<節點結構> 節點鏈條 = new LinkedList<節點結構>();
            for (int i = 0; i < saveFiles.Count; i++)
            {
                節點結構 jg = new 節點結構();
                jg.節點ID = saveFiles[i].bz步驟信息.wdxx我的序號;
                jg.節點內容 = saveFiles[i].bt標題;
                jg.當前動作 = saveFiles[i].Clone();
                jg.動作類型 = saveFiles[i].bz步驟信息.bzlx步驟類型;
                string 程序名字 = "無";
                switch (jg.動作類型)
                {
                    case JobType.Relay_Action:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.Delay:
                        {
                            if (i != 0)
                                程序名字 = 節點鏈條.ElementAt(i - 1).UI標題;
                        }
                        break;
                    case JobType.OpenCameraforScanning:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.ToJiepi:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.GetWeight:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.SetZero:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.JudgeWeightIsHave:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.JudgeWeightIsZero:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.SFisDone:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.CheckCoverisOpen:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.CheckMicrophone:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.SerialOrder:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.JudgeScan:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.CheckUSBDriverInstallation:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                    case JobType.InputBarcodeToTextBox:
                        {
                            程序名字 = "繼電器操作及其他";
                        }
                        break;
                }
                var windowTitle = saveFiles[i].kj控件信息字典?.FirstOrDefault().Value?.CK窗口?.BT標題;
                if (!string.IsNullOrEmpty(windowTitle))
                {
                    程序名字 = windowTitle;
                }
                jg.UI標題 = 程序名字;
                List<輸出引線> 輸出引線們 = new List<輸出引線>();
                if (saveFiles[i].bz步驟信息.bzlx步驟類型 != JobType.StepOver && saveFiles[i].bz步驟信息.bzlx步驟類型 != JobType.JumpToStep)
                {
                    輸出引線 yx = new 輸出引線();
                    yx.輸出到哪個節點ID = i + 1;
                    yx.自身引線出發方向 = 引線方向.下;
                    yx.輸出到的引線方向 = 引線方向.上;
                    輸出引線們.Add(yx);
                }
                else if (saveFiles[i].bz步驟信息.bzlx步驟類型 == JobType.JumpToStep)
                {
                    輸出引線 yx = new 輸出引線();
                    yx.輸出到哪個節點ID = saveFiles[i].bz步驟信息.跳轉步驟序號;
                    yx.自身引線出發方向 = 引線方向.下;
                    yx.輸出到的引線方向 = 引線方向.右;
                    輸出引線們.Add(yx);
                }
                if (saveFiles[i].bz步驟信息.bzlx步驟類型 == JobType.JudgeTestResult)
                {
                    if (saveFiles[i].bz步驟信息.cf重複次數 > 0 && saveFiles[i].bz步驟信息.cf需重複的步驟序號.Length > 0)
                    {
                        輸出引線 fpyx = new 輸出引線();
                        fpyx.輸出到哪個節點ID = saveFiles[i].bz步驟信息.cf需重複的步驟序號[0];
                        fpyx.自身引線出發方向 = 引線方向.左;
                        fpyx.輸出到的引線方向 = 引線方向.左;
                        輸出引線們.Add(fpyx);
                    }
                    if (saveFiles[i].bz步驟信息.ngNG后下一步 != 999)
                    {
                        輸出引線 fpyx = new 輸出引線();
                        fpyx.輸出到哪個節點ID = saveFiles[i].bz步驟信息.ngNG后下一步;
                        fpyx.自身引線出發方向 = 引線方向.右;
                        fpyx.輸出到的引線方向 = 引線方向.右;
                        輸出引線們.Add(fpyx);
                    }
                }
                jg.輸出引線們 = 輸出引線們;
                節點鏈條.AddLast(jg);
            }
            return 節點鏈條;
        }
    }
    public class 節點結構
    {
        public int 節點ID { get; set; }
        public List<輸出引線> 輸出引線們 { get; set; }
        public string 節點內容 { get; set; }
        public JobType 動作類型 { set; get; }
        public string UI標題 { get; set; }
        public SaveFile 當前動作 { get; set; }
    }
    public class 輸出引線
    {
        public int 輸出到哪個節點ID { get; set; }
        public 引線方向 自身引線出發方向 { get; set; }
        public 引線方向 輸出到的引線方向 { get; set; }
    }
    public enum 引線方向
    {
        上,
        下,
        左,
        右,
    }
}
