using System;
using System.Collections.Generic;

using StormDreams.Toolkit.Utilities;

namespace StormDreams.Toolkit.Core
{
    /// <summary>
    /// Plain C# state machine with condition-based transitions. The owner drives it by calling
    /// <see cref="Tick"/> and <see cref="FixedTick"/>, so it works from any MonoBehaviour or non-Unity class.
    /// Transitions are evaluated every tick; the first one whose condition is true wins.
    /// </summary>
    public class StateMachine
    {
        private readonly Dictionary<IState, List<Transition>> _transitions = new();
        private readonly List<Transition> _anyTransitions = new();

        public IState CurrentState { get; private set; }
        public IState PreviousState { get; private set; }

        /// <summary>Raised after a switch with (previous state, new state). Previous is null for the first state.</summary>
        public event Action<IState, IState> StateChanged;

        /// <summary>Switches to the state, running OnExit on the current one and OnEnter on the new one.</summary>
        public void SetState(IState state)
        {
            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (state == CurrentState)
            {
                return;
            }

            IState previous = CurrentState;

            previous?.OnExit();

            PreviousState = previous;
            CurrentState = state;

            state.OnEnter();
            OnStateChanged(previous, state);
        }

        /// <summary>Exits the current state and leaves the machine without one.</summary>
        public void Stop()
        {
            CurrentState?.OnExit();

            PreviousState = CurrentState;
            CurrentState = null;
        }

        /// <summary>Moves from <paramref name="from"/> to <paramref name="to"/> when the condition is true.</summary>
        public void AddTransition(IState from, IState to, Func<bool> condition)
        {
            ValidateTransition(to, condition);

            if (from == null)
            {
                throw new ArgumentNullException(nameof(from));
            }

            List<Transition> list = _transitions.GetOrAdd(from, _ => new List<Transition>());

            list.Add(new Transition(to, condition));
        }

        /// <summary>Moves to <paramref name="to"/> from any state when the condition is true.</summary>
        public void AddAnyTransition(IState to, Func<bool> condition)
        {
            ValidateTransition(to, condition);

            _anyTransitions.Add(new Transition(to, condition));
        }

        /// <summary>Evaluates transitions, then updates the current state. Call from Update.</summary>
        public void Tick(float deltaTime)
        {
            if (CurrentState == null)
            {
                return;
            }

            if (TryGetTriggeredState(out IState next))
            {
                SetState(next);
            }

            CurrentState.OnUpdate(deltaTime);
        }

        /// <summary>Fixed-step update of the current state. Call from FixedUpdate.</summary>
        public void FixedTick(float fixedDeltaTime) => CurrentState?.OnFixedUpdate(fixedDeltaTime);

        protected virtual void OnStateChanged(IState previous, IState next) => StateChanged?.Invoke(previous, next);

        private bool TryGetTriggeredState(out IState next)
        {
            // Any-transitions take priority over the current state's own transitions.
            if (TryFindTriggered(_anyTransitions, out next))
            {
                return true;
            }

            if (_transitions.TryGetValue(CurrentState, out List<Transition> list))
            {
                return TryFindTriggered(list, out next);
            }

            return false;
        }

        private bool TryFindTriggered(List<Transition> transitions, out IState next)
        {
            for (int i = 0; i < transitions.Count; i++)
            {
                Transition transition = transitions[i];

                // Skip transitions back into the current state so an any-transition does not re-enter it every tick.
                if (transition.To != CurrentState && transition.Condition())
                {
                    next = transition.To;

                    return true;
                }
            }

            next = null;

            return false;
        }

        private static void ValidateTransition(IState to, Func<bool> condition)
        {
            if (to == null)
            {
                throw new ArgumentNullException(nameof(to));
            }

            if (condition == null)
            {
                throw new ArgumentNullException(nameof(condition));
            }
        }

        private readonly struct Transition
        {
            public IState To { get; }
            public Func<bool> Condition { get; }

            public Transition(IState to, Func<bool> condition)
            {
                To = to;
                Condition = condition;
            }
        }
    }
}
