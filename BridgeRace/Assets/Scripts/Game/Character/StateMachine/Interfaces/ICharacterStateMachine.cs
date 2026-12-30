namespace Game.Character.StateMachine.Interfaces
{
    public interface ICharacterStateMachine
    {
        ICharacterState ActiveState { get; }
        void AddState<TState>(TState state) where TState : class, ICharacterState;
        void EnterState<TState>() where TState : class, ICharacterState;
    }
}
