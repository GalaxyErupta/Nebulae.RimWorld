using System;

namespace Nebulae.RimWorld.UI.Automation.Diagnostics
{
    /// <summary>
    /// 标记属性或字段为 Debug 成员
    /// </summary>
    /// <param name="priority">成员的优先级</param>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public sealed class DebugMemberAttribute(int priority) : Attribute
    {
        /// <summary>
        /// 成员的优先级
        /// </summary>
        public int Priority = priority;

        /// <summary>
        /// 成员的别名
        /// </summary>
        public string Name = string.Empty;
    }
}
