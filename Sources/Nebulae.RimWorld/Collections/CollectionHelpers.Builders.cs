using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Nebulae.RimWorld.Collections
{
    public static partial class CollectionHelpers
    {
#pragma warning disable CS1591

        [EditorBrowsable(EditorBrowsableState.Never)]
        public static class CollectorBuilder
        {
            [MethodImpl(MethodImplOptions.AggressiveInlining)]
            public static Collector<T> Create<T>(scoped ReadOnlySpan<T> items)
            {
                if (items.IsEmpty)
                {
                    return Collector<T>.Empty;
                }

                Collector<T> collector = default;

                collector.Count = items.Length;
                collector.Items = items.ToArray();

                return collector;
            }

            public static class Box
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static Collector<T>.Box Create<T>(scoped ReadOnlySpan<T> items)
                {
                    if (items.IsEmpty)
                    {
                        return new();
                    }

                    return new(items.Length, items.ToArray());
                }
            }

            public static class Scope
            {
                [MethodImpl(MethodImplOptions.AggressiveInlining)]
                public static Collector<T>.Scope Create<T>(scoped ReadOnlySpan<T> items)
                {
                    if (items.IsEmpty)
                    {
                        return Collector<T>.Scope.Empty;
                    }

                    Collector<T>.Scope collector = default;

                    collector.Capacity = items.Length;
                    collector.Count = items.Length;
                    collector.Reference = ref Unsafe.Ref(items.ToArray());

                    return collector;
                }
            }
        }
    }
}
