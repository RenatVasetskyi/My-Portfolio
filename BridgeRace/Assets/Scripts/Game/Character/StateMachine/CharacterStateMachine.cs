using System;
using System.Collections.Generic;
using Game.Character.StateMachine.Interfaces;

namespace Game.Character.StateMachine
{
    public class CharacterStateMachine : ICharacterStateMachine
    {
        private readonly Dictionary<Type, ICharacterState> _states = new();

        public ICharacterState ActiveState { get; private set; }

        public void AddState<TState>(TState state) where TState : class, ICharacterState
        {
            _states.Add(typeof(TState), state);
        }

        public void EnterState<TState>() where TState : class, ICharacterState
        {
            ActiveState?.Exit();

            // Active before Enter runs, so a state that immediately moves on from its own Enter is not put back.
            ActiveState = _states[typeof(TState)];
            ActiveState.Enter();
        }
    }
}
