using System;

namespace Nebulae.RimWorld.UI.Automation.Attributes
{
    /// <summary>
    /// 标记数字类型的成员为布局条目
    /// </summary>
    /// <param name="min">条目的最小值</param>
    /// <param name="max">条目的最大值</param>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, Inherited = false)]
    public sealed class NumberEntryAttribute(float min, float max) : LayoutEntryBaseAttribute(LayoutEntryType.Number)
    {
        /// <summary>
        /// 小数部分的位数
        /// </summary>
        public ushort Decimals = 0;

        /// <summary>
        /// 以百分数形式显示数值
        /// </summary>
        public bool IsPercentage;

        /// <summary>
        /// 最大值
        /// </summary>
        public readonly float MaxValue = max;

        /// <summary>
        /// 最小值
        /// </summary>
        public readonly float MinValue = min;
    }
}
