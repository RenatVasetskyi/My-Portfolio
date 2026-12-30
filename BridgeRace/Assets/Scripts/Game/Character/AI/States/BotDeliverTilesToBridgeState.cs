using Game.BridgeConstruction;
using Game.Character.Animations;
using Game.Character.StateMachine.Interfaces;
using UnityEngine;

namespace Game.Character.AI.States
{
    /// <summary>
    ///     Carries the tiles over a random bridge, from its start to its end; the slots on the way take them. Out of
    ///     tiles, it walks back for more. At the far end it goes on to the next platform, or to the finish.
    /// </summary>
    public class BotDeliverTilesToBridgeState : ICharacterState
    {
        private readonly PlayerAnimator _animator;
        private readonly Bot _bot;
        private readonly ICharacterStateMachine _stateMachine;

        private Bridge _bridge;
        private bool _isOnBridge;

        public BotDeliverTilesToBridgeState(ICharacterStateMachine stateMachine, Bot bot, PlayerAnimator animator)
        {
            _stateMachine = stateMachine;
            _bot = bot;
            _animator = animator;
        }

        public void Enter()
        {
            Bridge[] bridges = _bot.CurrentPlatform.Bridges;

            _bridge = bridges[Random.Range(0, bridges.Length)];
            _isOnBridge = false;
            _animator.PlayWalkAnimation();
        }

        public void Exit()
        {
        }

        public void FrameUpdate()
        {
        }

        public void PhysicsUpdate()
        {
            if (_bot.HasTiles)
                CarryTilesOver();
            else
                ReturnForMore();
        }

        private void CarryTilesOver()
        {
            if (!_isOnBridge && _bot.IsReachedPosition(_bridge.Start.position))
                _isOnBridge = true;

            if (_isOnBridge && _bot.IsReachedPosition(_bridge.End.position))
            {
                LeaveBridge();
                return;
            }

            _bot.Move(_isOnBridge ? _bridge.End.position : _bridge.Start.position);
        }

        private void LeaveBridge()
        {
            if (_bot.TryStepOntoNextPlatform())
                _stateMachine.EnterState<BotCollectBridgeTilesState>();
            else
                _stateMachine.EnterState<BotRunToFinishState>();
        }

        private void ReturnForMore()
        {
            if (_bot.CurrentPlatform.Tiles.Count == 0)
            {
                _stateMachine.EnterState<BotIdleState>();
                return;
            }

            if (_bot.IsReachedPosition(_bridge.Start.position))
            {
                _stateMachine.EnterState<BotCollectBridgeTilesState>();
                return;
            }

            _bot.Move(_bridge.Start.position);
        }
    }
}
