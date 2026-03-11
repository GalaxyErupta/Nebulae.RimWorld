using Nebulae.RimWorld.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nebulae.RimWorld.Collections
{
    /// <summary>
    /// 数组列表存储
    /// </summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <remarks>
    /// 名称以 <c>Raw</c> 开头的方法通过 <see cref="Debug.Assert(bool, string)"/> 检查前置条件，
    /// 未定义 <c>DEBUG</c> 时省略这些检查。
    /// 部分操作使用 <see cref="Unsafe"/> 以减少边界检查。
    /// 调用方必须保证所有前置条件成立，否则可能导致未定义行为。
    /// </remarks>
    [DebuggerDisplay($"Count = {{{nameof(count)}}}")]
    [DebuggerTypeProxy(typeof(CollectionHelpers.DebugView<>))]
    public abstract class ArrayStorageBase<T> : IEnumerable<T>
    {
        //------------------------------------------------------
        //
        //  Protected Fields
        //
        //------------------------------------------------------

        #region Protected Fields

        /// <summary>
        /// 列表元素数量
        /// </summary>
        protected int count;

        /// <summary>
        /// 列表元素数组
        /// </summary>
        protected T[] items;

        #endregion


        //------------------------------------------------------
        //
        //  Public Properties
        //
        //------------------------------------------------------

        #region Public Properties

        /// <summary>
        /// 获取该列表中包含元素的数量
        /// </summary>
        public int Count
        {
            get => count;
        }

        /// <summary>
        /// 获取一个值，该值指示此列表是否为空
        /// </summary>
        public bool IsEmpty
        {
            get => count is 0;
        }

        #endregion


        //------------------------------------------------------
        //
        //  Constructors
        //
        //------------------------------------------------------

        #region Constructors

        /// <summary>
        /// 初始化 <see cref="ArrayStorageBase{T}"/> 的新实例
        /// </summary>
        protected ArrayStorageBase()
        {
            items = [];
        }

        /// <summary>
        /// 初始化 <see cref="ArrayStorageBase{T}"/> 的新实例
        /// </summary>
        /// <param name="capacity">列表的初始容量</param>
        protected ArrayStorageBase(uint capacity)
        {
            items = capacity is 0 ? [] : new T[capacity];
        }

        #endregion


        //------------------------------------------------------
        //
        //  Public Methods
        //
        //------------------------------------------------------

        #region Public Methods

        /// <summary>
        /// 复制列表内的元素到目标数组
        /// </summary>
        /// <param name="array">接收列表内元素的数组</param>
        public void CopyTo(T[] array)
        {
            ThrowHelpers.ThrowIfArgumentNull(array);
            Array.Copy(items, 0, array, 0, count);
        }

        /// <summary>
        /// 从目标数组的指定索引处开始，复制列表内的元素
        /// </summary>
        /// <param name="array">接收列表内元素的数组</param>
        /// <param name="arrayIndex">开始复制的索引</param>
        public void CopyTo(T[] array, int arrayIndex)
        {
            ThrowHelpers.ThrowIfArgumentNull(array);
            ThrowHelpers.ThrowIfArgumentNegative(arrayIndex);
            Array.Copy(items, 0, array, arrayIndex, count);
        }

        /// <summary>
        /// 从目标数组的指定索引处开始，复制列表内指定索引处开始的元素
        /// </summary>
        /// <param name="index">列表中开始复制的索引</param>
        /// <param name="array">接收列表内元素的数组</param>
        /// <param name="arrayIndex">开始复制的索引</param>
        /// <param name="count">要复制的元素数量</param>
        public void CopyTo(int index, T[] array, int arrayIndex, int count)
        {
            ThrowHelpers.ThrowIfArgumentNull(array);
            ThrowHelpers.ThrowIfArgumentNegative(count);
            ThrowHelpers.ThrowIfArgumentNegative(arrayIndex);
            int size = this.count;

            CollectionHelpers.Exceptions.ThrowIfCollectionElementNotEnough(size, count);
            CollectionHelpers.Exceptions.ThrowIfCollectionElementNotEnough(size, index, count);
            Array.Copy(items, index, array, arrayIndex, count);
        }

        /// <summary>
        /// 获取循环访问集合的枚举器
        /// </summary>
        /// <returns>可用于循环访问集合的枚举器。</returns>
        public Enumerator GetEnumerator()
        {
            return new Enumerator(this);
        }

        /// <summary>
        /// 将列表的元素复制到新数组中
        /// </summary>
        /// <returns>一个包含列表中所有元素的数组。</returns>
        public T[] ToArray()
        {
            return new Span<T>(items, 0, count).ToArray();
        }

        /// <summary>
        /// 将列表中指定索引处开始的元素复制到新数组中
        /// </summary>
        /// <param name="index">列表中开始复制的索引</param>
        /// <param name="count">要复制的元素数量</param>
        /// <returns>一个包含指定范围内元素的数组。</returns>
        public T[] ToArray(int index, int count)
        {
            ThrowHelpers.ThrowIfArgumentNegative(index);
            ThrowHelpers.ThrowIfArgumentNegative(count);
            int size = this.count;

            CollectionHelpers.Exceptions.ThrowIfCollectionElementNotEnough(size, count);
            CollectionHelpers.Exceptions.ThrowIfCollectionElementNotEnough(size, index, count);
            return new Span<T>(items, index, count).ToArray();
        }

        #endregion


        //------------------------------------------------------
        //
        //  IEnumerable
        //
        //------------------------------------------------------

        #region IEnumerable

        IEnumerator<T> IEnumerable<T>.GetEnumerator() => new Enumerator(this);

        IEnumerator IEnumerable.GetEnumerator() => new Enumerator(this);

        #endregion


        //------------------------------------------------------
        //
        //  Protected Methods
        //
        //------------------------------------------------------

        #region Protected Methods

        /// <summary>
        /// 将元素添加到列表的尾部
        /// </summary>
        /// <param name="item">要添加的元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAdd(T item)
        {
            T[] items = this.items;
            int count = this.count;

            if ((uint)count < (uint)items.Length)
            {
                CollectionHelpers.Unsafe.Ref(items, count) = item;
                this.count = count + 1;
            }
            else
            {
                AddWithGrow(item);
            }
        }

        /// <summary>
        /// 在指定索引处插入元素
        /// </summary>
        /// <param name="index">插入位置，允许等于 <see cref="Count"/></param>
        /// <param name="item">要插入的元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawInsert(int index, T item)
        {
            Debug.Assert(index >= 0 && index <= this.count,
                $"Parameter '{nameof(index)}' must specify a valid insertion position.");

            T[] items = this.items;
            int count = this.count;

            if (count < items.Length)
            {
                if (index < count)
                {
                    Array.Copy(items, index, items, index + 1, count - index);
                }

                CollectionHelpers.Unsafe.Ref(items, index) = item;
                this.count = count + 1;
            }
            else
            {
                InsertWithGrow(index, item);
            }
        }

        /// <summary>
        /// 将指定索引处的元素移动到目标位置
        /// </summary>
        /// <param name="sourceIndex">要移动的元素索引</param>
        /// <param name="destinationIndex">移动后元素所在的索引</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawMove(int sourceIndex, int destinationIndex)
        {
            Debug.Assert(sourceIndex >= 0 && sourceIndex < count,
                $"Parameter '{nameof(sourceIndex)}' must identify an existing element in this list.");
            Debug.Assert(destinationIndex >= 0 && destinationIndex < count,
                $"Parameter '{nameof(destinationIndex)}' must specify a position within this list after the move.");

            if (sourceIndex == destinationIndex)
            {
                return;
            }

            T[] items = this.items;
            ref T first = ref CollectionHelpers.Unsafe.Ref(items);

            T item = Unsafe.Add(ref first, sourceIndex);

            if (sourceIndex < destinationIndex)
            {
                Array.Copy(items, sourceIndex + 1, items, sourceIndex, destinationIndex - sourceIndex);
            }
            else
            {
                Array.Copy(items, destinationIndex, items, destinationIndex + 1, sourceIndex - destinationIndex);
            }

            Unsafe.Add(ref first, destinationIndex) = item;
        }

        /// <summary>
        /// 清空列表中的元素
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawClear()
        {
            int count = this.count;

            if (count is 0)
            {
                return;
            }

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            {
                Array.Clear(items, 0, count);
            }

            this.count = 0;
        }

        /// <summary>
        /// 移除列表指定索引处的元素
        /// </summary>
        /// <param name="index">目标索引</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawRemoveAt(int index)
        {
            Debug.Assert(index >= 0 && index < this.count,
                $"Parameter '{nameof(index)}' must identify an existing element in this list.");

            T[] items = this.items;
            int count = this.count - 1;

            if (index < count)
            {
                Array.Copy(items, index + 1, items, index, count - index);
            }

            if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
            {
                CollectionHelpers.Unsafe.Ref(items, count) = default!;
            }

            this.count = count;
        }

        #endregion


        //------------------------------------------------------
        //
        //  Private Methods
        //
        //------------------------------------------------------

        #region Private Methods

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void AddWithGrow(T item)
        {
            T[] items = this.items;
            int count = this.count;

            CollectionHelpers.Grow(ref items);
            CollectionHelpers.Unsafe.Ref(items, count) = item;

            this.items = items;
            this.count = count + 1;
        }

        private void InsertWithGrow(int index, T item)
        {
            T[] items = this.items;
            int count = this.count;

            var @new = new T[CollectionHelpers.Grow(count)];

            if (index is not 0)
            {
                Array.Copy(items, 0, @new, 0, index);
            }

            if (index < count)
            {
                Array.Copy(items, index, @new, index + 1, count - index);
            }

            CollectionHelpers.Unsafe.Ref(@new, index) = item;

            this.items = @new;
            this.count = count + 1;
        }

        #endregion


        /// <summary>
        /// <see cref="ArrayStorageBase{T}"/> 子类的枚举器
        /// </summary>
        public struct Enumerator : IEnumerator<T>
        {
            /// <summary>
            /// 获取枚举器当前指向的元素
            /// </summary>
            public readonly T Current => _currentValue!;


            internal Enumerator(ArrayStorageBase<T> list)
            {
                _list = list;
            }


            //------------------------------------------------------
            //
            //  Public Methods
            //
            //------------------------------------------------------

            #region Public Methods

            /// <summary>
            /// 释放枚举器占用的非托管资源
            /// </summary>
            public readonly void Dispose() { }

            /// <summary>
            /// 令枚举器指向下一个元素
            /// </summary>
            /// <returns>若枚举器成功指向下一个元素，返回 <see langword="true"/>；若将要指向集合末尾，返回 <see langword="false"/>。</returns>
            public bool MoveNext()
            {
                ArrayStorageBase<T> list = _list;
                int index = _currentIndex;

                if (index < list.count)
                {
                    _currentValue = CollectionHelpers.Unsafe.Ref(list.items, index);
                    _currentIndex = index + 1;
                    return true;
                }

                _currentValue = default;
                return false;
            }

            /// <summary>
            /// 重置枚举器到初始位置
            /// </summary>
            public void Reset()
            {
                _currentIndex = 0;
                _currentValue = default;
            }

            #endregion


            readonly object? IEnumerator.Current => _currentValue;


            #region Private Fields

            private int _currentIndex;
            private T? _currentValue;

            private readonly ArrayStorageBase<T> _list;

            #endregion
        }
    }
}
