using System;
using System.Collections.Concurrent;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Nebulae.RimWorld.UI.Core.Events
{
    internal static class RoutedEventHandlerFactory
    {
        public static IRoutedEventHandler Convert(Delegate handler, Type argsType)
        {
            ArgumentNullException.ThrowIfNull(handler);
            ArgumentNullException.ThrowIfNull(argsType);

            var method = handler.Method;
            var parameters = method.GetParameters();

            if (parameters.Length != 2 || parameters[0].ParameterType != typeof(object) || parameters[1].ParameterType != argsType)
            {
                throw new ArgumentException($"Conversion requires a method with exactly two parameters ({typeof(object)} sender, {argsType} args). " +
                    $"The provided method is ({FormatParameters(parameters)}).");
            }

            if (method.IsStatic)
            {
                return StaticCreators.GetOrAdd(argsType, CreateStaticCreator).Invoke(method);
            }

            var target = handler.Target
                ?? throw new ArgumentException("An instance handler must be bound to a target.", nameof(handler));
            var ownerType = method.DeclaringType
                ?? throw new ArgumentException("An instance handler must have a declaring type.", nameof(handler));

            return InstanceCreators.GetOrAdd((ownerType, argsType), CreateInstanceCreator).Invoke(target, method);
        }


        //------------------------------------------------------
        //
        //  Private Static Methods
        //
        //------------------------------------------------------

        #region Private Static Methods

        private static string FormatParameters(ParameterInfo[] parameters) =>
            string.Join(", ", parameters.Select(static parameter => $"{parameter.ParameterType} {parameter.Name}"));

        private static Func<object, MethodInfo, IRoutedEventHandler> CreateInstanceCreator((Type OwnerType, Type ArgsType) key)
        {
            var handlerType = typeof(RoutedEventHandler<,>).MakeGenericType(key.OwnerType, key.ArgsType);
            const string methodName = nameof(RoutedEventHandler<,>.Create);
            var createMethod = handlerType.GetMethod(methodName, BindingFlags.NonPublic | BindingFlags.Static)
                ?? throw new MissingMethodException(handlerType.FullName, methodName);
            var target = Expression.Parameter(typeof(object), "target");
            var method = Expression.Parameter(typeof(MethodInfo), "method");
            var call = Expression.Call(createMethod, Expression.Convert(target, key.OwnerType), method);

            return Expression.Lambda<Func<object, MethodInfo, IRoutedEventHandler>>(call, target, method).Compile();
        }

        private static Func<MethodInfo, IRoutedEventHandler> CreateStaticCreator(Type argsType)
        {
            var handlerType = typeof(StaticRoutedEventHandler<>).MakeGenericType(argsType);
            var constructor = handlerType.GetConstructor(BindingFlags.NonPublic | BindingFlags.Instance, null, [typeof(MethodInfo)], null)
                ?? throw new MissingMethodException(handlerType.FullName, ".ctor");
            var method = Expression.Parameter(typeof(MethodInfo), "method");

            return Expression.Lambda<Func<MethodInfo, IRoutedEventHandler>>(Expression.New(constructor, method), method).Compile();
        }

        #endregion


        private static readonly ConcurrentDictionary<(Type OwnerType, Type ArgsType), Func<object, MethodInfo, IRoutedEventHandler>> InstanceCreators = new();
        private static readonly ConcurrentDictionary<Type, Func<MethodInfo, IRoutedEventHandler>> StaticCreators = new();
    }
}
