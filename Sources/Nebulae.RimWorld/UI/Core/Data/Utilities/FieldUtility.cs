using System;
using System.Reflection;

namespace Nebulae.RimWorld.UI.Core.Data.Utilities
{
    /// <summary>
    /// 字段工具类
    /// </summary>
    public static class FieldUtility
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
        /// 获取字段的值
        /// </summary>
        /// <typeparam name="T">字段值将转化成的类型</typeparam>
        /// <param name="type">拥有字段的类型</param>
        /// <param name="name">字段名称</param>
        /// <param name="obj">目标实例</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的字段值。</returns>
        /// <exception cref="MissingFieldException">当无法在 <paramref name="obj"/> 中找到名为 <paramref name="name"/> 的字段时发生。</exception>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将字段值转化为 <typeparamref name="T"/> 类型时发生。</exception>
        public static T? GetFieldValue<T>(this Type type, string name, object? obj, BindingFlags flags = DefaultFlags)
        {
            if (type.GetField(name, flags) is FieldInfo field)
            {
                return GetValue<T>(field, obj);
            }
            else
            {
                throw new MissingFieldException(type.FullName, name);
            }
        }

        /// <summary>
        /// 获取字段的值
        /// </summary>
        /// <typeparam name="TClass">拥有字段的类型</typeparam>
        /// <typeparam name="TValue">字段值将转化成的类型</typeparam>
        /// <param name="obj">目标实例</param>
        /// <param name="name">字段名称</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <returns>转化为 <typeparamref name="TValue"/> 类型的字段值。</returns>
        /// <exception cref="MissingFieldException">当无法在 <paramref name="obj"/> 中找到名为 <paramref name="name"/> 的字段时发生。</exception>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将字段值转化为 <typeparamref name="TValue"/> 类型时发生。</exception>
        public static TValue GetFieldValue<TClass, TValue>(TClass obj, string name, BindingFlags flags = DefaultFlags)
        {
            Type classType = typeof(TClass);

            if (classType.GetField(name, flags) is FieldInfo field)
            {
                return GetValue<TValue>(field, obj);
            }
            else
            {
                throw new MissingFieldException(classType.FullName, name);
            }
        }

        /// <summary>
        /// 获取字段的值
        /// </summary>
        /// <typeparam name="T">字段值将转化成的类型</typeparam>
        /// <param name="field">字段信息</param>
        /// <param name="obj">目标实例</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的字段值。</returns>
        /// <exception cref="InvalidCastException">当 <see cref="Convert"/> 无法将字段值转化为 <typeparamref name="T"/> 类型时发生。</exception>
        public static T GetValue<T>(this FieldInfo field, object? obj)
        {
            Type fieldType = field.FieldType;
            Type targetType = typeof(T);

            if (fieldType == targetType)
            {
                return (T)field.GetValue(obj)!;
            }

            if (!ConvertUtility.IsConvertible(fieldType, targetType))
            {
                throw new InvalidCastException($"Cannot cast type: {fieldType} to type: {targetType}.");
            }

            return (T)Convert.ChangeType(field.GetValue(obj), targetType)!;
        }

        #endregion


        //------------------------------------------------------
        //
        //  Set Value
        //
        //------------------------------------------------------

        #region Set Value

        /// <summary>
        /// 设置字段的值
        /// </summary>
        /// <typeparam name="T">赋给字段的值的类型</typeparam>
        /// <param name="type">拥有字段的类型</param>
        /// <param name="name">字段名称</param>
        /// <param name="obj">目标实例</param>
        /// <param name="value">要设置的值</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的字段值。</returns>
        /// <exception cref="MissingFieldException">当无法在 <paramref name="obj"/> 中找到名为 <paramref name="name"/> 的字段时发生。</exception>
        public static void SetFieldValue<T>(this Type type, string name, object? obj, T value, BindingFlags flags = DefaultFlags)
        {
            if (type.GetField(name, flags) is FieldInfo field)
            {
                SetValue(field, obj, value);
            }
            else
            {
                throw new MissingFieldException(type.FullName, name);
            }
        }

        /// <summary>
        /// 设置字段的值
        /// </summary>
        /// <typeparam name="TClass">拥有字段的类型</typeparam>
        /// <typeparam name="TValue">赋给字段的值的类型</typeparam>
        /// <param name="obj">目标实例</param>
        /// <param name="name">字段名称</param>
        /// <param name="value">要设置的值</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <exception cref="MissingFieldException">当无法在 <typeparamref name="TClass"/> 中找到名为 <paramref name="name"/> 的字段时发生。</exception>
        public static void SetFieldValue<TClass, TValue>(TClass obj, string name, TValue value, BindingFlags flags = DefaultFlags)
        {
            Type classType = typeof(TClass);

            if (classType.GetField(name, flags) is FieldInfo field)
            {
                SetValue(field, obj, value);
            }
            else
            {
                throw new MissingFieldException(classType.FullName, name);
            }
        }

        /// <summary>
        /// 设置字段的值
        /// </summary>
        /// <typeparam name="T">赋给字段的值的类型</typeparam>
        /// <param name="field">字段信息</param>
        /// <param name="obj">目标实例</param>
        /// <param name="value">要设置的值</param>
        public static void SetValue<T>(this FieldInfo field, object? obj, T value)
        {
            Type fieldType = field.FieldType;
            Type sourceType = typeof(T);

            if (fieldType == sourceType)
            {
                field.SetValue(obj, value);
                return;
            }

            if (!ConvertUtility.IsConvertible(sourceType, fieldType))
            {
                throw new InvalidCastException($"Cannot cast type: {sourceType} to type: {fieldType}.");
            }

            field.SetValue(obj, Convert.ChangeType(value, fieldType));
        }

        #endregion
    }
}
