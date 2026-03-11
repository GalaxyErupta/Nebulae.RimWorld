using Nebulae.RimWorld.UI.Core.Data;
using Nebulae.RimWorld.UI.Utilities;
using System.Diagnostics.CodeAnalysis;
using UnityEngine;
using Verse;

namespace Nebulae.RimWorld.UI.Controls.Basic
{
    /// <summary>
    /// 文本块控件
    /// </summary>
    public sealed class TextBlock : FrameworkControl
    {
        //------------------------------------------------------
        //
        //  Dependency Properties
        //
        //------------------------------------------------------

        #region Dependency Properties

        #region AutoHeight
        /// <summary>
        /// 获取或设置一个值，该值指示 <see cref="TextBlock"/> 是否根据内容调整高度
        /// </summary>
        public bool AutoHeight
        {
            get { return GetRequiredValue<bool>(AutoHeightProperty); }
            set { SetValue(AutoHeightProperty, value); }
        }

        /// <summary>
        /// 标识 <see cref="AutoHeight"/> 依赖属性
        /// </summary>
        public static readonly DependencyProperty AutoHeightProperty =
            DependencyProperty.Register(nameof(AutoHeight), typeof(bool), typeof(TextBlock),
                new ControlPropertyMetadata(true, ControlRelation.Measure));
        #endregion

        #region FontSize
        /// <summary>
        /// 获取或设置 <see cref="TextBlock"/> 的字体大小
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
            DependencyProperty.Register(nameof(FontSize), typeof(GameFont), typeof(TextBlock),
                new ControlPropertyMetadata(GameFont.Small, TextUtility.CoerceFontSize, OnFontSizeChanged, ControlRelation.Measure));

        private static void OnFontSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var textBlock = (TextBlock)d;
            textBlock._drawer = TextUtility.CreateLabelDrawer(TextAnchor.MiddleCenter, e.GetRequiredNewValue<GameFont>());
        }
        #endregion

        #region Text
        /// <summary>
        /// 获取或设置 <see cref="TextBlock"/> 的文本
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
            DependencyProperty.Register(nameof(Text), typeof(string), typeof(TextBlock),
                new ControlPropertyMetadata(string.Empty, CoerceText, OnTextChanged, ControlRelation.Measure));

        private static object CoerceText(DependencyObject d, object? baseValue)
        {
            return baseValue is string text && !string.IsNullOrWhiteSpace(text) ? text : string.Empty;
        }

        private static void OnTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            ((TextBlock)d)._cache = (string?)e.NewValue ?? string.Empty;
        }
        #endregion

        #endregion


        static TextBlock()
        {
            VerticalAlignmentProperty.OverrideMetadata(typeof(TextBlock),
                new PropertyMetadata(VerticalAlignment.Top));
        }

        /// <summary>
        /// 初始化 <see cref="TextBlock"/> 的新实例
        /// </summary>
        public TextBlock() { }


        //------------------------------------------------------
        //
        //  Protected Methods
        //
        //------------------------------------------------------

        #region Protected Methods

        /// <inheritdoc/>
        protected override Rect ArrangeOverride(Rect availableRect)
        {
            _cache = _cache.Truncate(availableRect, GetRequiredValue<GameFont>(FontSizeProperty));
            return availableRect;
        }

        /// <inheritdoc/>
        protected override Size MeasureOverride(Size availableSize)
        {
            if (GetRequiredValue<bool>(AutoHeightProperty))
            {
                float height = _cache.CalculateHeight(availableSize.Width, GetRequiredValue<GameFont>(FontSizeProperty));
                return new Size(availableSize.Width, Mathf.Clamp(height, GetRequiredValue<float>(MinHeightProperty), GetRequiredValue<float>(MaxHeightProperty)));
            }

            return availableSize;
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

        private static readonly LabelCache DefaultDrawer = TextUtility.CreateLabelDrawer(TextAnchor.UpperLeft, GameFont.Small);

        private string _cache = string.Empty;
        private LabelCache _drawer = DefaultDrawer;

        #endregion
    }
}
