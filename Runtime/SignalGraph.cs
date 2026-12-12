using System;
using System.Collections.Generic;

namespace Avinir.SignalGraph
{
    public sealed class SignalGraph<TState, TSignal>
        where TState : struct, Enum
        where TSignal : struct, Enum
    {
        private readonly Dictionary<(TState, TSignal), (TState target, Func<bool> guard)> edges
            = new Dictionary<(TState, TSignal), (TState, Func<bool>)>();
        private bool dispatching;
        public TState Current { get; private set; }
        public event Action<TState, TState> Changed;

        public SignalGraph(TState initial) => Current = initial;

        public SignalGraph<TState, TSignal> Allow(TState from, TSignal signal, TState to,
                                                 Func<bool> guard = null)
        {
            if (dispatching) throw new InvalidOperationException("Cannot edit during dispatch");
            edges.Add((from, signal), (to, guard));
            return this;
        }

        public bool Send(TSignal signal)
        {
            if (dispatching || !edges.TryGetValue((Current, signal), out var edge)) return false;
            dispatching = true;
            try
            {
                if (edge.guard != null && !edge.guard()) return false;
                var previous = Current;
                Current = edge.target;
                Changed?.Invoke(previous, Current);
                return true;
            }
            finally { dispatching = false; }
        }
    }
}
