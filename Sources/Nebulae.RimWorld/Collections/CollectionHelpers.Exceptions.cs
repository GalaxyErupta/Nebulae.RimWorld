using Nebulae.RimWorld.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Text;

namespace Nebulae.RimWorld.Collections
{
    public static partial class CollectionHelpers
    {
        /// <summary>
        /// 提供集合相关的异常抛出方法
        /// </summary>
        public static class Exceptions
        {
            /// <summary>
            /// 抛出数组容量达到最大值时的异常
            /// </summary>
            /// <param name="maxSize">最大尺寸</param>
            [DoesNotReturn]
            [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
            public static void ThrowArrayCapacityReachAbility(int maxSize)
            {
                throw Create(maxSize);

                [MethodImpl(MethodImplOptions.NoInlining)]
                static InvalidOperationException Create(int maxSize)
                {
                    return new InvalidOperationException(
                        $"Capacity of array has reached its maximum limit of '{maxSize}'.");
                }
            }

            /// <summary>
            /// 抛出对空集合执行操作时的异常
            /// </summary>
            /// <typeparam name="T">集合类型</typeparam>
            /// <param name="operation">操作名称</param>
            [DoesNotReturn]
            [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
            public static void ThrowOperateEmptyCollection<T>([CallerMemberName] string operation = "<unknown>")
            {
                throw Create(operation);

                [MethodImpl(MethodImplOptions.NoInlining)]
                static InvalidOperationException Create(string operation)
                {
                    return new InvalidOperationException(
                        $"Cannot perform '{operation}' on an empty collection of type '{typeof(T).AsLog()}'.");
                }
            }

            /// <summary>
            /// 当数组索引大于数组长度时抛出异常
            /// </summary>
            /// <param name="arrayIndex">数组索引</param>
            /// <param name="arrayLength">数组长度</param>
            /// <param name="paramName">参数名称</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
            public static void ThrowIfArrayNotLongEnough(int arrayIndex, int arrayLength, [CallerArgumentExpression(nameof(arrayIndex))] string? paramName = null)
            {
                if (arrayIndex > arrayLength)
                {
                    throw Create(arrayIndex, arrayLength, paramName);
                }

                [MethodImpl(MethodImplOptions.NoInlining)]
                static ArgumentException Create(int arrayIndex, int arrayLength, string? paramName)
                {
                    return new ArgumentException(
                        $"Destination array is not long enough. " +
                        $"The array's length is '{arrayLength}' " +
                        $"while the destination index is '{arrayIndex}'.", paramName);
                }
            }

            /// <summary>
            /// 当数组在索引后的可用长度不足时抛出异常
            /// </summary>
            /// <param name="arrayIndex">数组索引</param>
            /// <param name="arrayLength">数组长度</param>
            /// <param name="requiredLength">所需长度</param>
            /// <param name="paramName">参数名称</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
            public static void ThrowIfArrayNotLongEnough(int arrayIndex, int arrayLength, int requiredLength, [CallerArgumentExpression(nameof(arrayIndex))] string? paramName = null)
            {
                if (arrayIndex + requiredLength > arrayLength)
                {
                    throw Create(arrayIndex, arrayLength, requiredLength, paramName);
                }

                [MethodImpl(MethodImplOptions.NoInlining)]
                static ArgumentException Create(int arrayIndex, int arrayLength, int requiredLength, string? paramName)
                {
                    return new ArgumentException(
                        $"Destination array is not long enough. " +
                        $"The array's length is '{arrayLength}' " +
                        $"while the required length is '{arrayIndex + requiredLength}' " +
                        $"with the specified index '{arrayIndex}'.", paramName);
                }
            }

            /// <summary>
            /// 当集合中的元素数量不足时抛出异常
            /// </summary>
            /// <param name="collectionCount">集合中的元素数量</param>
            /// <param name="requiredCount">所需元素数量</param>
            /// <param name="paramName">参数名称</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
            public static void ThrowIfCollectionElementNotEnough(int collectionCount, int requiredCount, [CallerArgumentExpression(nameof(requiredCount))] string? paramName = null)
            {
                if (collectionCount < requiredCount)
                {
                    throw Create(collectionCount, requiredCount, paramName);
                }

                [MethodImpl(MethodImplOptions.NoInlining)]
                static ArgumentException Create(int collectionCount, int requiredCount, string? paramName)
                {
                    return new ArgumentException(
                        $"Collection does not contain enough elements. " +
                        $"The collection contains '{collectionCount}' elements " +
                        $"while the required count is '{requiredCount}'.", paramName);
                }
            }

            /// <summary>
            /// 当集合中从指定索引开始的元素数量不足时抛出异常
            /// </summary>
            /// <param name="collectionCount">集合中的元素数量</param>
            /// <param name="index">起始索引</param>
            /// <param name="requiredCount">所需元素数量</param>
            /// <param name="paramName">参数名称</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
            public static void ThrowIfCollectionElementNotEnough(int collectionCount, int index, int requiredCount, [CallerArgumentExpression(nameof(index))] string? paramName = null)
            {
                if (collectionCount - index < requiredCount)
                {
                    throw Create(collectionCount, index, requiredCount, paramName);
                }

                [MethodImpl(MethodImplOptions.NoInlining)]
                static ArgumentException Create(int collectionCount, int index, int requiredCount, string? paramName)
                {
                    return new ArgumentException(
                        $"Collection does not contain enough elements from the specified index. " +
                        $"The collection contains '{collectionCount}' elements " +
                        $"while the required count is '{requiredCount}' " +
                        $"with the specified index '{index}'.", paramName);
                }
            }
        }
    }
}
