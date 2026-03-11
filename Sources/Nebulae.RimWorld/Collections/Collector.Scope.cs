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
        /// 支持外部缓冲区的 <see cref="Collector{T}"/>
        /// </summary>
        /// <remarks>
        /// <para>
        /// 直接修改集合状态时，调用方须自行保证操作的正确性，否则会导致未定义行为。
        /// </para>
        /// <para>
        /// 不包含并发访问检查，调用方须自行保证线程安全。
        /// </para>
        /// </remarks>
        [CollectionBuilder(typeof(CollectionHelpers.CollectorBuilder.Scope), nameof(CollectionHelpers.CollectorBuilder.Scope.Create))]
        [DebuggerDisplay($"Count = {{{nameof(Count)}}}")]
        [DebuggerTypeProxy(typeof(Collector<>.Scope.DebugView))]
        public ref struct Scope
        {
            /// <summary>
            /// 获取一个空的 <see cref="Scope"/>
            /// </summary>
            public static Scope Empty
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                get => default;
            }


            //------------------------------------------------------
            //
            //  Public Fields
            //
            //------------------------------------------------------

            #region Public Fields

            /// <summary>
            /// 集合的容量
            /// </summary>
            public int Capacity;

            /// <summary>
            /// 集合中第一个元素的引用
            /// </summary>
            public ref T Reference;

            #endregion


            //------------------------------------------------------
            //
            //  Public Properties
            //
            //------------------------------------------------------

            #region Public Properties

            /// <summary>
            /// 获取或设置集合元素的数量
            /// </summary>
            public int Count { readonly get; set; }

            /// <summary>
            /// 获取一个值，该值指示此集合是否为空
            /// </summary>
            public readonly bool IsEmpty => Count is 0;

            /// <summary>
            /// 获取一个值，该值指示内部缓冲区的起始引用是否为 <see langword="null"/>
            /// </summary>
            public readonly bool IsNull => Unsafe.IsNullRef(ref Reference);

            #endregion


            /// <summary>
            /// 获取指定索引处的引用
            /// </summary>
            /// <param name="index">目标索引</param>
            /// <returns>指定索引处的引用。</returns>
            /// <remarks>调用方须保证保证索引有效，否则会导致未定义行为。</remarks>
            public readonly ref T this[int index]
            {
                get => ref Unsafe.Add(ref Reference, index);
            }


            //------------------------------------------------------
            //
            //  Constructors
            //
            //------------------------------------------------------

            #region Constructors

            /// <summary>
            /// 初始化 <see cref="Scope"/> 的新实例
            /// </summary>
            /// <param name="capacity">初始容量</param>
            public Scope(uint capacity)
            {
                var items = new T[capacity];

                Capacity = (int)capacity;
                Reference = ref CollectionHelpers.Unsafe.Ref(items);
            }

            /// <summary>
            /// 初始化 <see cref="Scope"/> 的新实例
            /// </summary>
            /// <param name="items">保存元素的 <see cref="Span{T}"/></param>
            public Scope(Span<T> items)
            {
                Capacity = items.Length;
                Reference = ref CollectionHelpers.Unsafe.Ref(items);
            }

            /// <summary>
            /// 初始化 <see cref="Scope"/> 的新实例
            /// </summary>
            /// <param name="items">保存元素的 <see cref="Span{T}"/></param>
            /// <param name="count">已保存元素的数量</param>
            /// <remarks>
            /// 调用方必须保证 <paramref name="count"/> 非负且不超过
            /// <paramref name="items"/> 的长度，否则会导致未定义行为。
            /// </remarks>
            public Scope(Span<T> items, int count)
            {
                Capacity = items.Length;
                Count = count;
                Reference = ref CollectionHelpers.Unsafe.Ref(items);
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
                int count = Count;

                if (count < Capacity)
                {
                    Unsafe.Add(ref Reference, count++) = item;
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

                if (size > Capacity)
                {
                    AddRangeWithGrow(items, count, size);
                }
                else
                {
                    items.CopyTo(MemoryMarshal.CreateSpan(ref Unsafe.Add(ref Reference, count), items.Length));
                    Count = size;
                }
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

                int capacity = Capacity;
                int count = Count;
                int size = count + items.Count;

                if (size > capacity)
                {
                    capacity = CollectionHelpers.Grow(capacity, (uint)size);

                    var @new = new T[capacity];
                    ref T @ref = ref CollectionHelpers.Unsafe.Ref(@new);

                    AsSpan().CopyTo(MemoryMarshal.CreateSpan(ref @ref, count));

                    Capacity = capacity;
                    Reference = ref @ref;
                }

                ref T reference = ref Reference;

                foreach (T item in items)
                {
                    Unsafe.Add(ref reference, count++) = item;
                }

                Count = count;
            }

            /// <summary>
            /// 添加一组元素
            /// </summary>
            /// <param name="items">要添加的元素</param>
            public void AddRange(IEnumerable<T> items)
            {
                ThrowHelpers.ThrowIfArgumentNull(items);

                int capacity = Capacity;
                int count = Count;
                ref T reference = ref Reference;

                foreach (T item in items)
                {
                    if (count < capacity)
                    {
                        Unsafe.Add(ref reference, count++) = item;
                        Count = count;
                    }
                    else
                    {
                        AddWithGrow(item);

                        capacity = Capacity;
                        count = Count;
                        reference = ref Reference;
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

                int capacity = Capacity;
                int count = Count;
                ref T reference = ref Reference;

                if (count < capacity)
                {
                    if (index < count)
                    {
                        MemoryMarshal.CreateSpan(ref Unsafe.Add(ref reference, index), count - index)
                            .CopyTo(MemoryMarshal.CreateSpan(ref Unsafe.Add(ref reference, index + 1), count - index));
                    }

                    Unsafe.Add(ref reference, index) = item;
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
                // Leave the items uncleared because Scope is intended
                // for short-lived temporary storage.
                Count = 0;
            }

            /// <summary>
            /// 创建当前集合的独立副本
            /// </summary>
            /// <returns>当前集合的独立副本。</returns>
            public readonly Scope Clone()
            {
                Scope clone = default;

                int capacity = Capacity;
                int count = Count;

                T[] @new = new T[capacity];
                ref T reference = ref CollectionHelpers.Unsafe.Ref(@new);

                AsSpan().CopyTo(MemoryMarshal.CreateSpan(ref reference, count));

                clone.Capacity = capacity;
                clone.Count = count;
                clone.Reference = ref reference;

                return clone;
            }

            /// <summary>
            /// 获取循环访问集合的枚举器
            /// </summary>
            /// <returns>可用于循环访问集合的枚举器。</returns>
            public readonly Enumerator GetEnumerator()
            {
                return new Enumerator(Count, ref Reference);
            }

            /// <summary>
            /// 获取集合中元素的 <see cref="Span{T}"/> 视图
            /// </summary>
            /// <returns>元素的 <see cref="Span{T}"/> 视图。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public readonly Span<T> AsSpan()
            {
                return MemoryMarshal.CreateSpan(ref Reference, Count);
            }

            /// <summary>
            /// 获取集合中从指定索引至末尾的 <see cref="Span{T}"/> 视图
            /// </summary>
            /// <param name="start">起始索引</param>
            /// <returns>从指定索引至末尾的 <see cref="Span{T}"/> 视图。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public readonly Span<T> Slice(int start)
            {
                Debug.Assert(start >= 0 && start <= Count,
                    $"Parameter '{nameof(start)}' must specify a valid starting index.");

                return MemoryMarshal.CreateSpan(ref Unsafe.Add(ref Reference, start), Count - start);
            }

            /// <summary>
            /// 获取集合中指定范围的 <see cref="Span{T}"/> 视图
            /// </summary>
            /// <param name="start">起始索引</param>
            /// <param name="length">元素数量</param>
            /// <returns>指定范围的 <see cref="Span{T}"/> 视图。</returns>
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public readonly Span<T> Slice(int start, int length)
            {
                Debug.Assert(start >= 0 && start <= Count,
                    $"Parameter '{nameof(start)}' must specify a valid starting index.");
                Debug.Assert(length >= 0 && start + length <= Count,
                    $"Parameter '{nameof(length)}' must specify a valid length.");

                return MemoryMarshal.CreateSpan(ref Unsafe.Add(ref Reference, start), length);
            }

            /// <summary>
            /// 将集合转换为数组
            /// </summary>
            /// <returns>包含此集合内元素的数组。</returns>
            public readonly T[] ToArray()
            {
                return AsSpan().ToArray();
            }

            /// <summary>
            /// 将集合转换为 <see cref="List{T}"/>
            /// </summary>
            /// <returns>包含此集合内元素的 <see cref="List{T}"/>。</returns>
            public readonly List<T> ToList()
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

                // Leave the removed slot uncleared because Scope is intended
                // for short-lived temporary storage.
                item = Unsafe.Add(ref Reference, count);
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

                // Leave the removed slot uncleared because Scope is intended
                // for short-lived temporary storage.
                return Unsafe.Add(ref Reference, count);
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

                var items = new T[capacity];
                ref T reference = ref CollectionHelpers.Unsafe.Ref(items);

                AsSpan().CopyTo(MemoryMarshal.CreateSpan(ref reference, count));
                Unsafe.Add(ref reference, count++) = item;

                Capacity = capacity;
                Count = count;
                Reference = ref reference;
            }

            private void AddRangeWithGrow(scoped ReadOnlySpan<T> items, int count, int size)
            {
                int capacity = CollectionHelpers.Grow(count, (uint)size);

                var @new = new T[capacity];
                ref T reference = ref CollectionHelpers.Unsafe.Ref(@new);

                AsSpan().CopyTo(MemoryMarshal.CreateSpan(ref reference, count));
                items.CopyTo(MemoryMarshal.CreateSpan(ref Unsafe.Add(ref reference, count), items.Length));

                Capacity = capacity;
                Count = size;
                Reference = ref reference;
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

                Capacity = capacity;
                Count = count + 1;
                Reference = ref reference;
            }

            #endregion


            private sealed class DebugView(Scope collector)
            {
                [DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
                public readonly T[] Items = collector.ToArray();
            }
        }
    }
}
