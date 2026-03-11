using Nebulae.RimWorld.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace Nebulae.RimWorld.Collections
{
    public partial struct Collector<T>
    {
        /// <summary>
        /// <see cref="Collector{T}"/> 的引用类型版本
        /// </summary>
        /// <remarks>
        /// <para>
        /// 直接修改集合状态时，调用方须自行保证操作的正确性，否则会导致未定义行为。
        /// </para>
        /// <para>
        /// 不包含并发访问检查，调用方须自行保证线程安全。
        /// </para>
        /// </remarks>
        [CollectionBuilder(typeof(CollectionHelpers.CollectorBuilder.Box), nameof(CollectionHelpers.CollectorBuilder.Box.Create))]
        [DebuggerDisplay($"Count = {{{nameof(Count)}}}")]
        [DebuggerTypeProxy(typeof(CollectionHelpers.DebugView<>))]
        public sealed class Box : IEnumerable<T>
        {
            //------------------------------------------------------
            //
            //  Public Properties
            //
            //------------------------------------------------------

            #region Public Properties

            /// <summary>
            /// 获取集合的容量
            /// </summary>
            public int Capacity => Items.Length;

            /// <summary>
            /// 获取或设置集合元素的数量
            /// </summary>
            public int Count { get; set; }

            /// <summary>
            /// 获取一个值，该值指示此集合是否为空
            /// </summary>
            public bool IsEmpty => Count is 0;

            /// <summary>
            /// 获取或设置集合使用的数组
            /// </summary>
            public T[] Items { get; set; }

            /// <summary>
            /// 获取集合中第一个元素的引用
            /// </summary>
            /// <remarks>调用方须保证集合不为空，否则会导致未定义行为。</remarks>
            public ref T Reference => ref CollectionHelpers.Unsafe.Ref(Items);

            #endregion


            /// <summary>
            /// 获取指定索引处的引用
            /// </summary>
            /// <param name="index">目标索引</param>
            /// <returns>指定索引处的引用。</returns>
            /// <remarks>调用方须保证保证索引有效，否则会导致未定义行为。</remarks>
            public ref T this[int index]
            {
                get => ref CollectionHelpers.Unsafe.Ref(Items, index);
            }


            //------------------------------------------------------
            //
            //  Constructors
            //
            //------------------------------------------------------

            #region Constructors

            /// <summary>
            /// 初始化 <see cref="Box"/> 的新实例
            /// </summary>
            public Box()
            {
                Items = [];
            }

            /// <summary>
            /// 初始化 <see cref="Box"/> 的新实例
            /// </summary>
            /// <param name="capacity">初始容量</param>
            public Box(uint capacity)
            {
                Items = new T[capacity];
            }

            internal Box( int count, T[] items)
            {
                Count = count;
                Items = items;
            }

            #endregion


            //------------------------------------------------------
            //
            //  Public Methods
            //
            //------------------------------------------------------

            #region Public Methods

            /// <summary>
            /// 添加元素
            /// </summary>
            /// <param name="item">要添加的元素</param>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public void Add(T item)
            {
                T[] items = Items;
                int count = Count;

                if (count < items.Length)
                {
                    CollectionHelpers.Unsafe.Ref(items, count++) = item;
                    Count = count;
                }
                else
                {
                    AddWithGrow(item);
                }
            }

            /// <summary>
            /// 添加一组元素
            /// </summary>
            /// <param name="items">要添加的元素</param>
            public void AddRange(scoped ReadOnlySpan<T> items)
            {
                if (items.Length is 0)
                {
                    return;
                }

                int count = Count;
                int size = count + items.Length;

                T[] storage = Items;

                if (size > storage.Length)
                {
                    CollectionHelpers.Grow(ref storage, (uint)size);
                    Items = storage;
                }

                items.CopyTo(MemoryMarshal.CreateSpan(ref CollectionHelpers.Unsafe.Ref(storage, count), size - count));
                Count = size;
            }

            /// <summary>
            /// 添加一组元素
            /// </summary>
            /// <param name="items">要添加的元素</param>
            public void AddRange(List<T>? items)
            {
                AddRange(CollectionsMarshal.AsSpan(items));
            }

            /// <summary>
            /// 添加一组元素
            /// </summary>
            /// <param name="items">要添加的元素</param>
            public void AddRange(ICollection<T> items)
            {
                ThrowHelpers.ThrowIfArgumentNull(items);

                if (items.Count is 0)
                {
                    return;
                }

                int count = Count;
                int size = count + items.Count;

                T[] storage = Items;

                if (size > storage.Length)
                {
                    CollectionHelpers.Grow(ref storage, (uint)size);
                    Items = storage;
                }

                items.CopyTo(storage, count);
                Count = size;
            }

            /// <summary>
            /// 添加一组元素
            /// </summary>
            /// <param name="items">要添加的元素</param>
            public void AddRange(IEnumerable<T> items)
            {
                ThrowHelpers.ThrowIfArgumentNull(items);

                int count = Count;
                T[] storage = Items;

                foreach (T item in items)
                {
                    if (count < storage.Length)
                    {
                        CollectionHelpers.Unsafe.Ref(storage, count++) = item;
                        Count = count;
                    }
                    else
                    {
                        AddWithGrow(item);

                        count = Count;
                        storage = Items;
                    }
                }
            }

            /// <summary>
            /// 插入元素到指定索引
            /// </summary>
            /// <param name="index">目标索引</param>
            /// <param name="item">要插入的元素</param>
            public void Insert(int index, T item)
            {
                Debug.Assert(index >= 0 && index <= Count,
                    $"Parameter '{nameof(index)}' must specify a valid insertion position.");

                T[] items = Items;
                int count = Count;

                if (count < items.Length)
                {
                    if (index < count)
                    {
                        Array.Copy(items, index, items, index + 1, count - index);
                    }

                    CollectionHelpers.Unsafe.Ref(items, index) = item;
                    Count = count + 1;
                }
                else
                {
                    InsertWithGrow(index, item);
                }
            }

            /// <summary>
            /// 清除收集的元素
            /// </summary>
            public void Clear()
            {
                // Clear references because Collector can be retained
                // beyond the lifetime of the collected items.
                if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                {
                    Array.Clear(Items, 0, Count);
                }

                Count = 0;
            }

            /// <summary>
            /// 创建当前集合的独立副本
            /// </summary>
            /// <returns>当前集合的独立副本。</returns>
            public Box Clone()
            {
                T[] items = Items;
                return new(
                    Count,
                    MemoryMarshal.CreateSpan(ref CollectionHelpers.Unsafe.Ref(items), items.Length).ToArray());
            }

            /// <summary>
            /// 获取循环访问集合的枚举器
            /// </summary>
            /// <returns>可用于循环访问集合的枚举器。</returns>
            public Collector<T>.Enumerator GetEnumerator()
            {
                return new Collector<T>.Enumerator(Count, ref CollectionHelpers.Unsafe.Ref(Items));
            }

            /// <summary>
            /// 获取集合中元素的 <see cref="Span{T}"/> 视图
            /// </summary>
            /// <returns>元素的 <see cref="Span{T}"/> 视图。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public Span<T> AsSpan()
            {
                return MemoryMarshal.CreateSpan(ref CollectionHelpers.Unsafe.Ref(Items), Count);
            }

            /// <summary>
            /// 获取集合中从指定索引至末尾的 <see cref="Span{T}"/> 视图
            /// </summary>
            /// <param name="start">起始索引</param>
            /// <returns>从指定索引至末尾的 <see cref="Span{T}"/> 视图。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public Span<T> Slice(int start)
            {
                Debug.Assert(start >= 0 && start <= Count,
                    $"Parameter '{nameof(start)}' must specify a valid starting index.");

                return MemoryMarshal.CreateSpan(ref CollectionHelpers.Unsafe.Ref(Items, start), Count - start);
            }

            /// <summary>
            /// 获取集合中指定范围的 <see cref="Span{T}"/> 视图
            /// </summary>
            /// <param name="start">起始索引</param>
            /// <param name="length">元素数量</param>
            /// <returns>指定范围的 <see cref="Span{T}"/> 视图。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public Span<T> Slice(int start, int length)
            {
                Debug.Assert(start >= 0 && start <= Count,
                    $"Parameter '{nameof(start)}' must specify a valid starting index.");
                Debug.Assert(length >= 0 && start + length <= Count,
                    $"Parameter '{nameof(length)}' must specify a valid length.");

                return MemoryMarshal.CreateSpan(ref CollectionHelpers.Unsafe.Ref(Items, start), length);
            }

            /// <summary>
            /// 将集合转换为数组
            /// </summary>
            /// <returns>包含此集合内元素的数组。</returns>
            public T[] ToArray()
            {
                return AsSpan().ToArray();
            }

            /// <summary>
            /// 将集合转换为 <see cref="List{T}"/>
            /// </summary>
            /// <returns>包含此集合内元素的 <see cref="List{T}"/>。</returns>
            public List<T> ToList()
            {
                int count = Count;

                if (count is 0)
                {
                    return [];
                }

                var list = new List<T>(count);

                CollectionsMarshal.SetCount(list, count);
                Span<T> span = CollectionsMarshal.AsSpan(list);

                AsSpan().CopyTo(span);
                return list;
            }

            /// <summary>
            /// 尝试取出并移除最后添加的元素
            /// </summary>
            /// <param name="item">最后添加的元素</param>
            /// <returns>若存在可取出的元素，返回 <see langword="true"/>；反之则返回 <see langword="false"/></returns>
            public bool TryPop([MaybeNullWhen(false)] out T item)
            {
                int count = Count;

                if (count is 0)
                {
                    item = default;
                    return false;
                }

                Count = --count;

                ref T last = ref CollectionHelpers.Unsafe.Ref(Items, count);
                item = last;

                // Clear references so removed items are not kept alive by Collector.
                if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                {
                    last = default!;
                }

                return true;
            }

            /// <summary>
            /// 取出并移除最后添加的元素
            /// </summary>
            /// <returns>最后添加的元素，若不存在则抛出异常。</returns>
            public T Pop()
            {
                int count = Count;

                if (count is 0)
                {
                    CollectionHelpers.Exceptions.ThrowOperateEmptyCollection<T>();
                }

                Count = --count;

                ref T last = ref CollectionHelpers.Unsafe.Ref(Items, count);
                T item = last;

                // Clear references so removed items are not kept alive by Collector.
                if (RuntimeHelpers.IsReferenceOrContainsReferences<T>())
                {
                    last = default!;
                }

                return item;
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
                int count = Count;
                int capacity = CollectionHelpers.Grow(count);

                T[] @new = new T[capacity];
                ref T reference = ref CollectionHelpers.Unsafe.Ref(@new);

                AsSpan().CopyTo(MemoryMarshal.CreateSpan(ref reference, count));
                Unsafe.Add(ref reference, count++) = item;

                Count = count;
                Items = @new;
            }

            [MethodImpl(MethodImplOptions.NoInlining)]
            private void InsertWithGrow(int index, T item)
            {
                int count = Count;
                int capacity = CollectionHelpers.Grow(count);

                T[] @new = new T[capacity];
                ref T reference = ref CollectionHelpers.Unsafe.Ref(@new);

                if (index < count)
                {
                    Span<T> items = AsSpan();

                    items[..index].CopyTo(MemoryMarshal.CreateSpan(ref reference, index));
                    items[index..].CopyTo(MemoryMarshal.CreateSpan(ref Unsafe.Add(ref reference, index + 1), count - index));
                }
                else
                {
                    AsSpan().CopyTo(MemoryMarshal.CreateSpan(ref reference, count));
                }

                Unsafe.Add(ref reference, index) = item;

                Count = count + 1;
                Items = @new;
            }

            #endregion


            //------------------------------------------------------
            //
            //  IEnumerable
            //
            //------------------------------------------------------

            #region IEnumerable

            IEnumerator<T> IEnumerable<T>.GetEnumerator() => new Enumerator(Count, Items);

            IEnumerator IEnumerable.GetEnumerator() => new Enumerator(Count, Items);

            #endregion


            //------------------------------------------------------
            //
            //  Operators
            //
            //------------------------------------------------------

            #region Operators

            /// <summary>
            /// 将 <see cref="Collector{T}"/> 隐式转换为 <see cref="Box"/>
            /// </summary>
            /// <param name="value">要转换的 <see cref="Collector{T}"/></param>
            /// <returns>由 <paramref name="value"/> 转换得到的 <see cref="Box"/>。</returns>
            public static implicit operator Box(Collector<T> value)
            {
                return new Box(value.Count, value.Items);
            }

            /// <summary>
            /// 将 <see cref="Scope"/> 显式转换为 <see cref="Box"/>
            /// </summary>
            /// <param name="value">要转换的 <see cref="Scope"/></param>
            /// <returns>由 <paramref name="value"/> 转换得到的 <see cref="Box"/>。</returns>
            public static explicit operator Box(Scope value)
            {
                return new Box(value.Count, value.ToArray());
            }

            #endregion


            private sealed class Enumerator : IEnumerator<T>
            {
                public T Current => _currentItem!;


                internal Enumerator(int count, T[] items)
                {
                    _count = count;
                    _items = items;
                }


                //------------------------------------------------------
                //
                //  Public Methods
                //
                //------------------------------------------------------

                #region Public Methods

                public void Dispose() { }

                public bool MoveNext()
                {
                    T[] items = _items;
                    int index = _currentIndex;

                    if (index < _count)
                    {
                        _currentItem = CollectionHelpers.Unsafe.Ref(items, index++);
                        _currentIndex = index;
                        return true;
                    }

                    _currentItem = default;
                    return false;
                }

                public void Reset()
                {
                    _currentIndex = 0;
                    _currentItem = default;
                }

                #endregion


                object? IEnumerator.Current => _currentItem;


                #region Private Fields

                private readonly int _count;
                private readonly T[] _items;

                private int _currentIndex;
                private T? _currentItem;

                #endregion
            }
        }
    }
}
