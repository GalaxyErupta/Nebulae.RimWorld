using System;
using System.Diagnostics;

namespace Nebulae.RimWorld.UI.Core.Events
{
    /// <summary>
    /// 与路由事件相关联的状态信息和事件数据
    /// </summary>
    /// <param name="originalSource">触发事件的源</param>
    /// <param name="routedEvent">关联的路由事件</param>
    [DebuggerStepThrough]
    public class RoutedEventArgs(object originalSource, RoutedEvent routedEvent) : EventArgs
    {
        /// <summary>
        /// 事件是否已被处理
        /// </summary>
        public bool Handled;

        /// <summary>
        /// 触发事件的源
        /// </summary>
        public readonly object OriginalSource = originalSource ?? throw new ArgumentNullException(nameof(originalSource));

        /// <summary>
        /// 关联的路由事件
        /// </summary>
        public readonly RoutedEvent RoutedEvent = routedEvent ?? throw new ArgumentNullException(nameof(routedEvent));
    }
}
