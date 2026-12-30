using Data;
using Game.Character.Animations;
using Game.Character.Data;
using Game.Character.StateMachine;
using Game.Character.StateMachine.Interfaces;
using Game.Character.StateMachine.States;
using Game.Input.Interfaces;
using UnityEngine;
using Zenject;

namespace Game.Character
{
    public class Player : BaseCharacter
    {
        private readonly ICharacterStateMachine _stateMachine = new CharacterStateMachine();

        [Header("Components")]
        
        [SerializeField] private Animator _animator;
        
        private IInputController _inputController;
        
        private PlayerData _data;

        public override bool IsPlayer => true;

        [Inject]
        public void Construct(GameSettings gameSettings)
        {
            _data = gameSettings.PlayerData;
        }
        
        public void Initialize(IInputController inputController)
        {
            _inputController = inputController;

            AddStates();
            Subscribe();
            
            EnterIdleState();
        }

        public override void DoFinishAnimation(Transform finish)
        {
            base.DoFinishAnimation(finish);
            
            _inputController.Disable();
        }
        
        public override bool HasMaxTiles()
        {
            return _bridgeTiles.Count >= _data.MaxTilesInHands;
        }

        private void Update()
        {
            _stateMachine.ActiveState?.FrameUpdate();
        }

        private void FixedUpdate()
        {
            _stateMachine.ActiveState?.PhysicsUpdate();

            Climb();
        }

        private void OnDestroy()
        {
            UnSubscribe();
        }

        private void AddStates()
        {
            PlayerAnimator animator = new(_animator);

            _stateMachine.AddState(new PlayerIdleState(animator, _rigidbody));
            _stateMachine.AddState(new PlayerMovementState(_inputController, _rigidbody, animator, _data.Speed));
        }

        private void Subscribe()
        {
            _inputController.OnInputActivated += EnterMovementState;
            _inputController.OnInputDeactivated += EnterIdleState;
        }

        private void UnSubscribe()
        {
            _inputController.OnInputActivated -= EnterMovementState;
            _inputController.OnInputDeactivated -= EnterIdleState;
        }

        private void EnterMovementState()
        {
            _stateMachine.EnterState<PlayerMovementState>();
        }

        private void EnterIdleState()
        {
            _stateMachine.EnterState<PlayerIdleState>();
        }
    }
}
