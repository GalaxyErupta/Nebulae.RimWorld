using Nebulae.RimWorld.UI.Core.Data;
using Nebulae.RimWorld.UI.Utilities;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Verse;

namespace Nebulae.RimWorld.UI.Controls.Basic
{
    /// <summary>
    /// 标签控件
    /// </summary>
    public sealed class Label : FrameworkControl
    {
        //------------------------------------------------------
        //
        //  Dependency Properties
        //
        //------------------------------------------------------

        #region Dependency Properties

        #region Anchor
        /// <summary>
        /// 获取或设置 <see cref="Label"/> 的文本锚点
        /// </summary>
        public TextAnchor Anchor
        {
            get { return GetRequiredValue<TextAnchor>(AnchorProperty); }
            set { SetValue(AnchorProperty, value); }
        }

        /// <summary>
        /// 标识 <see cref="Anchor"/> 依赖属性
        /// </summary>
        public static readonly DependencyProperty AnchorProperty =
            DependencyProperty.Register(nameof(Anchor), typeof(TextAnchor), typeof(Label),
                new PropertyMetadata(TextAnchor.MiddleCenter, OnAnchorChanged));

        private static void OnAnchorChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var label = (Label)d;
            label._drawer = TextUtility.CreateLabelDrawer(e.GetRequiredNewValue<TextAnchor>(), label.FontSize);
        }
        #endregion

        #region FontSize
        /// <summary>
        /// 获取或设置字体大小
        /// </summary>
        public GameFont FontSize
        {
            get { return GetRequiredValue<GameFont>(FontSizeProperty); }
            set { SetValue(FontSizeProperty, value); }
        }

        /// <summary>
        /// 标识 <see cref="FontSize"/> 依赖属性
        /// </summary>
        public static readonly DependencyProperty FontSizeProperty =
            DependencyProperty.Register(nameof(FontSize), typeof(GameFont), typeof(Label),
                new ControlPropertyMetadata(GameFont.Small, TextUtility.CoerceFontSize, OnFontSizeChanged, ControlRelation.Arrange));

        private static void OnFontSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var label = (Label)d;
            label._drawer = TextUtility.CreateLabelDrawer(label.Anchor, e.GetRequiredNewValue<GameFont>());
        }
        #endregion

        #region Text
        /// <summary>
        /// 获取或设置 <see cref="Label"/> 的文本内容
        /// </summary>
        [AllowNull]
        public string Text
        {
            get { return (string?)GetValue(TextProperty) ?? string.Empty; }
            set { SetValue(TextProperty, value ?? string.Empty); }
        }

        /// <summary>
        /// 标识 <see cref="Text"/> 依赖属性
        /// </summary>
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(Label),
                new ControlPropertyMetadata(string.Empty, CoerceText, ControlRelation.Measure));

        private static object CoerceText(DependencyObject d, object? baseValue)
        {
            return baseValue is string text && !string.IsNullOrWhiteSpace(text) ? text : string.Empty;
        }
        #endregion

        #endregion


        /// <summary>
        /// 初始化 <see cref="Label"/> 的新实例
        /// </summary>
        public Label() { }


        //------------------------------------------------------
        //
        //  Protected Methods
        //
        //------------------------------------------------------

        #region Protected Methods

        /// inheritdoc/>
        protected override Rect ArrangeOverride(Rect availableRect)
        {
            if (string.IsNullOrEmpty(_cache))
            {
                _labelRect = new Rect(availableRect.x, availableRect.y, 0f, 0f);
            }
            else
            {
                Size labelSize = new(_cache.CalculateLength(GetRequiredValue<GameFont>(FontSizeProperty)), RenderSize.Height);

                _labelRect = GetRequiredValue<TextAnchor>(AnchorProperty) switch
                {
                    TextAnchor.UpperLeft => labelSize.AlignToArea(availableRect, HorizontalAlignment.Left, VerticalAlignment.Top),
                    TextAnchor.UpperCenter => labelSize.AlignToArea(availableRect, HorizontalAlignment.Center, VerticalAlignment.Top),
                    TextAnchor.UpperRight => labelSize.AlignToArea(availableRect, HorizontalAlignment.Right, VerticalAlignment.Top),
                    TextAnchor.MiddleLeft => labelSize.AlignToArea(availableRect, HorizontalAlignment.Left, VerticalAlignment.Center),
                    TextAnchor.MiddleCenter => labelSize.AlignToArea(availableRect, HorizontalAlignment.Center, VerticalAlignment.Center),
                    TextAnchor.MiddleRight => labelSize.AlignToArea(availableRect, HorizontalAlignment.Right, VerticalAlignment.Center),
                    TextAnchor.LowerLeft => labelSize.AlignToArea(availableRect, HorizontalAlignment.Left, VerticalAlignment.Bottom),
                    TextAnchor.LowerCenter => labelSize.AlignToArea(availableRect, HorizontalAlignment.Center, VerticalAlignment.Bottom),
                    TextAnchor.LowerRight => labelSize.AlignToArea(availableRect, HorizontalAlignment.Right, VerticalAlignment.Bottom),
                    _ => availableRect,
                };
            }

            return availableRect;
        }

        /// inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            var fontSize = GetRequiredValue<GameFont>(FontSizeProperty);
            var text = (string?)GetValue(TextProperty) ?? string.Empty;

            var width = text.CalculateLength(fontSize);

            // Usually means grid is calculating auto size
            if (float.IsNaN(availableSize.Width))
            {
                _cache = text;
            }
            else
            {
                width = availableSize.Width;
                _cache = string.IsNullOrEmpty(text) ? string.Empty : text.Truncate(width, fontSize);
            }

            return new Size(width, fontSize.GetHeight());
        }

        /// inheritdoc/>
        protected override SegmentResult SegmentCore(Rect visiableRect)
        {
            visiableRect = visiableRect.IntersectWith(RegionRect);
            return new SegmentResult(visiableRect.IntersectWith(_labelRect), visiableRect);
        }

        /// <inheritdoc/>
        protected override void DrawCore(ControlState states)
        {
            if (states.HasState(ControlState.Disabled))
            {
                GUI.color *= Widgets.InactiveColor;
            }

            _drawer(_cache, RenderRect);
        }

        #endregion


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------

        #region Private Fields

        private static readonly LabelCache DefaultDrawer = TextUtility.CreateLabelDrawer(TextAnchor.MiddleCenter, GameFont.Small);

        private string _cache = string.Empty;
        private LabelCache _drawer = DefaultDrawer;

        private Rect _labelRect;

        #endregion
    }
}
