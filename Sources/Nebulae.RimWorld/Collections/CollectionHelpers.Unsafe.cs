using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Nebulae.RimWorld.Collections
{
    public static partial class CollectionHelpers
    {
        /// <summary>
        /// 集合不安全操作的工具类
        /// </summary>
        public static class Unsafe
        {
            /// <summary>
            /// 获取数组中第一个索引的引用
            /// </summary>
            /// <typeparam name="T">元素类型</typeparam>
            /// <param name="array">目标数组</param>
            /// <returns>第一个索引的引用。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T Ref<T>(T[] array)
            {
                return ref MemoryMarshal.GetArrayDataReference(array);
            }

            /// <summary>
            /// 获取数组中指定索引的引用
            /// </summary>
            /// <typeparam name="T">元素类型</typeparam>
            /// <param name="array">目标数组</param>
            /// <param name="index">索引位置</param>
            /// <returns>指定索引的引用。</returns>

            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T Ref<T>(T[] array, int index)
            {
                return ref System.Runtime.CompilerServices.
                    Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(array), index);
            }

            /// <summary>
            /// 获取 <see cref="Span{T}"/> 第一个索引的引用
            /// </summary>
            /// <typeparam name="T">元素类型</typeparam>
            /// <param name="span">目标 <see cref="Span{T}"/></param>
            /// <returns>第一个索引的引用。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T Ref<T>(Span<T> span)
            {
                return ref MemoryMarshal.GetReference(span);
            }

            /// <summary>
            /// 获取 <see cref="Span{T}"/> 指定索引的引用
            /// </summary>
            /// <typeparam name="T">元素类型</typeparam>
            /// <param name="span">目标 <see cref="Span{T}"/></param>
            /// <param name="index">索引位置</param>
            /// <returns>指定索引的引用。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T Ref<T>(Span<T> span, int index)
            {
                return ref System.Runtime.CompilerServices.
                    Unsafe.Add(ref MemoryMarshal.GetReference(span), index);
            }

            /// <summary>
            /// 获取 <see cref="ReadOnlySpan{T}"/> 第一个索引的引用
            /// </summary>
            /// <typeparam name="T">元素类型</typeparam>
            /// <param name="span">目标 <see cref="ReadOnlySpan{T}"/></param>
            /// <returns>第一个索引的引用。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T Ref<T>(ReadOnlySpan<T> span)
            {
                return ref MemoryMarshal.GetReference(span);
            }

            /// <summary>
            /// 获取 <see cref="ReadOnlySpan{T}"/> 指定索引的引用
            /// </summary>
            /// <typeparam name="T">元素类型</typeparam>
            /// <param name="span">目标 <see cref="ReadOnlySpan{T}"/></param>
            /// <param name="index">索引位置</param>
            /// <returns>指定索引的引用。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static ref T Ref<T>(ReadOnlySpan<T> span, int index)
            {
                return ref System.Runtime.CompilerServices.
                    Unsafe.Add(ref MemoryMarshal.GetReference(span), index);
            }
        }
    }
}
