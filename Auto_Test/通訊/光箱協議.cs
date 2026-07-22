using System;

namespace Auto_Test.通訊
{
    /// <summary>
    /// 光箱通訊協議 — 對接運控軟體 (TCP/IP)
    /// 協議格式：純 ASCII 字串，結果以逗號分隔
    /// </summary>
    public static class 光箱協議
    {
        // ==================== 接收指令（運控 → 光箱） ====================
        /// <summary>初始化 — 運控發送 9，光箱完成初始化後返回 9</summary>
        public const string 初始化 = "9";
        /// <summary>確認可否檢測 — 運控發送 1，光箱返回 1（可檢測）/ 11（不可檢測）</summary>
        public const string 確認可檢測 = "1";
        /// <summary>開始檢測 — 運控發送 2，光箱返回 2（開始）/ 22（失敗）</summary>
        public const string 開始檢測 = "2";
        /// <summary>讀取檢測結果 — 運控發送 3，光箱返回 OK,SNxxx / NG,SNxxx / 33</summary>
        public const string 讀取結果 = "3";
        /// <summary>心跳 — 運控每秒發送 0，光箱返回 0</summary>
        public const string 心跳 = "0";

        // ==================== 回應指令（光箱 → 運控） ====================
        /// <summary>初始化完成</summary>
        public const string 初始化完成 = "9";
        /// <summary>可檢測（空閒狀態）</summary>
        public const string 可檢測 = "1";
        /// <summary>不可檢測（檢測中）</summary>
        public const string 不可檢測 = "11";
        /// <summary>檢測已開始</summary>
        public const string 檢測已開始 = "2";
        /// <summary>檢測啟動失敗</summary>
        public const string 檢測啟動失敗 = "22";
        /// <summary>檢測未完成</summary>
        public const string 未檢測完成 = "33";
        /// <summary>心跳回應</summary>
        public const string 心跳回應 = "0";

        // ==================== 結果格式輔助方法 ====================
        /// <summary>
        /// 格式化檢測結果字串
        /// </summary>
        /// <param name="status">檢測狀態：OK 或 NG</param>
        /// <param name="barcode">條碼/序號</param>
        /// <returns>格式如 "OK,SN123456789" 或 "NG,SN123456789"</returns>
        public static string 格式化結果(string status, string barcode)
        {
            return $"{status},{barcode}";
        }

        /// <summary>
        /// 解析檢測結果字串
        /// </summary>
        /// <param name="result">結果字串，格式 "OK,SNxxx" 或 "NG,SNxxx"</param>
        /// <param name="status">輸出：OK 或 NG</param>
        /// <param name="barcode">輸出：條碼/序號</param>
        /// <returns>解析成功返回 true</returns>
        public static bool 解析結果(string result, out string status, out string barcode)
        {
            status = string.Empty;
            barcode = string.Empty;
            if (string.IsNullOrEmpty(result))
                return false;

            string[] parts = result.Split(',');
            if (parts.Length < 2)
                return false;

            status = parts[0].Trim().ToUpperInvariant();
            barcode = parts[1].Trim();
            return status == "OK" || status == "NG";
        }

        /// <summary>
        /// 判斷收到的字串是否為有效指令
        /// </summary>
        public static bool 是否有效指令(string data)
        {
            return data == 初始化 || data == 確認可檢測 ||
                   data == 開始檢測 || data == 讀取結果 || data == 心跳;
        }
    }
}
