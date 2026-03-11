using Nebulae.RimWorld.Diagnostics;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace Nebulae.RimWorld.Collections
{
    /// <summary>
    /// 提供集合操作的工具类
    /// </summary>
    public static partial class CollectionHelpers
    {
        //------------------------------------------------------
        //
        //  Public Constants
        //
        //------------------------------------------------------

        #region Public Constants

        /// <summary>
        /// 黄金比例的近似值
        /// </summary>
        public const float GoldenRatio = 1.6180340f;

        /// <summary>
        /// <see cref="Array"/> 的最大长度
        /// </summary>
        public const int MaxSize = 0x_7FFF_FFC7;

        #endregion


        /// <summary>
        /// 交换两个元素的值
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="left">要进行交换的第一个元素</param>
        /// <param name="right">要进行交换的第二个元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static void Swap<T>(ref T left, ref T right) where T : allows ref struct
        {
#pragma warning disable IDE0180
            T temp = left;

            left = right;
            right = temp;
#pragma warning restore IDE0180
        }

        /// <summary>
        /// 以一定的算法增长数组的尺寸
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="array">要增长的数组</param>
        public static void Grow<T>(ref T[] array)
        {
            if (!TryGrow(array.Length, out int newSize))
            {
                Exceptions.ThrowArrayCapacityReachAbility(MaxSize);
            }

            Array.Resize(ref array, newSize);
        }

        /// <summary>
        /// 以一定的算法增长数组的尺寸
        /// </summary>
        /// <typeparam name="T">元素类型</typeparam>
        /// <param name="array">要增长的数组</param>
        /// <param name="minSize">增长后的最小尺寸</param>
        public static void Grow<T>(ref T[] array, uint minSize)
        {
            if (!TryGrow(array.Length, minSize, out int newSize))
            {
                Exceptions.ThrowArrayCapacityReachAbility(MaxSize);
            }

            Array.Resize(ref array, newSize);
        }

        /// <summary>
        /// 以一定的算法增长数组的尺寸
        /// </summary>
        /// <param name="capacity">要增长的数组尺寸</param>
        public static int Grow(int capacity)
        {
            if (!TryGrow(capacity, out int newSize))
            {
                Exceptions.ThrowArrayCapacityReachAbility(MaxSize);
            }

            return newSize;
        }

        /// <summary>
        /// 以一定的算法增长数组的尺寸
        /// </summary>
        /// <param name="capacity">要增长的数组尺寸</param>
        /// <param name="minSize">增长后的最小尺寸</param>
        /// <returns>按算法增长后的数组尺寸。</returns>
        public static int Grow(int capacity, uint minSize)
        {
            if (!TryGrow(capacity, minSize, out int newSize))
            {
                Exceptions.ThrowArrayCapacityReachAbility(MaxSize);
            }

            return newSize;
        }

        /// <summary>
        /// 尝试以一定的算法增长数组的尺寸
        /// </summary>
        /// <param name="size">要增长的尺寸</param>
        /// <param name="newSize">新的尺寸</param>
        /// <returns>若 <paramref name="newSize"/> 大于 <paramref name="size"/>，返回 <see langword="true"/>；反之则返回 <see langword="false"/>。</returns>
        /// <remarks>若 <paramref name="size"/> 为负数，将返回 <see langword="false"/>。</remarks>
        public static bool TryGrow(int size, out int newSize)
        {
            if ((uint)size >= MaxSize)
            {
                newSize = MaxSize;
                return false;
            }

            long grown = size < 4
                ? (size << 1) | 0b_01
                : (long)MathF.Ceiling(size * GoldenRatio);
            newSize = (int)Math.Min(grown, MaxSize);

            return true;
        }

        /// <summary>
        /// 尝试以一定的算法增长数组的尺寸
        /// </summary>
        /// <param name="size">要增长的尺寸</param>
        /// <param name="minSize">增长后的最小尺寸</param>
        /// <param name="newSize">新的尺寸</param>
        /// <returns>若 <paramref name="newSize"/> 大于 <paramref name="size"/>，返回 <see langword="true"/>；反之则返回 <see langword="false"/>。</returns>
        /// <remarks>
        /// <para>若 <paramref name="size"/> 为负数，将返回 <see langword="false"/>。</para>
        /// <para>若 <paramref name="minSize"/> 大于 <see cref="MaxSize"/>，将返回 <see langword="false"/>。</para>
        /// </remarks>
        public static bool TryGrow(int size, uint minSize, out int newSize)
        {
            if ((uint)size >= MaxSize)
            {
                newSize = MaxSize;
                return false;
            }

            if (minSize > MaxSize)
            {
                newSize = default;
                return false;
            }

            long grown = size < 4
                ? (size << 1) | 0b_01
                : (long)MathF.Ceiling(size * GoldenRatio);
            newSize = (int)Math.Clamp(grown, minSize, MaxSize);

            return true;
        }


        /// <summary>
        /// 集合调试视图
        /// </summary>
        /// <typeparam name="T">集合元素类型</typeparam>
        /// <param name="collection">目标集合</param>
        public sealed class DebugView<T>(IEnumerable<T> collection)
        {
#pragma warning disable IDE0305
            /// <summary>
            /// 获取包含集合中元素的数组
            /// </summary>
            [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
            public T[] Items => collection.ToArray();
#pragma warning restore IDE0305
        }
    }
}
