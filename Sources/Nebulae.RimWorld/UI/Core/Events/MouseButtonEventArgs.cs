using UnityEngine;
using UnityEngine.UIElements;
using Waylith.Input;

namespace Nebulae.RimWorld.UI.Core.Events
{
    /// <summary>
    /// 鼠标按钮事件数据
    /// </summary>
    /// <param name="button">触发事件的鼠标按钮</param>
    /// <param name="position">触发事件时鼠标的坐标</param>
    /// <param name="originalSource">触发事件的源</param>
    /// <param name="routedEvent">关联的路由事件</param>
    public class MouseButtonEventArgs(MouseButton button, Vector2 position, object originalSource, RoutedEvent routedEvent) : RoutedEventArgs(originalSource, routedEvent)
    {
        /// <summary>
        /// 触发事件的鼠标按钮
        /// </summary>
        public readonly MouseButton Button = button;

        /// <summary>
        /// 触发事件时鼠标的坐标
        /// </summary>
        public readonly Vector2 Position = position;
    }
}
