using System;
using System.Reflection;

namespace Nebulae.RimWorld.UI.Core.Data.Utilities
{
    /// <summary>
    /// 类成员帮助类
    /// </summary>
    public static class MemberUtility
    {
        /// <summary>
        /// 默认的成员搜索方式
        /// </summary>
        public const BindingFlags DefaultFlags = BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;


        /// <summary>
        /// 获取字段或属性的值
        /// </summary>
        /// <typeparam name="T">获取的值将转换成的类型</typeparam>
        /// <param name="type">拥有字段或属性的类型</param>
        /// <param name="name">字段或属性名称</param>
        /// <param name="obj">目标对象</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的字段值或属性值。</returns>
        /// <exception cref="MissingMemberException">当无法在 <paramref name="obj"/> 中找到名为 <paramref name="name"/> 的字段或属性时发生。</exception>
        public static T GetValue<T>(this Type type, string name, object obj, BindingFlags flags = DefaultFlags)
        {
            var members = type.GetMember(name, MemberTypes.Field | MemberTypes.Property, flags);

            for (int i = 0; i < members.Length; i++)
            {
                if (members[i] is FieldInfo field)
                {
                    return FieldUtility.GetValue<T>(field, obj)!;
                }
                else if (members[i] is PropertyInfo property)
                {
                    return PropertyUtility.GetValue<T>(property, obj);
                }
            }

            throw new MissingMemberException(type.FullName, name);
        }

        /// <summary>
        /// 获取字段或属性的值
        /// </summary>
        /// <typeparam name="T">获取的值将转换成的类型</typeparam>
        /// <param name="member">可能为字段或属性的成员</param>
        /// <param name="obj">目标对象</param>
        /// <returns>转化为 <typeparamref name="T"/> 类型的字段值或属性值。</returns>
        /// <exception cref="ArgumentException">当 <paramref name="member"/> 不是字段或属性时发生。</exception>
        public static T GetValue<T>(this MemberInfo member, object? obj)
        {
            if (member is FieldInfo field)
            {
                return FieldUtility.GetValue<T>(field, obj)!;
            }
            else if (member is PropertyInfo property)
            {
                return PropertyUtility.GetValue<T>(property, obj);
            }
            else
            {
                throw new ArgumentException("Member must be a field or a property.");
            }
        }

        /// <summary>
        /// 获取字段或属性的值
        /// </summary>
        /// <typeparam name="TClass">拥有字段或属性的类型</typeparam>
        /// <typeparam name="TValue">获取的值将转换成的类型</typeparam>
        /// <param name="obj">目标对象</param>
        /// <param name="name">字段或属性名称</param>
        /// <param name="flags">搜索成员的方式</param>
        /// <returns>转化为 <typeparamref name="TValue"/> 类型的字段值或属性值。</returns>
        /// <exception cref="MissingMemberException">当无法在 <paramref name="obj"/> 中找到名为 <paramref name="name"/> 的字段或属性时发生。</exception>
        public static TValue GetValue<TClass, TValue>(TClass? obj, string name, BindingFlags flags = DefaultFlags)
        {
            var type = typeof(TClass);
            var members = type.GetMember(name, MemberTypes.Field | MemberTypes.Property, flags);

            for (int i = 0; i < members.Length; i++)
            {
                if (members[i] is FieldInfo field)
                {
                    return FieldUtility.GetValue<TValue>(field, obj)!;
                }
                else if (members[i] is PropertyInfo property)
                {
                    return PropertyUtility.GetValue<TValue>(property, obj);
                }
            }

            throw new MissingMemberException(type.FullName, name);
        }
    }
}
