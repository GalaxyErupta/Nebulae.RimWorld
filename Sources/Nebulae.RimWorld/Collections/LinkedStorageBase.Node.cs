using Nebulae.RimWorld.Diagnostics;
using System.Diagnostics.CodeAnalysis;

namespace Nebulae.RimWorld.Collections
{
    public partial class LinkedStorageBase<T>
    {
        /// <summary>
        /// <see cref="LinkedStorageBase{T}"/> 的节点
        /// </summary>
        protected sealed class Node
        {
            //------------------------------------------------------
            //
            //  Public Fields
            //
            //------------------------------------------------------

            #region Public Fields

            /// <summary>
            /// 节点元素
            /// </summary>
            [AllowNull]
            public T Item;

            /// <summary>
            /// 前驱节点
            /// </summary>
            public Node? Prev;

            /// <summary>
            /// 后继节点
            /// </summary>
            public Node? Next;

            #endregion


            //------------------------------------------------------
            //
            //  Constructors
            //
            //------------------------------------------------------

            #region Constructors

            /// <summary>
            /// 初始化 <see cref="Node"/> 的新实例
            /// </summary>
            public Node() { }

            /// <summary>
            /// 初始化 <see cref="Node"/> 的新实例
            /// </summary>
            /// <param name="item">节点元素</param>
            public Node(T item)
            {
                Item = item;
            }

            /// <summary>
            /// 初始化 <see cref="Node"/> 的新实例
            /// </summary>
            /// <param name="item">节点元素</param>
            /// <param name="next">后继节点</param>
            public Node(T item, Node? next)
            {
                Item = item;

                Next = next;
            }

            /// <summary>
            /// 初始化 <see cref="Node"/> 的新实例
            /// </summary>
            /// <param name="prev">前驱节点</param>
            /// <param name="item">节点元素</param>
            public Node(Node? prev, T item)
            {
                Item = item;

                Prev = prev;
            }

            /// <summary>
            /// 初始化 <see cref="Node"/> 的新实例
            /// </summary>
            /// <param name="prev">前驱节点</param>
            /// <param name="item">节点元素</param>
            /// <param name="next">后继节点</param>
            public Node(Node? prev, T item, Node? next)
            {
                Item = item;

                Prev = prev;
                Next = next;
            }

            #endregion


            /// <summary>
            /// 获取表示当前对象的字符串
            /// </summary>
            /// <returns>表示当前对象的字符串。</returns>
            public override string ToString()
            {
                return Item.AsLog();
            }
        }
    }
}
