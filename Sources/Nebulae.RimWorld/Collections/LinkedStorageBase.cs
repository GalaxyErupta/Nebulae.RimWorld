using Nebulae.RimWorld.Diagnostics;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;

namespace Nebulae.RimWorld.Collections
{
    /// <summary>
    /// 双向链表存储
    /// </summary>
    /// <typeparam name="T">元素类型</typeparam>
    /// <remarks>
    /// 名称以 <c>Raw</c> 开头的方法通过 <see cref="Debug.Assert(bool, string)"/> 检查前置条件，
    /// 未定义 <c>DEBUG</c> 时省略这些检查。
    /// 调用方必须保证所有前置条件成立。
    /// </remarks>
    [DebuggerDisplay($"Count = {nameof(count)}")]
    [DebuggerTypeProxy(typeof(CollectionHelpers.DebugView<>))]
    public abstract partial class LinkedStorageBase<T> : IEnumerable<T>
    {
        //------------------------------------------------------
        //
        //  Protected Fields
        //
        //------------------------------------------------------

        #region Protected Fields

        /// <summary>
        /// 链表元素数量
        /// </summary>
        protected int count;

        /// <summary>
        /// 链表的头节点
        /// </summary>
        protected Node? head;

        /// <summary>
        /// 链表的尾节点
        /// </summary>
        protected Node? tail;

        #endregion


        //------------------------------------------------------
        //
        //  Public Properties
        //
        //------------------------------------------------------

        #region Public Properties

        /// <summary>
        /// 获取该链表中包含元素的数量
        /// </summary>
        public int Count
        {
            get => count;
        }

        /// <summary>
        /// 获取一个值，该值指示此链表是否为空
        /// </summary>
        public bool IsEmpty
        {
            get => head is null;
        }

        #endregion


        /// <summary>
        /// 初始化 <see cref="LinkedStorageBase{T}"/> 的新实例
        /// </summary>
        protected LinkedStorageBase() { }


        //------------------------------------------------------
        //
        //  Public Methods
        //
        //------------------------------------------------------

        #region Public Methods

        /// <summary>
        /// 从目标数组的指定索引处开始，复制链表内的元素
        /// </summary>
        /// <param name="array">接收链表内元素的数组</param>
        /// <param name="arrayIndex">开始复制的索引</param>
        public void CopyTo(T[] array, int arrayIndex)
        {
            ThrowHelpers.ThrowIfArgumentNull(array);
            ThrowHelpers.ThrowIfArgumentNegative(arrayIndex);

            int arrayLength = array.Length;

            CollectionHelpers.Exceptions.ThrowIfArrayNotLongEnough(arrayIndex, arrayLength);
            CollectionHelpers.Exceptions.ThrowIfArrayNotLongEnough(arrayIndex, arrayLength, count);

            for (var node = head; node is not null; node = node.Next)
            {
                array[arrayIndex++] = node.Item;
            }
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
        /// 将链表的元素复制到新数组中
        /// </summary>
        /// <returns>一个包含链表中所有元素的数组。</returns>
        public T[] ToArray()
        {
            int count = this.count;

            if (count < 1)
            {
                return [];
            }

            var array = new T[count];
            int index = 0;

            for (var node = head; node is not null; node = node.Next)
            {
                array[index++] = node.Item;
            }

            return array;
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
        /// 将元素添加到指定节点之后
        /// </summary>
        /// <param name="index">目标节点</param>
        /// <param name="item">要添加的元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddAfter(Node index, T item)
        {
            Debug.Assert(index is not null, $"Parameter '{nameof(index)}' cannot be null.");

            Debug.Assert(index!.Prev is null ? head == index : index.Prev.Next == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid previous link.");
            Debug.Assert(index.Next is null ? tail == index : index.Next.Prev == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid next link.");

            Node? next = index.Next;
            var node = new Node(index, item, next);

            if (next is null)
            {
                tail = node;
            }
            else
            {
                next.Prev = node;
            }

            index.Next = node;
            count++;
        }

        /// <summary>
        /// 将节点添加到指定节点之后
        /// </summary>
        /// <param name="index">作为索引的节点</param>
        /// <param name="node">要添加的节点</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddAfter(Node index, Node node)
        {
            Debug.Assert(index is not null, $"Parameter '{nameof(index)}' cannot be null.");
            Debug.Assert(node is not null, $"Parameter '{nameof(node)}' cannot be null.");

            Debug.Assert(index!.Prev is null ? head == index : index.Prev.Next == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid previous link.");
            Debug.Assert(index.Next is null ? tail == index : index.Next.Prev == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid next link.");

            Debug.Assert(node!.Prev is null && node.Next is null,
                $"Parameter '{nameof(node)}' must be detached before insertion.");
            Debug.Assert(node != head && node != tail,
                $"Parameter '{nameof(node)}' must not already belong to this list.");

            Node? next = index.Next;

            node.Prev = index;

            if (next is null)
            {
                tail = node;
            }
            else
            {
                node.Next = next;
                next.Prev = node;
            }

            index.Next = node;
            count++;
        }

        /// <summary>
        /// 将元素添加到指定节点之前
        /// </summary>
        /// <param name="index">作为索引的节点</param>
        /// <param name="item">要添加的元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddBefore(Node index, T item)
        {
            Debug.Assert(index is not null, $"Parameter '{nameof(index)}' cannot be null.");

            Debug.Assert(index!.Prev is null ? head == index : index.Prev.Next == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid previous link.");
            Debug.Assert(index.Next is null ? tail == index : index.Next.Prev == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid next link.");

            Node? previous = index.Prev;
            var node = new Node(previous, item, index);

            if (previous is null)
            {
                head = node;
            }
            else
            {
                previous.Next = node;
            }

            index.Prev = node;
            count++;
        }

        /// <summary>
        /// 将节点添加到指定节点之前
        /// </summary>
        /// <param name="index">作为索引的节点</param>
        /// <param name="node">要添加的节点</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddBefore(Node index, Node node)
        {
            Debug.Assert(index is not null, $"Parameter '{nameof(index)}' cannot be null.");
            Debug.Assert(node is not null, $"Parameter '{nameof(node)}' cannot be null.");

            Debug.Assert(index!.Prev is null ? head == index : index.Prev.Next == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid previous link.");
            Debug.Assert(index.Next is null ? tail == index : index.Next.Prev == index,
                $"Parameter '{nameof(index)}' must already belong to this list and have a valid next link.");

            Debug.Assert(node!.Prev is null && node.Next is null,
                $"Parameter '{nameof(node)}' must be detached before insertion.");
            Debug.Assert(node != head && node != tail,
                $"Parameter '{nameof(node)}' must not already belong to this list.");

            Node? previous = index.Prev;

            node.Next = index;

            if (previous is null)
            {
                head = node;
            }
            else
            {
                node.Prev = previous;
                previous.Next = node;
            }

            index.Prev = node;
            count++;
        }

        /// <summary>
        /// 将元素添加到链表的头部
        /// </summary>
        /// <param name="item">要添加的元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddFirst(T item)
        {
            Node? head = this.head;

            var node = new Node(item, head);

            if (head is null)
            {
                tail = node;
            }
            else
            {
                head.Prev = node;
            }

            this.head = node;
            count++;
        }

        /// <summary>
        /// 将节点添加到链表的头部
        /// </summary>
        /// <param name="node">要添加的节点</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddFirst(Node node)
        {
            Debug.Assert(node is not null, $"Parameter '{nameof(node)}' cannot be null.");

            Debug.Assert(node!.Prev is null && node.Next is null,
                $"Parameter '{nameof(node)}' must be detached before insertion.");
            Debug.Assert(node != this.head && node != tail,
                $"Parameter '{nameof(node)}' must not already belong to this list.");

            Node? head = this.head;

            if (head is null)
            {
                tail = node;
            }
            else
            {
                node.Next = head;
                head.Prev = node;
            }

            this.head = node;
            count++;
        }

        /// <summary>
        /// 将元素添加到链表的尾部
        /// </summary>
        /// <param name="item">要添加的元素</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddLast(T item)
        {
            Node? tail = this.tail;

            var node = new Node(tail, item);

            if (tail is null)
            {
                head = node;
            }
            else
            {
                tail.Next = node;
            }

            this.tail = node;
            count++;
        }

        /// <summary>
        /// 将节点添加到链表的尾部
        /// </summary>
        /// <param name="node">要添加的节点</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawAddLast(Node node)
        {
            Debug.Assert(node is not null, $"Parameter '{nameof(node)}' cannot be null.");

            Debug.Assert(node!.Prev is null && node.Next is null,
                $"Parameter '{nameof(node)}' must be detached before insertion.");
            Debug.Assert(node != head && node != this.tail,
                $"Parameter '{nameof(node)}' must not already belong to this list.");

            Node? tail = this.tail;

            if (tail is null)
            {
                head = node;
            }
            else
            {
                node.Prev = tail;
                tail.Next = node;
            }

            this.tail = node;
            count++;
        }

        /// <summary>
        /// 清空链表中的元素
        /// </summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawClear()
        {
            head = null;
            tail = null;

            count = 0;
        }

        /// <summary>
        /// 将节点从链表中移除
        /// </summary>
        /// <param name="node">要移除的节点</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        protected void RawRemove(Node node)
        {
            Debug.Assert(node is not null, $"Parameter '{nameof(node)}' cannot be null.");

            Debug.Assert(node!.Prev is null ? head == node : node.Prev.Next == node,
                $"Parameter '{nameof(node)}' must already belong to this list and have a valid previous link.");
            Debug.Assert(node.Next is null ? tail == node : node.Next.Prev == node,
                $"Parameter '{nameof(node)}' must already belong to this list and have a valid next link.");

            Node? previous = node.Prev;
            Node? next = node.Next;

            if (previous is null)
            {
                head = next;
            }
            else
            {
                previous.Next = next;
            }

            if (next is null)
            {
                tail = previous;
            }
            else
            {
                next.Prev = previous;
            }

            node.Prev = null;
            node.Next = null;

            count--;
        }

        /// <summary>
        /// 使用指定的方法对链表中的元素排序
        /// </summary>
        /// <param name="comparison">比较元素时使用的方法</param>
        protected void RawSort(Comparison<T> comparison)
        {
            Debug.Assert(comparison is not null, $"Parameter '{nameof(comparison)}' cannot be null.");

            int count = this.count;

            if (count < 2)
            {
                return;
            }

            int half = count >> 1;
            Node head = this.head!;
            Node? tail = null;

            for (int step = 1; step < count; step = step > half ? count : step << 1)
            {
                Node? currentHead = head;
                Node? sortedHead = null;
                Node? sortedTail = null;

                while (currentHead is not null)
                {
                    Node left = currentHead;
                    Node? right = Split(left, step, out Node leftTail);
                    Node mergedHead;
                    Node mergedTail;

                    if (right is null)
                    {
                        mergedHead = left;
                        mergedTail = leftTail;
                        currentHead = null;
                    }
                    else
                    {
                        currentHead = Split(right, step, out Node rightTail);
                        mergedHead = Merge(
                            left,
                            leftTail,
                            right,
                            rightTail,
                            comparison!,
                            out mergedTail);
                    }

                    if (sortedTail is null)
                    {
                        sortedHead = mergedHead;
                    }
                    else
                    {
                        sortedTail.Next = mergedHead;
                    }

                    mergedHead.Prev = sortedTail;
                    sortedTail = mergedTail;
                }

                head = sortedHead!;
                tail = sortedTail;
            }

            this.head = head;
            this.tail = tail;
        }

        /// <summary>
        /// 使用指定的比较器对链表中的元素排序
        /// </summary>
        /// <param name="comparer">比较元素时使用的比较器</param>
        protected void RawSort(IComparer<T> comparer)
        {
            Debug.Assert(comparer is not null, $"Parameter '{nameof(comparer)}' cannot be null.");

            int count = this.count;

            if (count < 2)
            {
                return;
            }

            int half = count >> 1;
            Node head = this.head!;
            Node? tail = null;

            for (int step = 1; step < count; step = step > half ? count : step << 1)
            {
                Node? currentHead = head;
                Node? sortedHead = null;
                Node? sortedTail = null;

                while (currentHead is not null)
                {
                    Node left = currentHead;
                    Node? right = Split(left, step, out Node leftTail);
                    Node mergedHead;
                    Node mergedTail;

                    if (right is null)
                    {
                        mergedHead = left;
                        mergedTail = leftTail;
                        currentHead = null;
                    }
                    else
                    {
                        currentHead = Split(right, step, out Node rightTail);
                        mergedHead = Merge(
                            left,
                            leftTail,
                            right,
                            rightTail,
                            comparer!,
                            out mergedTail);
                    }

                    if (sortedTail is null)
                    {
                        sortedHead = mergedHead;
                    }
                    else
                    {
                        sortedTail.Next = mergedHead;
                    }

                    mergedHead.Prev = sortedTail;
                    sortedTail = mergedTail;
                }

                head = sortedHead!;
                tail = sortedTail;
            }

            this.head = head;
            this.tail = tail;
        }

        #endregion


        /// <summary>
        /// <see cref="LinkedStorageBase{T}"/> 子类的枚举器
        /// </summary>
        public struct Enumerator : IEnumerator<T>
        {
            /// <summary>
            /// 获取枚举器当前指向的元素
            /// </summary>
            public readonly T Current => _currentValue!;


            internal Enumerator(LinkedStorageBase<T> list)
            {
                _currentNode = list.head;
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
                Node? node = _currentNode;

                if (node is not null)
                {
                    _currentValue = node.Item;
                    _currentNode = node.Next;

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
                _currentNode = _list.head;
                _currentValue = default;
            }

            #endregion


            readonly object? IEnumerator.Current => _currentValue;


            #region Private Fields

            private Node? _currentNode;
            private T? _currentValue;

            private readonly LinkedStorageBase<T> _list;

            #endregion
        }
    }
}
