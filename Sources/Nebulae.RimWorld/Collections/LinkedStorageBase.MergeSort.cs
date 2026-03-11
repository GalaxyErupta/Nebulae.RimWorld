using System;
using System.Collections.Generic;

namespace Nebulae.RimWorld.Collections
{
    public partial class LinkedStorageBase<T>
    {
        private static Node Merge(
            Node left,
            Node leftTail,
            Node right,
            Node rightTail,
            Comparison<T> comparison,
            out Node tail)
        {
            Node mergedHead;
            Node? leftNode = left;
            Node? rightNode = right;

            if (comparison(left.Item, right.Item) <= 0)
            {
                mergedHead = left;
                leftNode = left.Next;
            }
            else
            {
                mergedHead = right;
                rightNode = right.Next;
            }

            Node currentTail = mergedHead;

            while (leftNode is not null && rightNode is not null)
            {
                Node selected;

                if (comparison(leftNode.Item, rightNode.Item) <= 0)
                {
                    selected = leftNode;
                    leftNode = leftNode.Next;
                }
                else
                {
                    selected = rightNode;
                    rightNode = rightNode.Next;
                }

                currentTail.Next = selected;
                selected.Prev = currentTail;

                currentTail = selected;
            }

            Node remainder = (leftNode ?? rightNode)!;

            currentTail.Next = remainder;
            remainder.Prev = currentTail;

            // Split has already found and terminated both runs.
            tail = leftNode is null ? rightTail : leftTail;
            return mergedHead;
        }

        private static Node Merge(
            Node left,
            Node leftTail,
            Node right,
            Node rightTail,
            IComparer<T> comparer,
            out Node tail)
        {
            Node mergedHead;
            Node? leftNode = left;
            Node? rightNode = right;

            if (comparer.Compare(left.Item, right.Item) <= 0)
            {
                mergedHead = left;
                leftNode = left.Next;
            }
            else
            {
                mergedHead = right;
                rightNode = right.Next;
            }

            Node currentTail = mergedHead;

            while (leftNode is not null && rightNode is not null)
            {
                Node selected;

                if (comparer.Compare(leftNode.Item, rightNode.Item) <= 0)
                {
                    selected = leftNode;
                    leftNode = leftNode.Next;
                }
                else
                {
                    selected = rightNode;
                    rightNode = rightNode.Next;
                }

                currentTail.Next = selected;
                selected.Prev = currentTail;

                currentTail = selected;
            }

            Node remainder = (leftNode ?? rightNode)!;

            currentTail.Next = remainder;
            remainder.Prev = currentTail;

            // Split has already found and terminated both runs.
            tail = leftNode is null ? rightTail : leftTail;
            return mergedHead;
        }

        private static Node? Split(Node head, int length, out Node tail)
        {
            Node currentTail = head;
            Node? next = currentTail.Next;

            for (int i = 1; i < length && next is not null; i++)
            {
                currentTail = next;
                next = currentTail.Next;
            }

            currentTail.Next = null;
            next?.Prev = null;

            tail = currentTail;
            return next;
        }
    }
}
