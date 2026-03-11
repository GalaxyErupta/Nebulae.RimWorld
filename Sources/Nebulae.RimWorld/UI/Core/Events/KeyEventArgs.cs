using UnityEngine;

namespace Nebulae.RimWorld.UI.Core.Events
{
    /// <summary>
    /// 键盘按键事件数据
    /// </summary>
    /// <remarks>
    /// 初始化 <see cref="KeyEventArgs"/> 的新实例
    /// </remarks>
    /// <param name="key">与此事件关联的键</param>
    /// <param name="originalSource">触发事件的源</param>
    /// <param name="routedEvent">关联的路由事件</param>
    public class KeyEventArgs(KeyCode key, object originalSource, RoutedEvent routedEvent) : RoutedEventArgs(originalSource, routedEvent)
    {
        /// <summary>
        /// 与此事件关联的键
        /// </summary>
        public readonly KeyCode Key = key;
    }
}
