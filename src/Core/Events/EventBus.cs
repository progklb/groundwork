using System;
using System.Collections.Generic;
using System.Linq;

namespace Groundwork.Events
{
    /// <summary>
    /// Passes on what happened. Whoever makes it happen publishes an event, and anyone interested subscribes, so neither has to know
    /// the other. An event can be of any type.
    /// </summary>
    public sealed class EventBus
    {
        // Subscribers are code and the rest follows from them, so none of this is saved. They subscribe again after loading.
        [NonSerialized] private readonly Dictionary<Type, Subscriber[]> _subscribers = new Dictionary<Type, Subscriber[]>();
        [NonSerialized] private readonly Dictionary<Type, Type[]> _kinds = new Dictionary<Type, Type[]>();
        [NonSerialized] private readonly Queue<Action> _later = new Queue<Action>();

        /// <summary>How many events are waiting for <see cref="DeliverPending"/>.</summary>
        public int PendingCount => _later.Count;

        /// <summary>
        /// Calls the handler for every event of this type, and of any type that derives from it or implements it. Subscribing to
        /// <see cref="object"/> gives you everything. Dispose what comes back to stop.
        /// </summary>
        public IDisposable Subscribe<T>(Action<T> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            var subscriber = new Subscriber<T>(this, handler);
            // The array is replaced and never changed, so an event under way is not disturbed.
            _subscribers[typeof(T)] = SubscribersTo(typeof(T)).Append(subscriber).ToArray();
            return subscriber;
        }

        /// <summary>Like <see cref="Subscribe{T}"/>, but stops after the first event.</summary>
        public IDisposable SubscribeOnce<T>(Action<T> handler)
        {
            if (handler == null) throw new ArgumentNullException(nameof(handler));
            IDisposable? subscription = null;
            subscription = Subscribe<T>(e => { subscription!.Dispose(); handler(e); });
            return subscription;
        }

        /// <summary>
        /// Delivers an event now, before returning. Those who asked for exactly this type hear it first, then those who asked for
        /// what it derives from, and each group in the order it subscribed.
        /// </summary>
        public void Publish<T>(T happened)
        {
            if (Event<T>.CanBeNull && happened == null) throw new ArgumentNullException(nameof(happened));
            // The event may be more than what it was declared as. A value type cannot, which saves putting it in an object.
            var type = typeof(T).IsValueType ? typeof(T) : happened!.GetType();
            object? boxed = null;
            foreach (var kind in KindsOf(type))
                foreach (var subscriber in SubscribersTo(kind))
                {
                    if (!subscriber.IsActive) continue; // it left while this event was being delivered
                    if (subscriber is Subscriber<T> exact) exact.Handler(happened);
                    else subscriber.Deliver(boxed ??= happened!);
                }
        }

        /// <summary>
        /// Keeps an event until <see cref="DeliverPending"/>. Use it when a handler could upset what you are in the middle of.
        /// </summary>
        public void PublishLater<T>(T happened)
        {
            if (happened == null) throw new ArgumentNullException(nameof(happened));
            _later.Enqueue(() => Publish(happened));
        }

        /// <summary>
        /// Delivers the events that are waiting, in order. Any that are added on the way wait for the next call, so two handlers that
        /// answer each other cannot go on forever.
        /// </summary>
        public void DeliverPending()
        {
            for (int left = _later.Count; left > 0 && _later.Count > 0; left--) _later.Dequeue()();
        }

        private Subscriber[] SubscribersTo(Type type) => _subscribers.TryGetValue(type, out var found) ? found : Array.Empty<Subscriber>();

        /// <summary>The type itself, then the classes it derives from, then the interfaces it implements.</summary>
        private Type[] KindsOf(Type type)
        {
            if (_kinds.TryGetValue(type, out var known)) return known;
            var kinds = new List<Type>();
            for (Type? t = type; t != null; t = t.BaseType) kinds.Add(t);
            kinds.AddRange(type.GetInterfaces());
            return _kinds[type] = kinds.ToArray();
        }

        private void Remove(Type type, Subscriber subscriber) => _subscribers[type] = SubscribersTo(type).Where(s => s != subscriber).ToArray();

        /// <summary>Remembered per type, because comparing a value with null puts it in an object when the code is not optimised.</summary>
        private static class Event<T>
        {
            public static readonly bool CanBeNull = default(T)! == null;
        }

        private abstract class Subscriber : IDisposable
        {
            public bool IsActive { get; protected set; } = true;
            public abstract void Deliver(object happened);
            public abstract void Dispose();
        }

        private sealed class Subscriber<T> : Subscriber
        {
            private readonly EventBus _bus;
            public Action<T> Handler { get; }

            public Subscriber(EventBus bus, Action<T> handler) { _bus = bus; Handler = handler; }

            public override void Deliver(object happened) => Handler((T)happened);

            public override void Dispose()
            {
                if (!IsActive) return;
                IsActive = false;
                _bus.Remove(typeof(T), this);
            }
        }
    }
}
