using Nebulae.RimWorld.UI.Automation.Attributes;
using Nebulae.RimWorld.UI.Controls;
using Nebulae.RimWorld.UI.Controls.Basic;
using Nebulae.RimWorld.UI.Controls.Converters;
using Nebulae.RimWorld.UI.Controls.Panels;
using Nebulae.RimWorld.UI.Core.Data;
using Nebulae.RimWorld.UI.Core.Data.Bindings;
using Nebulae.RimWorld.UI.Core.Data.Utilities;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;
using Verse;
using Grid = Nebulae.RimWorld.UI.Controls.Panels.Grid;

namespace Nebulae.RimWorld.UI.Automation
{
    /// <summary>
    /// 自动布局系统
    /// </summary>
    public static class AutoLayoutSystem
    {
        /// <summary>
        /// 标准自动布局控件高度
        /// </summary>
        public const float StandardRowHeight = 34f;


        #region Create Boolean Entry
        /// <summary>
        /// 为可转化为 <see cref="ToggleState"/> 的设置选项创建一个 <see cref="CheckBox"/>
        /// </summary>
        /// <typeparam name="T">保存数据的类型</typeparam>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entryName">设置选项对应的成员的名称</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="readOnly">选项是否不可修改</param>
        /// <param name="mode"><see cref="CheckBox"/> 与对应数据的绑定模式</param>
        /// <returns>指定条目对应的 <see cref="CheckBox"/> 的实例。</returns>
        public static CheckBox CreateBooleanEntry<T>(T settings, string entryName, string label, string tooltip, bool readOnly = false, BindingMode mode = BindingMode.OneWay)
        {
            ArgumentNullException.ThrowIfNull(settings);
            return CreateBooleanEntry(settings, entryName, typeof(T).GetValue<bool>(entryName, settings), label, tooltip, readOnly, mode);
        }

        /// <summary>
        /// 为可转化为 <see cref="ToggleState"/> 的设置选项创建一个 <see cref="CheckBox"/>
        /// </summary>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entryName">设置选项对应的成员的名称</param>
        /// <param name="entryValue">设置选项对应的值</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="readOnly">选项是否不可修改</param>
        /// <param name="mode"><see cref="CheckBox"/> 与对应数据的绑定模式</param>
        /// <returns>指定条目对应的 <see cref="CheckBox"/> 的实例。</returns>
        public static CheckBox CreateBooleanEntry(object settings, string entryName, bool entryValue, string label, string tooltip, bool readOnly = false, BindingMode mode = BindingMode.OneWay)
        {
            var checkBox = new CheckBox
            {
                Padding = new Thickness(12f, 0f, 12f, 0f),
                State = entryValue ? ToggleState.On : ToggleState.Off,
                Text = label,
                Tooltip = tooltip
            };

            if (readOnly)
            {
                checkBox.IsEnabled = false;
            }
            else
            {
                Binding.Create(
                    checkBox,
                    ToggleButton.StateProperty,
                    settings,
                    entryName,
                    mode,
                    ToggleStateToBoolean.Instance);
            }

            return checkBox;
        }

        /// <summary>
        /// 为可转化为 <see cref="ToggleState"/> 的设置选项创建一个 <see cref="CheckBox"/>
        /// </summary>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entry">设置选项对应的依赖属性标识</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="readOnly">选项是否不可修改</param>
        /// <param name="mode"><see cref="CheckBox"/> 与对应数据的绑定模式</param>
        /// <returns>指定条目对应的 <see cref="CheckBox"/> 的实例。</returns>
        public static CheckBox CreateBooleanEntry(DependencyObject settings, DependencyProperty entry, string label, string tooltip, bool readOnly = false, BindingMode mode = BindingMode.TwoWay)
        {
            var converter = entry.ValueType == typeof(bool)
                ? ToggleStateToBoolean.Instance
                : BindingBase.GetDefaultConverter(typeof(ToggleState), entry.ValueType);
            var checkBox = new CheckBox
            {
                Padding = new Thickness(12f, 0f, 12f, 0f),
                Text = label,
                Tooltip = tooltip
            };

            var entryValue = settings.GetValue(entry);
            checkBox.State = entry.RequireValue<ToggleState>(converter is null
                ? entryValue
                : converter.ConvertBack(entryValue, typeof(ToggleState), CultureInfo.CurrentCulture));

            if (readOnly)
            {
                checkBox.IsEnabled = false;
            }
            else
            {
                Binding.Create(
                checkBox,
                ToggleButton.StateProperty,
                settings,
                entry,
                mode,
                converter);
            }

            return checkBox;
        }
        #endregion

        #region Create Number Entry
        /// <summary>
        /// 为可转化为 <see cref="float"/> 类型的设置选项创建一个带有输入和滑动两种修改方式的布局
        /// </summary>
        /// <typeparam name="T">保存数据的类型</typeparam>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entryName">设置选项对应的成员的名称</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="minValue">选项的最小值</param>
        /// <param name="maxValue">选项的最大值</param>
        /// <param name="decimals">小数部分的位数</param>
        /// <param name="isPercentage">是否以小数形式显示值</param>
        /// <param name="readOnly">输入框是否为只读状态</param>
        /// <param name="mode">设置控件与对应数据的绑定模式</param>
        /// <returns>指定条目对应的带有输入和滑动两种修改方式的布局。</returns>
        public static Grid CreateNumberEntry<T>(T settings, string entryName, string label, string tooltip, float minValue, float maxValue, ushort decimals, bool isPercentage = false, bool readOnly = false, BindingMode mode = BindingMode.OneWay)
        {
            ArgumentNullException.ThrowIfNull(settings);
            return CreateNumberEntry(settings, entryName, typeof(T).GetValue<float>(entryName, settings), label, tooltip, minValue, maxValue, decimals, isPercentage, readOnly, mode);
        }

        /// <summary>
        /// 为可转化为 <see cref="float"/> 类型的设置选项创建一个设置控件
        /// </summary>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entryName">设置选项对应的成员的名称</param>
        /// <param name="entryValue">设置选项的当前值</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="minValue">选项的最小值</param>
        /// <param name="maxValue">选项的最大值</param>
        /// <param name="decimals">小数部分的位数</param>
        /// <param name="isPercentage">是否以小数形式显示值</param>
        /// <param name="readOnly">输入框是否为只读状态</param>
        /// <param name="mode">设置控件与对应数据的绑定模式</param>
        /// <returns>指定条目对应的设置控件。</returns>
        public static Grid CreateNumberEntry(object settings, string entryName, float entryValue, string label, string tooltip, float minValue, float maxValue, ushort decimals, bool isPercentage = false, bool readOnly = false, BindingMode mode = BindingMode.OneWay)
        {
            var entryLabel = new Label
            {
                Anchor = TextAnchor.MiddleLeft,
                Text = label,
                Tooltip = tooltip
            };

            var numberBox = new NumberBox
            {
                Decimals = decimals,
                IsPercentage = isPercentage,
                IsReadOnly = readOnly,
                MaxValue = maxValue,
                MinValue = minValue,
                Tooltip = tooltip,
                Value = entryValue
            };

            var slider = new Slider
            {
                Decimals = decimals,
                HorizontalAlignment = HorizontalAlignment.Right,
                IsPercentage = isPercentage,
                MaxWidth = 500f,
                MaxValue = maxValue,
                MinValue = minValue,
                Tooltip = tooltip,
                ShowLabels = true,
                Value = entryValue
            };

            if (readOnly)
            {
                slider.IsEnabled = false;
            }
            else
            {
                Binding.Create(slider, Slider.ValueProperty, numberBox, NumberBox.ValueProperty, BindingMode.TwoWay);
                Binding.Create(slider, Slider.ValueProperty, settings, entryName, mode);
            }

            return new Grid { Padding = new Thickness(12f, 0f, 12f, 0f) }.DefineColumns(Grid.Auto, Grid.Remain, 100f).DefineRows(StandardRowHeight)
                .Set(entryLabel, slider, numberBox);
        }

        /// <summary>
        /// 为可转化为 <see cref="float"/> 类型的设置选项创建一个设置控件
        /// </summary>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entry">设置选项对应的依赖属性标识</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="minValue">选项的最小值</param>
        /// <param name="maxValue">选项的最大值</param>
        /// <param name="decimals">小数部分的位数</param>
        /// <param name="isPercentage">是否以小数形式显示值</param>
        /// <param name="readOnly">输入框是否为只读状态</param>
        /// <param name="mode">设置控件与对应数据的绑定模式</param>
        /// <returns>指定条目对应的设置控件。</returns>
        public static Grid CreateNumberEntry(DependencyObject settings, DependencyProperty entry, string label, string tooltip, float minValue, float maxValue, ushort decimals, bool isPercentage = false, bool readOnly = false, BindingMode mode = BindingMode.TwoWay)
        {
            var entryLabel = new Label
            {
                Anchor = TextAnchor.MiddleLeft,
                Text = label,
                Tooltip = tooltip
            };

            var converter = BindingBase.GetDefaultConverter(typeof(float), entry.ValueType);

            var numberBox = new NumberBox
            {
                Decimals = decimals,
                IsPercentage = isPercentage,
                IsReadOnly = readOnly,
                MaxValue = maxValue,
                MinValue = minValue,
                Tooltip = tooltip,
            };

            var slider = new Slider
            {
                Decimals = decimals,
                HorizontalAlignment = HorizontalAlignment.Right,
                IsPercentage = isPercentage,
                MaxWidth = 500f,
                MaxValue = maxValue,
                MinValue = minValue,
                Tooltip = tooltip,
                ShowLabels = true
            };

            var entryValue = settings.GetValue(entry);
            var number = entry.RequireValue<float>(converter is null
                ? entryValue
                : converter.ConvertBack(entryValue, typeof(float), CultureInfo.CurrentCulture));
            numberBox.Value = number;
            slider.Value = number;

            if (readOnly)
            {
                slider.IsEnabled = false;
            }
            else
            {
                Binding.Create(slider, Slider.ValueProperty, numberBox, NumberBox.ValueProperty, BindingMode.TwoWay, converter);
                Binding.Create(slider, Slider.ValueProperty, settings, entry, mode, converter);
            }

            return new Grid { Padding = new Thickness(12f, 0f, 12f, 0f) }.DefineColumns(Grid.Auto, Grid.Remain, 100f).DefineRows(StandardRowHeight)
                .Set(entryLabel, slider, numberBox);
        }
        #endregion

        #region Create Text Entry
        /// <summary>
        /// 为可转化为 <see cref="string"/> 类型的设置选项创建一个 <see cref="TextBox"/>
        /// </summary>
        /// <typeparam name="T">保存数据的类型</typeparam>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entryName">设置选项对应的成员的名称</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="wrapText">输入框文字是否自动换行</param>
        /// <param name="fontSize">字体尺寸</param>
        /// <param name="inputValidator">输入字符的正则表达式</param>
        /// <param name="readOnly">输入框是否为只读状态</param>
        /// <param name="mode">设置控件与对应数据的绑定模式</param>
        /// <returns>指定条目对应的 <see cref="TextBox"/>。</returns>
        public static Grid CreateTextEntry<T>(T settings, string entryName, string label, string tooltip, bool wrapText = false, GameFont fontSize = GameFont.Small, Regex? inputValidator = null, bool readOnly = false, BindingMode mode = BindingMode.OneWay)
        {
            ArgumentNullException.ThrowIfNull(settings);
            return CreateTextEntry(settings, entryName, typeof(T).GetValue<string>(entryName, settings), label, tooltip, wrapText, fontSize, inputValidator, readOnly, mode);
        }

        /// <summary>
        /// 为可转化为 <see cref="string"/> 类型的设置选项创建一个 <see cref="TextBox"/>
        /// </summary>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entryName">设置选项对应的成员的名称</param>
        /// <param name="entryValue">设置选项对应的值</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="wrapText">输入框文字是否自动换行</param>
        /// <param name="fontSize">字体尺寸</param>
        /// <param name="inputValidator">输入字符的正则表达式</param>
        /// <param name="readOnly">输入框是否为只读状态</param>
        /// <param name="mode">设置控件与对应数据的绑定模式</param>
        /// <returns>指定条目对应的 <see cref="TextBox"/>。</returns>
        public static Grid CreateTextEntry(object settings, string entryName, string? entryValue, string label, string tooltip, bool wrapText = false, GameFont fontSize = GameFont.Small, Regex? inputValidator = null, bool readOnly = false, BindingMode mode = BindingMode.OneWay)
        {
            var entryLabel = new Label
            {
                Anchor = TextAnchor.MiddleLeft,
                Text = label,
                Tooltip = tooltip
            };

            if (wrapText)
            {
                entryLabel.VerticalAlignment = VerticalAlignment.Top;
            }

            var textBox = new TextBox
            {
                FontSize = fontSize,
                InputValidator = inputValidator,
                IsReadOnly = readOnly,
                Text = entryValue,
                Tooltip = tooltip,
                WrapText = wrapText
            };

            if (!readOnly)
            {
                Binding.Create(textBox, TextBox.TextProperty, settings, entryName, mode);
            }

            return new Grid { Padding = new Thickness(12f, 4f, 12f, 4f) }
                .DefineColumns(Grid.Auto, Grid.Remain, 260f)
                .DefineRows(Grid.Auto)
                .Set(entryLabel, null, textBox);
        }

        /// <summary>
        /// 为可转化为 <see cref="string"/> 类型的设置选项创建一个 <see cref="TextBox"/>
        /// </summary>
        /// <param name="settings">保存数据的实例</param>
        /// <param name="entry">设置选项对应的依赖属性标识</param>
        /// <param name="label">选项的标签文字</param>
        /// <param name="tooltip">选项的提示框文字</param>
        /// <param name="wrapText">输入框文字是否自动换行</param>
        /// <param name="fontSize">字体尺寸</param>
        /// <param name="inputValidator">输入字符的正则表达式</param>
        /// <param name="readOnly">输入框是否为只读状态</param>
        /// <param name="mode">设置控件与对应数据的绑定模式</param>
        /// <returns>指定条目对应的 <see cref="TextBox"/>。</returns>
        public static Grid CreateTextEntry(DependencyObject settings, DependencyProperty entry, string label, string tooltip, bool wrapText = false, GameFont fontSize = GameFont.Small, Regex? inputValidator = null, bool readOnly = false, BindingMode mode = BindingMode.TwoWay)
        {
            var entryLabel = new Label
            {
                Anchor = TextAnchor.MiddleLeft,
                Text = label,
                Tooltip = tooltip
            };

            if (wrapText)
            {
                entryLabel.VerticalAlignment = VerticalAlignment.Top;
            }

            var converter = BindingBase.GetDefaultConverter(typeof(string), entry.ValueType);
            object? entryValue = settings.GetValue(entry);
            if (converter is not null && entryValue is not null)
            {
                entryValue = converter.ConvertBack(entryValue, typeof(string), CultureInfo.InvariantCulture);
            }

            var textBox = new TextBox
            {
                FontSize = fontSize,
                InputValidator = inputValidator,
                IsReadOnly = readOnly,
                Text = (string?)entryValue,
                Tooltip = tooltip,
                WrapText = wrapText
            };

            if (!readOnly)
            {
                Binding.Create(textBox, TextBox.TextProperty, settings, entry, mode, converter);
            }

            return new Grid { Padding = new Thickness(12f, 4f, 12f, 4f) }
                .DefineColumns(Grid.Auto, Grid.Remain, 260f)
                .DefineRows(Grid.Auto)
                .Set(entryLabel, null, textBox);
        }
        #endregion


        /// <summary>
        /// 生成一个布局面板，包含所有布局条目
        /// </summary>
        /// <typeparam name="T">保存数据的类型</typeparam>
        /// <param name="model">保存数据的对象</param>
        /// <returns>包含所有设置条目的 <see cref="StackPanel"/>。</returns>
        public static StackPanel GenerateLayout<T>(this T model)
        {
            ArgumentNullException.ThrowIfNull(model);
            var type = typeof(T);
            var settingAttribute = type.GetCustomAttribute<LayoutModelAttribute>(false)
                ?? throw new InvalidOperationException($"Failed to generate layout for type '{type}': a [{typeof(LayoutModelAttribute)}] is required on the type definition.");

            try
            {
                return new StackPanel { VerticalAlignment = VerticalAlignment.Top }
                    .Set(ProcessMembers(model, settingAttribute.TraslationKeyPrefix, type));
            }
            catch (Exception e)
            {
                throw new InvalidOperationException($"Failed to generate layout for type '{type}'.", e);
            }
        }


        //------------------------------------------------------
        //
        //  Private Static Methods
        //
        //------------------------------------------------------

        #region Private Static Methods

        private static IEnumerable<Control> ProcessMembers(object owner, string translationKeyPrefix, Type type)
        {
            var members = type.GetMembers(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static | BindingFlags.Instance);
            var count = members.Length;

            if (count < 1)
            {
                yield break;
            }

            var keyBuilder = new StringBuilder(120);

            for (int i = 0; i < count; i++)
            {
                var member = members[i];

                if (member.GetCustomAttribute(typeof(LayoutEntryBaseAttribute)) is LayoutEntryBaseAttribute entryInfo)
                {
                    var model = new LayoutModel(keyBuilder, translationKeyPrefix, entryInfo, member, owner);

                    switch (model.EntryType)
                    {
                        case LayoutEntryType.Boolean:
                            yield return CreateBooleanEntry(model.Owner, model.Name, model.GetValue<bool>(), model.Label, model.Tooltip, model.Info.ReadOnly, model.Info.BindingMode);
                            break;
                        case LayoutEntryType.Number:
                            var numberEntry = (NumberEntryAttribute)model.Info;
                            yield return CreateNumberEntry(model.Owner, model.Name, model.GetValue<float>(), model.Label, model.Tooltip, numberEntry.MinValue, numberEntry.MaxValue, numberEntry.Decimals, numberEntry.IsPercentage, model.Info.ReadOnly, numberEntry.BindingMode);
                            break;
                        case LayoutEntryType.String:
                            var textEntry = (TextEntryAttribute)model.Info;
                            yield return CreateTextEntry(model.Owner, model.Name, model.GetValue<string>(), model.Label, model.Tooltip, textEntry.WrapText, textEntry.FontSize, null, textEntry.ReadOnly, textEntry.BindingMode);
                            break;
                        default:
                            break;
                    }
                }
            }
        }

        #endregion
    }
}
