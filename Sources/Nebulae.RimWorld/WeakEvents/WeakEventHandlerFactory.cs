using System;
using System.Collections.Concurrent;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;

namespace Nebulae.RimWorld.WeakEvents
{
    /// <summary>
    /// 将委托转化为 <see cref="IWeakEventHandler{TSender, TArgs}"/> 的工厂类
    /// </summary>
    public static class WeakEventHandlerFactory
    {
        //------------------------------------------------------
        //
        //  Public Methods
        //
        //------------------------------------------------------

        #region Public Methods

        /// <summary>
        /// 将指定的事件处理程序转换为弱事件处理程序
        /// </summary>
        /// <typeparam name="TSender">处理器的 senderType 参数类型</typeparam>
        /// <typeparam name="TArgs">处理器的 argsType 参数类型</typeparam>
        /// <param name="handler">要转换的事件处理器</param>
        /// <returns>由 <paramref name="handler"/> 转换成的弱事件处理器。</returns>
        /// <remarks>事件处理器的参数必须设置为 (<typeparamref name="TSender"/> senderType, <typeparamref name="TArgs"/> argsType)。</remarks>
        public static IWeakEventHandler<TSender, TArgs> Convert<TSender, TArgs>(Action<TSender, TArgs> handler) where TArgs : EventArgs
        {
            ArgumentNullException.ThrowIfNull(handler);
            return Create<TSender, TArgs>(handler.Target, handler.Method);
        }

        /// <summary>
        /// 将指定的事件处理程序转换为弱事件处理程序
        /// </summary>
        /// <typeparam name="TSender">处理器的 senderType 参数类型</typeparam>
        /// <typeparam name="TArgs">处理器的 argsType 参数类型</typeparam>
        /// <param name="handler">要转换的事件处理器</param>
        /// <returns>由 <paramref name="handler"/> 转换成的弱事件处理器。</returns>
        /// <remarks>事件处理器的参数必须设置为 (<typeparamref name="TSender"/> senderType, <typeparamref name="TArgs"/> argsType)。</remarks>
        public static IWeakEventHandler<TSender, TArgs> Convert<TSender, TArgs>(Delegate handler) where TArgs : EventArgs
        {
            ArgumentNullException.ThrowIfNull(handler);
            var method = handler.Method;

            VerifyParameters(method, typeof(TSender), typeof(TArgs));
            return Create<TSender, TArgs>(handler.Target, method);
        }

        /// <summary>
        /// 将指定的事件处理程序转换为弱事件处理程序
        /// </summary>
        /// <typeparam name="TSender">处理器的 senderType 参数类型</typeparam>
        /// <typeparam name="TArgs">处理器的 argsType 参数类型</typeparam>
        /// <param name="handler">要转换的事件处理器</param>
        /// <returns>由 <paramref name="handler"/> 转换成的弱事件处理器。</returns>
        /// <remarks>该方法不对事件处理器的参数做任何检查，必须将处理器的参数设置为 (<typeparamref name="TSender"/> senderType, <typeparamref name="TArgs"/> argsType)。</remarks>
        public static IWeakEventHandler<TSender, TArgs> ConvertUnsafe<TSender, TArgs>(Delegate handler) where TArgs : EventArgs
        {
            ArgumentNullException.ThrowIfNull(handler);
            return Create<TSender, TArgs>(handler.Target, handler.Method);
        }

        #endregion


        //------------------------------------------------------
        //
        //  Private Static Methods
        //
        //------------------------------------------------------

        #region Private Static Methods

        private static string ConvertParamaters(ParameterInfo[] parameters)
        {
            if (parameters.Length > 0)
            {
                var stringBuilder = new StringBuilder();

                stringBuilder.Append(parameters[0].ParameterType.FullName);
                stringBuilder.Append(' ');
                stringBuilder.Append(parameters[0].Name);

                for (int i = 1; i < parameters.Length; i++)
                {
                    stringBuilder.Append(',');
                    stringBuilder.Append(parameters[i].ParameterType.FullName);
                    stringBuilder.Append(' ');
                    stringBuilder.Append(parameters[i].Name);
                }

                return stringBuilder.ToString();
            }
            else
            {
                return string.Empty;
            }
        }

        private static IWeakEventHandler<TSender, TArgs> Create<TSender, TArgs>(object? owner, MethodInfo method) where TArgs : EventArgs
        {
            if (owner is null)
            {
                return new StaticEventHandler<TSender, TArgs>(method);
            }

            var ownerType = method.DeclaringType ?? throw new ArgumentException("An instance handler must have a declaring type.", nameof(method));
            return (IWeakEventHandler<TSender, TArgs>)WeakEventHandlerCreators
                .GetOrAdd(new Key(ownerType, typeof(TSender), typeof(TArgs)), CreateCreator)
                .Invoke(owner, method);
        }

        private static Func<object, MethodInfo, object> CreateCreator(Key key)
        {
            var handlerType = typeof(WeakEventHandler<,,>).MakeGenericType(key.OwnerType, key.SenderType, key.ArgsType);
            const string methodName = nameof(WeakEventHandler<,,>.Create);
            var createMethod = handlerType.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingMethodException(handlerType.FullName, methodName);
            var targetExp = Expression.Parameter(typeof(object), "target");
            var methodExp = Expression.Parameter(typeof(MethodInfo), "method");

            return Expression.Lambda<Func<object, MethodInfo, object>>(
                Expression.Call(
                    createMethod,
                    Expression.Convert(targetExp, key.OwnerType),
                    methodExp
                ),
                targetExp,
                methodExp).Compile();
        }

        private static void VerifyParameters(MethodInfo method, Type senderType, Type argsType)
        {
            var methodParamaters = method.GetParameters();

            if (methodParamaters.Length != 2 || methodParamaters[0].ParameterType != senderType || methodParamaters[1].ParameterType != argsType)
            {
                throw new ArgumentException($"Conversion requires a method with exactly two parameters ({senderType} sender, {argsType} args). " +
                    $"The provided method is ({ConvertParamaters(methodParamaters)}).");
            }
        }

        #endregion


        private static readonly ConcurrentDictionary<Key, Func<object, MethodInfo, object>> WeakEventHandlerCreators = new();


        private readonly struct Key(Type ownerType, Type senderType, Type argsType) : IEquatable<Key>
        {
            //------------------------------------------------------
            //
            //  Public Fields
            //
            //------------------------------------------------------

            #region Public Fields

            public readonly Type OwnerType = ownerType;
            public readonly Type SenderType = senderType;
            public readonly Type ArgsType = argsType;

            #endregion


            //------------------------------------------------------
            //
            //  Public Methods
            //
            //------------------------------------------------------

            #region Public Methods

            public override bool Equals(object? obj)
            {
                if (obj is Key other)
                {
                    return OwnerType == other.OwnerType
                        && SenderType == other.SenderType
                        && ArgsType == other.ArgsType;
                }

                return false;
            }

            public bool Equals(Key other)
            {
                return OwnerType == other.OwnerType
                    && SenderType == other.SenderType
                    && ArgsType == other.ArgsType;
            }

            public override int GetHashCode() => _hashCode;

            #endregion


            private readonly int _hashCode = ownerType.GetHashCode() ^ senderType.GetHashCode() ^ argsType.GetHashCode();
        }
    }
}
