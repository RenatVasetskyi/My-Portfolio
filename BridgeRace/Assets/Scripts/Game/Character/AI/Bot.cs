using System.Collections.Specialized;
using Data;
using Game.Character.AI.States;
using Game.Character.Animations;
using Game.Character.StateMachine;
using Game.Character.StateMachine.Interfaces;
using Game.Levels;
using UnityEngine;
using Zenject;

namespace Game.Character.AI
{
    public class Bot : BaseCharacter
    {
        private readonly ICharacterStateMachine _stateMachine = new CharacterStateMachine();

        [SerializeField] private Animator _animator;

        private BotData _data;
        private Platform[] _platforms;
        private int _platformIndex;

        public Platform CurrentPlatform => _platforms[_platformIndex];
        public bool HasTiles => _bridgeTiles.Count > 0;
        public override bool IsPlayer => false;

        [Inject]
        public void Construct(GameSettings gameSettings)
        {
            _data = gameSettings.BotData;
        }

        /// <param name="platforms">In the order they are crossed.</param>
        public void Initialize(Platform[] platforms, Finish finish)
        {
            _platforms = platforms;
            CurrentPlatform.Tiles.CollectionChanged += WakeUpWhenTileAppears;

            AddStates(finish);
            _stateMachine.EnterState<BotCollectBridgeTilesState>();
        }

        /// <summary>False on the last platform: past its bridge there is only the finish.</summary>
        public bool TryStepOntoNextPlatform()
        {
            if (_platformIndex == _platforms.Length - 1)
                return false;

            CurrentPlatform.Tiles.CollectionChanged -= WakeUpWhenTileAppears;
            _platformIndex++;
            CurrentPlatform.Tiles.CollectionChanged += WakeUpWhenTileAppears;

            return true;
        }

        public void Move(Vector3 to)
        {
            Vector3 direction = (to - transform.position).normalized;

            _rigidbody.linearVelocity = direction * _data.Speed;

            Rotate(direction);
        }

        public bool IsReachedPosition(Vector3 targetPosition)
        {
            Vector3 offset = targetPosition - transform.position;
            offset.y = 0f;

            return offset.sqrMagnitude <= _data.StopThreshold * _data.StopThreshold;
        }

        public override bool HasMaxTiles()
        {
            return _bridgeTiles.Count >= _data.MaxTilesInHands;
        }

        public override void DoFinishAnimation(Transform finish)
        {
            CurrentPlatform.Tiles.CollectionChanged -= WakeUpWhenTileAppears;
            _stateMachine.EnterState<BotIdleState>();

            base.DoFinishAnimation(finish);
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
            // Destroyed before it was initialized: loading was cancelled.
            if (_platforms != null)
                CurrentPlatform.Tiles.CollectionChanged -= WakeUpWhenTileAppears;
        }

        private void AddStates(Finish finish)
        {
            PlayerAnimator animator = new(_animator);

            _stateMachine.AddState(new BotIdleState(animator, _rigidbody));
            _stateMachine.AddState(new BotCollectBridgeTilesState(_stateMachine, this, animator));
            _stateMachine.AddState(new BotDeliverTilesToBridgeState(_stateMachine, this, animator));
            _stateMachine.AddState(new BotRunToFinishState(this, animator, finish.transform));
        }

        private void Rotate(Vector3 direction)
        {
            Quaternion targetRotation = Quaternion.Euler(0f, Quaternion.LookRotation(direction).eulerAngles.y, 0f);

            _rigidbody.rotation = Quaternion.Lerp(transform.rotation, targetRotation,
                _data.RotationSpeed * Time.deltaTime);
        }

        private void WakeUpWhenTileAppears(object sender, NotifyCollectionChangedEventArgs change)
        {
            if (_stateMachine.ActiveState is BotIdleState && CurrentPlatform.Tiles.Count > 0)
                _stateMachine.EnterState<BotCollectBridgeTilesState>();
        }
    }
}
