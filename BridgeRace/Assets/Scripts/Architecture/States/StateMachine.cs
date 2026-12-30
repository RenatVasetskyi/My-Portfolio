using System;
using System.Collections.Generic;
using Architecture.States.Interfaces;

namespace Architecture.States
{
    public class StateMachine : IStateMachine
    {
        private readonly Dictionary<Type, IState> _states = new();

        private IState _activeState;

        public void AddState<TState>(TState state) where TState : class, IState
        {
            _states.Add(typeof(TState), state);
        }

        public void Enter<TState>() where TState : class, IState
        {
            _activeState?.Exit();
            _activeState = _states[typeof(TState)];
            _activeState.Enter();
        }
    }
}
