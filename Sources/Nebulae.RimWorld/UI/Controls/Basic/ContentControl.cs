using Nebulae.RimWorld.UI.Utilities;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;

namespace Nebulae.RimWorld.UI.Controls.Basic
{
    /// <summary>
    /// 以其它控件作为内容的控件
    /// </summary>
    [DebuggerStepThrough]
    public abstract class ContentControl : FrameworkControl
    {
        //------------------------------------------------------
        //
        //  Public Properties
        //
        //------------------------------------------------------

        #region Public Properties

        /// <summary>
        /// 获取或设置 <see cref="ContentControl"/> 的内容控件
        /// </summary>
        public Control? Content
        {
            get => _content;
            set
            {
                if (!ReferenceEquals(_content, value))
                {
                    if (!IsEmpty)
                    {
                        _content.Parent = null;
                    }

                    _content = value;

                    if (!IsEmpty)
                    {
                        _content.Parent = this;
                    }

                    InvalidateMeasure();
                    OnContentChanged();
                }
            }
        }

        /// <summary>
        /// 获取一个值，指示 <see cref="ContentControl"/> 是否没有内容控件
        /// </summary>
        [MemberNotNullWhen(false, nameof(Content), nameof(_content))]
        public bool IsEmpty => _content is null;

        /// <inheritdoc/>
        public override IEnumerable<Control> LogicalChildren
        {
            get
            {
                if (!IsEmpty)
                {
                    yield return _content;
                }
            }
        }

        #endregion


        //------------------------------------------------------
        //
        //  Protected Methods
        //
        //------------------------------------------------------

        #region Protected Methods

        /// <inheritdoc/>
        protected override Rect ArrangeOverride(Rect availableRect) => IsEmpty ? availableRect : _content.Arrange(availableRect);

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize) => IsEmpty ? availableSize : _content.Measure(availableSize);

        /// <inheritdoc/>
        protected override SegmentResult SegmentCore(Rect visiableRect) => IsEmpty ? visiableRect.IntersectWith(RenderRect) : _content.Segment(visiableRect);

        /// <inheritdoc/>
        protected override HitTestResult HitTestCore(Vector2 hitPoint)
        {
            var result = HitTestResult.HitTest(this, hitPoint);

            if (!result.IsHit || IsEmpty)
            {
                return result;
            }

            var childResult = _content.HitTest(hitPoint);

            if (childResult.IsHit)
            {
                return childResult;
            }

            return result;
        }

        /// <inheritdoc/>
        protected override void DrawCore(ControlState states)
        {
            if (!IsEmpty)
            {
                _content.Draw();
            }
        }

        /// <summary>
        /// 当 <see cref="Content"/> 被更改时调用
        /// </summary>
        protected virtual void OnContentChanged() { }

        #endregion


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------

        #region Private Fields

        private Control? _content;

        // Cache


        #endregion
    }
}
