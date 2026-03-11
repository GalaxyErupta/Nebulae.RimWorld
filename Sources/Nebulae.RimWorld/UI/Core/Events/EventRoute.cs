using System.Collections.Generic;

namespace Nebulae.RimWorld.UI.Core.Events
{
    internal sealed class EventRoute
    {
        //------------------------------------------------------
        //
        //  Internal Static Methods
        //
        //------------------------------------------------------

        #region Internal Static Methods

        internal static EventRoute Fetch() => Routes.TryPop(out var route) ? route : new();

        internal static void Return(EventRoute route)
        {
            route._handlers.Clear();
            if (Routes.Count < PoolCapacity)
            {
                Routes.Push(route);
            }
        }

        #endregion


        //------------------------------------------------------
        //
        //  Internal Methods
        //
        //------------------------------------------------------

        #region Internal Methods

        internal void Add(IRoutedEventHandler handler) => _handlers.Add(handler);

        internal void Route(object sender, RoutedEventArgs args)
        {
            for (int i = _handlers.Count - 1; i >= 0; i--)
            {
                _handlers[i].Invoke(sender, args);

                if (args.Handled)
                {
                    return;
                }
            }
        }

        #endregion


        //------------------------------------------------------
        //
        //  Private Static Fields
        //
        //------------------------------------------------------

        #region Private Static Fields

        private const int PoolCapacity = 4;
        private static readonly Stack<EventRoute> Routes = new(PoolCapacity);

        #endregion


        //------------------------------------------------------
        //
        //  Private Fields
        //
        //------------------------------------------------------

        #region Private Fields

        private readonly List<IRoutedEventHandler> _handlers = new(12);

        #endregion
    }
}
