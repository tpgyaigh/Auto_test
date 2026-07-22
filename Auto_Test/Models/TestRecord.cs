using System;
namespace Auto_Test.Models
{
    /// <summary>
    /// 测试记录数据模型
    /// </summary>
    public class TestRecord
    {
        public int Id { get; set; }
        /// <summary>
        /// 记录ID（时间戳+随机数）
        /// </summary>
        public string RecordId { get; set; }
        /// <summary>
        /// 最终结果: Pass/Failed/Break
        /// </summary>
        public string FinalResult { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 总耗时（秒）
        /// </summary>
        public int TotalDuration { get; set; }
        /// <summary>
        /// 总步骤数
        /// </summary>
        public int TotalSteps { get; set; }
        /// <summary>
        /// 失败步骤序号（如果失败）
        /// </summary>
        public int? FailedStepNumber { get; set; }
        /// <summary>
        /// 失败步骤名称
        /// </summary>
        public string FailedStepName { get; set; }
        /// <summary>
        /// 序列号
        /// </summary>
        public string SN { get; set; }
        /// <summary>
        /// 操作员
        /// </summary>
        public string Operator { get; set; }
        /// <summary>
        /// 测试站别
        /// </summary>
        public string Station { get; set; }
        /// <summary>
        /// 测试模式: Manual/Auto
        /// </summary>
        public string TestMode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }
    }
}