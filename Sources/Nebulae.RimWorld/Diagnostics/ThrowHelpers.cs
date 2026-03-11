using System;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;

namespace Nebulae.RimWorld.Diagnostics
{
    /// <summary>
    /// 异常抛出的工具类
    /// </summary>
    public static class ThrowHelpers
    {
        /// <summary>
        /// 当参数为 <see langword="null"/> 时抛出异常
        /// </summary>
        /// <typeparam name="T">参数类型</typeparam>
        /// <param name="argument">要检查的参数</param>
        /// <param name="paramName">参数名称</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
        public static void ThrowIfArgumentNull<T>([NotNull] T? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument is null)
            {
                throw Create(paramName);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            static ArgumentNullException Create(string? paramName)
            {
                return new ArgumentNullException(paramName,
                    "Argument cannot be null.");
            }
        }

        /// <summary>
        /// 当参数为 <see langword="null"/> 或 <see cref="string.Empty"/> 时抛出异常
        /// </summary>
        /// <param name="argument">要检查的参数</param>
        /// <param name="paramName">参数名称</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
        public static void ThrowIfArgumentNullOrEmpty([NotNull] string? argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument is null || argument.Length is 0)
            {
                throw Create(paramName);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            static ArgumentException Create(string? paramName)
            {
                return new ArgumentException(
                    "Argument cannot be null or empty.", paramName);
            }
        }

        /// <summary>
        /// 当参数为负数时抛出异常
        /// </summary>
        /// <param name="argument">要检查的参数</param>
        /// <param name="paramName">参数名称</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
        public static void ThrowIfArgumentNegative(int argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument < 0)
            {
                throw Create(paramName, argument);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            static ArgumentOutOfRangeException Create(string? paramName, int argument)
            {
                return new ArgumentOutOfRangeException(paramName,
                    $"Argument cannot be a negative number, but the given value was '{argument}'.");
            }
        }

        /// <summary>
        /// 当参数不为正数时抛出异常
        /// </summary>
        /// <param name="argument">要检查的参数</param>
        /// <param name="paramName">参数名称</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
        public static void ThrowIfArgumentNotPositive(int argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument < 1)
            {
                throw Create(paramName, argument);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            static ArgumentOutOfRangeException Create(string? paramName, int argument)
            {
                return new ArgumentOutOfRangeException(paramName,
                    $"Argument must be a positive number, but the given value was '{argument}'.");
            }
        }

        /// <summary>
        /// 当参数不为正数时抛出异常
        /// </summary>
        /// <param name="argument">要检查的参数</param>
        /// <param name="paramName">参数名称</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)] // Hide this helper from formatted stack traces.
        public static void ThrowIfArgumentNotPositive(uint argument, [CallerArgumentExpression(nameof(argument))] string? paramName = null)
        {
            if (argument is 0)
            {
                throw Create(paramName, argument);
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            static ArgumentOutOfRangeException Create(string? paramName, uint argument)
            {
                return new ArgumentOutOfRangeException(paramName,
                    $"Argument must be a positive number, but the given value was '{argument}'.");
            }
        }
    }
}
