using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq.Expressions;
using System.Reflection;

namespace Nebulae.RimWorld.UI.Core.Data.Bindings
{
    /// <summary>
    /// 被绑定成员的信息
    /// </summary>
    /// <remarks>保留对拥有指定成员的对象的强引用。</remarks>
    public readonly struct BindingMember
    {
        //------------------------------------------------------
        //
        //  Public Fields
        //
        //------------------------------------------------------

        #region Public Fields

        /// <summary>
        /// 是否可获取成员的值
        /// </summary>
        public readonly bool IsReadable;

        /// <summary>
        /// 是否为静态成员
        /// </summary>
        public readonly bool IsStatic;

        /// <summary>
        /// 是否可设置成员的值
        /// </summary>
        public readonly bool IsWritable;

        /// <summary>
        /// 成员名称
        /// </summary>
        public readonly string Name;

        /// <summary>
        /// 成员所属的对象
        /// </summary>
        public readonly object? Target;

        /// <summary>
        /// 成员类型
        /// </summary>
        public readonly Type Type;

        #endregion


        /// <summary>
        /// 获取或设置成员的值
        /// </summary>
        public object? Value
        {
            get => (MemberGetter ?? throw new InvalidOperationException($"Member '{Name}' is not readable."))();
            set => (MemberSetter ?? throw new InvalidOperationException($"Member '{Name}' is not writable."))(value);
        }


        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------

        #region Constructors

        /// <summary>
        /// 初始化 <see cref="BindingMember"/> 的新实例
        /// </summary>
        /// <param name="target">绑定的对象</param>
        /// <param name="member">绑定的成员，可以为 <see cref="FieldInfo"/> 或 <see cref="PropertyInfo"/></param>
        public BindingMember(object target, MemberInfo member) : this()
        {
            ArgumentNullException.ThrowIfNull(member.DeclaringType);
            Type declaringType = member.DeclaringType;

            Name = member.Name;

            if (member is PropertyInfo property)
            {
                Type = property.PropertyType;
                IsReadable = property.CanRead;

                ArgumentNullException.ThrowIfNull(property.GetMethod);

                IsStatic = property.GetMethod.IsStatic;
                var setter = property.SetMethod;
                IsWritable = setter is not null;

                if (IsReadable)
                {
                    if (Type.IsClass)
                    {
                        MemberGetter = IsStatic
                            ? property.GetMethod.CreateDelegate<Func<object?>>()
                            : property.GetMethod.CreateDelegate<Func<object?>>(target);
                    }
                    else
                    {
                        MemberGetter = Expression.Lambda<Func<object?>>(
                            Expression.Convert(
                                Expression.Property(
                                    IsStatic ? null : Expression.Constant(target, declaringType),
                                    property),
                                typeof(object))).Compile();
                    }
                }

                if (setter is not null)
                {
                    if (Type != typeof(object))
                    {
                        MemberSetter = Expression.Lambda<Action<object?>>(
                            Expression.Assign(
                                Expression.Property(
                                    IsStatic ? null : Expression.Constant(target, declaringType),
                                    property),
                                Expression.Convert(ValueArgExp, Type)),
                            ValueArgExp).Compile();
                    }
                    else
                    {
                        MemberSetter = IsStatic
                            ? setter.CreateDelegate<Action<object?>>()
                            : setter.CreateDelegate<Action<object?>>(target);
                    }
                }
            }
            else if (member is FieldInfo field)
            {
                Type = field.FieldType;
                IsReadable = true;
                IsStatic = field.IsStatic;
                IsWritable = !field.IsInitOnly;

                if (Type.IsClass)
                {
                    MemberGetter = Expression.Lambda<Func<object?>>(
                        Expression.Field(
                            IsStatic ? null : Expression.Constant(target, declaringType),
                            field)).Compile();
                }
                else
                {
                    MemberGetter = Expression.Lambda<Func<object?>>(
                        Expression.Convert(
                            Expression.Field(
                                IsStatic ? null : Expression.Constant(target, declaringType),
                                field),
                            typeof(object))).Compile();
                }

                if (IsWritable)
                {
                    if (Type != typeof(object))
                    {
                        MemberSetter = Expression.Lambda<Action<object?>>(
                            Expression.Assign(
                                Expression.Field(
                                    IsStatic ? null : Expression.Constant(target, declaringType),
                                    field),
                                Expression.Convert(ValueArgExp, Type)),
                            ValueArgExp).Compile();
                    }
                    else
                    {
                        MemberSetter = Expression.Lambda<Action<object?>>(
                            Expression.Assign(
                                Expression.Field(
                                    IsStatic ? null : Expression.Constant(target, declaringType),
                                    field),
                                ValueArgExp),
                            ValueArgExp).Compile();
                    }
                }
            }
            else
            {
                throw new InvalidOperationException($"{typeof(BindingMember)} can only support fields and properties.");
            }

            Target = IsStatic ? null : target;
        }

        /// <summary>
        /// 初始化 <see cref="BindingMember"/> 的新实例
        /// </summary>
        /// <param name="target">绑定的对象</param>
        /// <param name="property">绑定的成员</param>
        public BindingMember(DependencyObject target, DependencyProperty property) : this()
        {
            IsReadable = true;
            IsStatic = false;
            IsWritable = true;

            Name = property.Name;
            Type = property.ValueType;

            MemberGetter = () => target.GetValue(property);
            MemberSetter = (value) => target.SetValueByBinding(property, value);

            Target = target;
        }

        #endregion


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------

        #region Private Fields

        private static readonly ParameterExpression ValueArgExp = Expression.Parameter(typeof(object), "value");


        [AllowNull]
        private readonly Func<object?>? MemberGetter;

        [AllowNull]
        private readonly Action<object?>? MemberSetter;

        #endregion
    }
}
