
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Auto_Test;
using Auto_Test.Services;
using Auto_Test.輔助工具;
namespace Auto_Test.通訊
{
    public class 溝通協議
    {
        public static string 初始可放產品 { get; } = "Q,9,A";
        public static string 測試完成PASS { get; } = "Q,1,A";
        public static string[] 測試完成NG { get; } = new string[26]
        {
                                    "Q,0,A",
                                    "Q,0,B",
                                    "Q,0,C",
                                    "Q,0,D",
                                    "Q,0,E",
                                    "Q,0,F",
                                    "Q,0,G",
                                    "Q,0,H",
                                    "Q,0,I",
                                    "Q,0,J",
                                    "Q,0,K",
                                    "Q,0,L",
                                    "Q,0,M",
                                    "Q,0,N",
                                    "Q,0,O",
                                    "Q,0,P",
                                    "Q,0,Q",
                                    "Q,0,R",
                                    "Q,0,S",
                                    "Q,0,T",
                                    "Q,0,U",
                                    "Q,0,V",
                                    "Q,0,W",
                                    "Q,0,X",
                                    "Q,0,Y",
                                    "Q,0,Z",
        };
        public static string 測試結果(string result) {
            return       "RESULT;" + DateTime.Now.ToString("yyyy-MM-dd:HH:mm:ss") + ";"+result+"\r\n"; 
        }
        public static 溝通信息 分析信息(string sms)
        {
            溝通信息 gx = new 溝通信息();
            gx.類型 = sms.分離字符串(0);
            gx.時間=sms.分離字符串(1);
            gx.內容 = sms.分離字符串(2);
            return gx;
        }
    }
    public class 溝通信息
    {
        public string 類型 { set; get; }
        public string 時間 { set; get; }
        public string 內容 { set; get; }
    }
}
