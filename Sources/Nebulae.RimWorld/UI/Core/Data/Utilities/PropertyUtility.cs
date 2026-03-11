using System;
using System.Reflection;

namespace Nebulae.RimWorld.UI.Core.Data.Utilities
{
    /// <summary>
    /// 属性工具类
    /// </summary>
    public static class PropertyUtility
    {
        /// <summary>
        /// 默认的成员搜索方式
        /// </summary>
        public const BindingFlags DefaultFlags = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;


        //------------------------------------------------------
        //
        //  Get Value
        //
        //------------------------------------------------------

        #region Get Value

        /// <summary>
        /// 获取属性的值
        /// </summary>
        /// <typeparam name="T">字段值将转化成的类型</typeparam>
        /// <param name="type">拥有属性的类型</param>
        /// <param name="name">属性名称</param>
        /// <param name="obj">目标实例</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的属性值。</returns>
        /// <exception cref="MissingFieldException">当无法在 <paramref name="obj"/> 中找到名为 <paramref name="name"/> 的属性时发生。</exception>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将属性值转化为 <typeparamref name="T"/> 类型时发生。</exception>
        public static T GetPropertyValue<T>(this Type type, string name, object obj, BindingFlags flags = DefaultFlags)
        {
            if (type.GetProperty(name, flags) is PropertyInfo property)
            {
                return property.GetValue<T>(obj);
            }
            else
            {
                throw new MissingMemberException(type.FullName, name);
            }
        }

        /// <summary>
        /// 获取属性值
        /// </summary>
        /// <typeparam name="TClass">拥有属性的类型</typeparam>
        /// <typeparam name="TValue">返回值的类型</typeparam>
        /// <param name="obj">目标实例</param>
        /// <param name="name">属性名称</param>
        /// <param name="flags">绑定标志</param>
        /// <returns>转化为 <typeparamref name="TValue"/> 类型的属性值。</returns>
        /// <exception cref="MissingMemberException">当无法在 <typeparamref name="TClass"/> 中找到名为 <paramref name="name"/> 的属性时发生。</exception>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将属性值转化为 <typeparamref name="TValue"/> 时发生。</exception>
        public static TValue GetPropertyValue<TClass, TValue>(TClass obj, string name, BindingFlags flags = DefaultFlags)
        {
            ArgumentNullException.ThrowIfNull(obj);
            Type type = typeof(TClass);

            if (type.GetProperty(name, flags) is PropertyInfo property)
            {
                return property.GetValue<TValue>(obj);
            }
            else
            {
                throw new MissingMemberException(type.FullName, name);
            }
        }

        /// <summary>
        /// 获取属性的值
        /// </summary>
        /// <typeparam name="T">属性值将转化成的类型</typeparam>
        /// <param name="property">属性信息</param>
        /// <param name="obj">目标实例</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的属性值。</returns>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将属性值转化为 <typeparamref name="T"/> 类型时发生。</exception>
        public static T GetValue<T>(this PropertyInfo property, object? obj)
        {
            Type propertyType = property.PropertyType;
            Type targetType = typeof(T);

            if (propertyType == targetType)
            {
                return (T)property.GetValue(obj)!;
            }

            if (!ConvertUtility.IsConvertible(property.PropertyType, targetType))
            {
                throw new InvalidCastException($"Cannot cast type: {propertyType} to type: {targetType}.");
            }

            return (T)Convert.ChangeType(property.GetValue(obj), targetType)!;
        }

        #endregion


        //------------------------------------------------------
        //
        //  Set Value
        //
        //------------------------------------------------------

        #region Set Value

        /// <summary>
        /// 设置属性的值
        /// </summary>
        /// <typeparam name="T">赋给属性的值的类型</typeparam>
        /// <param name="type">拥有属性的类型</param>
        /// <param name="name">属性名称</param>
        /// <param name="obj">拥有属性的实例</param>
        /// <param name="value">要赋给属性的值</param>
        /// <param name="flags">搜索属性的方式</param>
        /// <exception cref="MissingMemberException">当无法在 <paramref name="type"/> 中找到名为 <paramref name="name"/> 的属性时发生。</exception>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将 <paramref name="value"/> 转化为属性的类型时发生。</exception>
        public static void SetPropertyValue<T>(this Type type, string name, object obj, T value, BindingFlags flags = DefaultFlags)
        {
            if (type.GetProperty(name, flags) is PropertyInfo property)
            {
                SetValue(property, obj, value);
            }
            else
            {
                throw new MissingMemberException(type.FullName, name);
            }
        }

        /// <summary>
        /// 设置属性值
        /// </summary>
        /// <typeparam name="TClass">拥有属性的类型</typeparam>
        /// <typeparam name="TValue">赋给属性的值的类型</typeparam>
        /// <param name="obj">目标实例</param>
        /// <param name="name">属性名称</param>
        /// <param name="value">要设置的值</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <exception cref="MissingMemberException">当无法在 <typeparamref name="TClass"/> 中找到名为 <paramref name="name"/> 的属性时发生。</exception>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将 <paramref name="value"/> 转化为属性的类型时发生。</exception>
        public static void SetPropertyValue<TClass, TValue>(this TClass? obj, string name, TValue value, BindingFlags flags = DefaultFlags)
        {
            Type type = typeof(TClass);

            if (type.GetProperty(name, flags) is PropertyInfo property)
            {
                SetValue(property, obj, value);
            }
            else
            {
                throw new MissingMemberException(type.FullName, name);
            }
        }

        /// <summary>
        /// 设置属性的值
        /// </summary>
        /// <typeparam name="T">赋给属性的值的类型</typeparam>
        /// <param name="property">属性信息</param>
        /// <param name="obj">拥有属性的实例</param>
        /// <param name="value">要赋给属性的值</param>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将 <paramref name="value"/> 转化为属性的类型时发生。</exception>
        public static void SetValue<T>(this PropertyInfo property, object? obj, T value)
        {
            Type propertyType = property.PropertyType;
            Type sourceType = typeof(T);

            if (propertyType == sourceType)
            {
                property.SetValue(obj, value);
                return;
            }

            if (!ConvertUtility.IsConvertible(sourceType, propertyType))
            {
                throw new InvalidCastException($"Cannot cast type: {sourceType} to type: {propertyType}.");
            }

            property.SetValue(obj, Convert.ChangeType(value, propertyType));
        }

        #endregion
    }
}