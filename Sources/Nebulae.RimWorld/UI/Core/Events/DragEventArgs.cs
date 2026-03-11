using Nebulae.RimWorld.UI.Controls.Basic;
using System;
using UnityEngine;
using UnityEngine.UIElements;
using Waylith.Input;

namespace Nebulae.RimWorld.UI.Core.Events
{
    /// <summary>
    /// 拖拽事件数据
    /// </summary>
    /// <param name="target">被拖拽的控件</param>
    /// <param name="button">触发事件的鼠标按钮</param>
    /// <param name="position">触发事件时鼠标的坐标</param>
    /// <param name="originalSource">触发事件的源</param>
    /// <param name="routedEvent">关联的路由事件</param>
    public class DragEventArgs(Control target, MouseButton button, Vector2 position, object originalSource, RoutedEvent routedEvent)
        : MouseButtonEventArgs(button, position, originalSource, routedEvent)
    {
        /// <summary>
        /// 被拖拽的控件
        /// </summary>
        public readonly Control Target = target ?? throw new ArgumentNullException(nameof(target));
    }
}
