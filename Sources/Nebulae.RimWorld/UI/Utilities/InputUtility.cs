using Nebulae.RimWorld.UI.Controls;
using Nebulae.RimWorld.UI.Controls.Basic;
using Nebulae.RimWorld.UI.Core.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;
using Verse;
using Waylith.Input;

namespace Nebulae.RimWorld.UI.Utilities
{
    /// <summary>
    /// 输入帮助类
    /// </summary>
    public static class InputUtility
    {
        //------------------------------------------------------
        //
        //  Public Static Fields
        //
        //------------------------------------------------------

        #region Public Static Fields

        /// <summary>
        /// 鼠标左键
        /// </summary>
        public static readonly MouseTracker LeftButton = new(MouseButton.Left);

        /// <summary>
        /// 鼠标中键
        /// </summary>
        public static readonly MouseTracker MiddleButton = new(MouseButton.Middle);

        /// <summary>
        /// 鼠标右键
        /// </summary>
        public static readonly MouseTracker RightButton = new(MouseButton.Right);

        /// <summary>
        /// 键盘
        /// </summary>
        public static readonly KeyBoardTracker KeyBoard = new();

        #endregion


        //------------------------------------------------------
        //
        //  Public Static Properties
        //
        //------------------------------------------------------

        #region Public Static Properties

        /// <summary>
        /// 光标在 UI 系统中的坐标（和窗口在同一坐标系）
        /// </summary>
        public static Vector2 CursorPosition => _cursorPosition;

        /// <summary>
        /// 游戏窗口的尺寸
        /// </summary>
        public static Rect ScreenRect => _screenRect;

        #endregion


        internal static void TraceWindow(List<Window> windowStack)
        {
            var cursorPos = Input.mousePosition / Prefs.UIScale;
            cursorPos.y = Verse.UI.screenHeight - cursorPos.y;

            _cursorPosition = cursorPos;
            _screenRect = new Rect(0f, 0f, Verse.UI.screenWidth, Verse.UI.screenHeight);

            if (!isHitTesting)
            {
                return;
            }

            Window window;

            for (int i = windowStack.Count - 1; i >= 0; i--)
            {
                window = windowStack[i];

                if (window.ID > 0  // ImmediateWindow's ID < 0
                    && (window.absorbInputAroundWindow || window.windowRect.Contains(cursorPos)))
                {
                    allowIndependentHitTest = false;
                    hoveredWindow = window;
                    return;
                }
            }

            allowIndependentHitTest = true;
            hoveredWindow = null;
        }


        //------------------------------------------------------
        //
        //  Internal Static Fields
        //
        //------------------------------------------------------

        #region Internal Static Fields

        internal static bool allowIndependentHitTest;
        internal static Window? hoveredWindow;
        internal static bool isHitTesting;

        #endregion


        //------------------------------------------------------
        //
        //  Private Static Fields
        //
        //------------------------------------------------------

        #region Private Static Fields

        private static Control? _potentialFocusControl;

        private static Rect _screenRect;

        // Mouse

        private static Vector2 _cursorPosition;

        #endregion


        /// <summary>
        /// 鼠标状态追踪器
        /// </summary>
        public sealed class MouseTracker
        {
            /// <summary>
            /// 该按钮是否已经按下
            /// </summary>
            public bool Pressing => _pressing;


            internal MouseTracker(MouseButton button)
            {
                _button = button;
                _buttonId = (int)button;
                _isLeftButton = button is MouseButton.Left;
            }


            //------------------------------------------------------
            //
            //  Internal Static Methods
            //
            //------------------------------------------------------

            #region Internal Static Methods

            internal static void DrawEffect()
            {
                if (_anyControlDragging && _pressingControl is { } pressingControl)
                {
                    Find.WindowStack.ImmediateWindow(
                        int.MaxValue,
                        pressingControl.CalculateDragEffectRect(_cursorPosition),
                        WindowLayer.Super,
                        pressingControl.DrawDragEffect,
                        doBackground: false,
                        shadowAlpha: 0f);
                }
            }

            internal static void TraceCursor()
            {
                anyButtonPressing = false;
                var currentHoveredControl = HitTestUtility.Results.HoveredControl;

                if (ReferenceEquals(_hoveredControl, currentHoveredControl))
                {
                    return;
                }

                CursorLeave();

                _hoveredControl = currentHoveredControl;

                CursorEnter();
                HitTestUtility.Results.TransferTo(HitTestUtility.PreviousResults);
            }

            #endregion


            internal void Trace()
            {
                if (Input.GetMouseButton(_buttonId))
                {
                    TracePressing();
                }
                else
                {
                    TraceCommon();
                }
            }


            //------------------------------------------------------
            //
            //  Private Static Methods
            //
            //------------------------------------------------------

            #region Private Static Methods

            private static void CursorEnter()
            {
                if (_hoveredControl is not { } hoveredControl)
                {
                    return;
                }

                var enteredControls = HitTestUtility.Results.Except(HitTestUtility.PreviousResults);
                var mouseEnterArgs = new RoutedEventArgs(hoveredControl, Control.MouseEnterEvent);

                hoveredControl.ControlStates |= ControlState.CursorDirectlyOver;

                if (_anyControlDragging && _pressingControl is { } pressingControl)
                {
                    var dragEnterArgs = new DragEventArgs(pressingControl, MouseButton.Left, _cursorPosition, hoveredControl, Control.DragEnterEvent);

                    foreach (var control in enteredControls)
                    {
                        control.ControlStates |= ControlState.CursorOver;
                        mouseEnterArgs.Handled = false;
                        dragEnterArgs.Handled = false;

                        control.RaiseEvent(mouseEnterArgs);

                        if (!ReferenceEquals(pressingControl, control))
                        {
                            control.RaiseEvent(dragEnterArgs);
                        }
                    }
                }
                else
                {
                    foreach (var control in enteredControls)
                    {
                        control.ControlStates |= ControlState.CursorOver;
                        mouseEnterArgs.Handled = false;

                        control.RaiseEvent(mouseEnterArgs);
                    }
                }
            }

            private static void CursorLeave()
            {
                if (_hoveredControl is not { } hoveredControl)
                {
                    return;
                }

                var leavedControls = HitTestUtility.PreviousResults.Except(HitTestUtility.Results);
                var mouseLeaveArgs = new RoutedEventArgs(hoveredControl, Control.MouseLeaveEvent);

                hoveredControl.ControlStates &= ~ControlState.CursorDirectlyOver;

                if (_anyControlDragging && _pressingControl is { } pressingControl)
                {
                    var dragLeaveArgs = new DragEventArgs(pressingControl, MouseButton.Left, _cursorPosition, hoveredControl, Control.DragLeaveEvent);

                    foreach (var control in leavedControls)
                    {
                        control.ControlStates &= ~ControlState.CursorOver;

                        mouseLeaveArgs.Handled = false;
                        dragLeaveArgs.Handled = false;

                        control.RaiseEvent(mouseLeaveArgs);

                        if (!ReferenceEquals(control, pressingControl))
                        {
                            control.RaiseEvent(dragLeaveArgs);
                        }
                    }
                }
                else
                {
                    foreach (var control in leavedControls)
                    {
                        control.ControlStates &= ~ControlState.CursorOver;
                        mouseLeaveArgs.Handled = false;

                        control.RaiseEvent(mouseLeaveArgs);
                    }
                }
            }

            #endregion


            //------------------------------------------------------
            //
            //  Private Methods
            //
            //------------------------------------------------------

            #region Private Methods

            private bool CanDrag()
            {
                return !ReferenceEquals(_pressingControl, _hoveredControl)
                    || (_cursorPosition - _pressingStartPos).SqrMagnitude() > 2500f;
            }

            private void TraceCommon()
            {
                if (!_pressing)
                {
                    return;
                }

                _pressing = false;

                if (_pressingWindow is { } pressingWindow)
                {
                    pressingWindow.draggable = true;
                    _pressingWindow = null;
                }

                if (_hoveredControl is { } hoveredControl)
                {
                    hoveredControl.RaiseEvent(new MouseButtonEventArgs(_button, _cursorPosition, hoveredControl, Control.MouseUpEvent));
                }

                if (!_isLeftButton)
                {
                    return;
                }

                if (_anyControlDragging && _pressingControl is { } draggingControl)
                {
                    _anyControlDragging = false;

                    draggingControl.RaiseEvent(new DragEventArgs(draggingControl, MouseButton.Left, _cursorPosition, draggingControl, Control.DragStopEvent));

                    if (_hoveredControl is { } dropTarget && !ReferenceEquals(draggingControl, dropTarget))
                    {
                        dropTarget.RaiseEvent(new DragEventArgs(draggingControl, MouseButton.Left, _cursorPosition, dropTarget, Control.DropEvent));
                    }

                    draggingControl.ControlStates &= ~(ControlState.Dragging | ControlState.Pressing);
                    _pressingControl = null;
                }
                else if (_pressingControl is { } pressingControl)
                {
                    if (ReferenceEquals(pressingControl, _hoveredControl))
                    {
                        pressingControl.RaiseEvent(new RoutedEventArgs(pressingControl, ButtonBase.ClickEvent));
                    }

                    pressingControl.ControlStates &= ~ControlState.Pressing;
                    _pressingControl = null;
                }

                _isControlAllowDrag = false;
            }

            private void TracePressing()
            {
                anyButtonPressing = true;

                if (_pressing)
                {
                    if (!_isLeftButton || _pressingControl is not { } pressingControl)
                    {
                        return;
                    }

                    if (_anyControlDragging)
                    {
                        if (_hoveredControl is { } dragOverTarget && !ReferenceEquals(pressingControl, dragOverTarget))
                        {
                            dragOverTarget.RaiseEvent(new DragEventArgs(pressingControl, MouseButton.Left, _cursorPosition, pressingControl, Control.DragOverEvent));
                        }
                    }
                    else if (_isControlAllowDrag && CanDrag())
                    {
                        _anyControlDragging = true;
                        pressingControl.ControlStates |= ControlState.Dragging;

                        pressingControl.RaiseEvent(new DragEventArgs(pressingControl, MouseButton.Left, _cursorPosition, pressingControl, Control.DragStartEvent));

                        if (_hoveredControl is { } dragEnterTarget && !ReferenceEquals(pressingControl, dragEnterTarget))
                        {
                            dragEnterTarget.RaiseEvent(new DragEventArgs(pressingControl, MouseButton.Left, _cursorPosition, pressingControl, Control.DragEnterEvent));
                        }
                    }

                    return;
                }

                _pressing = true;

                if (_hoveredControl is not { } mouseDownTarget)
                {
                    _potentialFocusControl = null;
                    return;
                }

                mouseDownTarget.RaiseEvent(new MouseButtonEventArgs(_button, _cursorPosition, mouseDownTarget, Control.MouseDownEvent));
                _potentialFocusControl = mouseDownTarget;

                if (_isLeftButton)
                {
                    _isControlAllowDrag = mouseDownTarget.AllowDrag;

                    _pressingControl = mouseDownTarget;
                    mouseDownTarget.ControlStates |= ControlState.Pressing;

                    _pressingStartPos = _cursorPosition;
                }

                if (_pressingWindow is null && hoveredWindow is { draggable: true } window)
                {
                    _pressingWindow = window;
                    window.draggable = false;
                }
            }

            #endregion


            internal static bool anyButtonPressing;


            //------------------------------------------------------
            //
            //  Private Static Fields
            //
            //------------------------------------------------------

            #region Private Static Fields

            private static bool _anyControlDragging;

            private static bool _isControlAllowDrag;

            private static Control? _hoveredControl;
            private static Control? _pressingControl;

            private static Window? _pressingWindow;

            #endregion


            //------------------------------------------------------
            //
            //  Private Fields
            //
            //------------------------------------------------------

            #region Private Fields

            private readonly MouseButton _button;
            private readonly int _buttonId;
            private readonly bool _isLeftButton;

            private bool _pressing;
            private Vector2 _pressingStartPos;

            #endregion
        }


        /// <summary>
        /// 键盘状态追踪器
        /// </summary>
        public sealed class KeyBoardTracker
        {
            /// <summary>
            /// <see cref="KeyCode"/> 记录的所有按键代码
            /// </summary>
            public static readonly KeyCode[] KeyCodes = [.. Enum.GetValues<KeyCode>().Cast<KeyCode>()];


            internal KeyBoardTracker()
            {
                _nodePool = new Node[3];

                for (int i = 0; i < 3; i++)
                {
                    _nodePool[i] = new Node();
                }

                _nodeIndex = 0;
            }


            //------------------------------------------------------
            //
            //  Internal Methods
            //
            //------------------------------------------------------

            #region Internal Methods

            internal void Trace()
            {
                for (int i = KeyCodes.Length - 1; i >= 0; i--)
                {
                    var code = KeyCodes[i];

                    if (Input.GetKey(code))
                    {
                        Trace(code);
                    }
                }

                var node = _head;

                while (node != null)
                {
                    if (!Input.GetKey(node.key))
                    {
                        OnKeyUp(node.key);

                        var next = node.next;
                        Remove(node);
                        node = next;
                    }
                    else
                    {
                        node = node.next;
                    }
                }
            }

            internal void Trace(KeyCode keyCode)
            {
                if (Contains(keyCode))
                {
                    return;
                }

                OnKeyDown(keyCode);

                Node node;

                if (_nodeIndex < 3)
                {
                    node = _nodePool[_nodeIndex++];
                }
                else
                {
                    node = new Node();
                }

                node.key = keyCode;

                AddLast(node);
            }

            #endregion


            //------------------------------------------------------
            //
            //  Private Static Methods
            //
            //------------------------------------------------------

            #region Private Static Methods

            private static void OnKeyDown(KeyCode code)
            {
                if (InputControl.focusedControl is null || InputControl.focusedControl.ControlStates.HasState(ControlState.WillLossFocus))
                {
                    _potentialFocusControl?.RaiseEvent(new KeyEventArgs(code, _potentialFocusControl, Control.KeyDownEvent));
                }
                else
                {
                    InputControl.focusedControl.RaiseEvent(new KeyEventArgs(code, InputControl.focusedControl, Control.KeyDownEvent));
                }
            }

            private static void OnKeyUp(KeyCode code)
            {
                if (InputControl.focusedControl is null || InputControl.focusedControl.ControlStates.HasState(ControlState.WillLossFocus))
                {
                    _potentialFocusControl?.RaiseEvent(new KeyEventArgs(code, _potentialFocusControl, Control.KeyUpEvent));
                }
                else
                {
                    InputControl.focusedControl.RaiseEvent(new KeyEventArgs(code, InputControl.focusedControl, Control.KeyUpEvent));
                }
            }

            #endregion


            //------------------------------------------------------
            //
            //  Private Methods
            //
            //------------------------------------------------------

            #region Private Methods

            private void AddLast(Node node)
            {
                if (_tail is { } tail)
                {
                    tail.next = node;
                    node.prev = tail;
                }
                else
                {
                    _head = node;
                }

                _tail = node;
            }

            private bool Contains(KeyCode keyCode)
            {
                var node = _tail;

                while (node != null)
                {
                    if (node.key == keyCode)
                    {
                        return true;
                    }

                    node = node.prev;
                }

                return false;
            }

            private void Remove(Node node)
            {
                if (node.prev != null)
                {
                    node.prev.next = node.next;
                }
                else
                {
                    _head = node.next;
                }

                if (node.next != null)
                {
                    node.next.prev = node.prev;
                }
                else
                {
                    _tail = node.prev;
                }

                node.prev = null;
                node.next = null;

                if (_nodeIndex > 0)
                {
                    _nodePool[--_nodeIndex] = node;
                }
            }

            #endregion


            //------------------------------------------------------
            //
            //  Private Fields
            //
            //------------------------------------------------------

            #region Private Fields

            private Node? _head;
            private Node? _tail;

            private readonly Node[] _nodePool;
            private int _nodeIndex;

            #endregion


            private sealed class Node
            {
                public KeyCode key;

                public Node? prev;
                public Node? next;
            }
        }
    }
}
