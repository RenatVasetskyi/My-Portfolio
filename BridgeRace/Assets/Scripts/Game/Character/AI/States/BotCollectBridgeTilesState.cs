using System.Collections.Generic;
using Game.BridgeConstruction;
using Game.Character.Animations;
using Game.Character.StateMachine.Interfaces;
using UnityEngine;

namespace Game.Character.AI.States
{
    /// <summary>
    ///     Runs to the nearest free tile until the hands are full, then goes to build. With nothing left on the platform
    ///     it goes idle, and <see cref="Bot" /> brings it back when a tile appears.
    /// </summary>
    public class BotCollectBridgeTilesState : ICharacterState
    {
        private readonly PlayerAnimator _animator;
        private readonly Bot _bot;
        private readonly ICharacterStateMachine _stateMachine;

        private BridgeTile _closestTile;

        public BotCollectBridgeTilesState(ICharacterStateMachine stateMachine, Bot bot, PlayerAnimator animator)
        {
            _stateMachine = stateMachine;
            _bot = bot;
            _animator = animator;
        }

        public void Enter()
        {
            _closestTile = FindClosestTile();

            if (_closestTile == null)
            {
                _stateMachine.EnterState<BotIdleState>();
                return;
            }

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
            if (_bot.HasMaxTiles())
            {
                _stateMachine.EnterState<BotDeliverTilesToBridgeState>();
                return;
            }

            // Taken, by this bot or by the player: pick another one.
            if (!_bot.CurrentPlatform.Tiles.Contains(_closestTile))
                _closestTile = FindClosestTile();

            if (_closestTile == null)
            {
                _stateMachine.EnterState<BotIdleState>();
                return;
            }

            _bot.Move(_closestTile.transform.position);
        }

        private BridgeTile FindClosestTile()
        {
            Vector3 position = _bot.transform.position;
            IList<BridgeTile> tiles = _bot.CurrentPlatform.Tiles;
            BridgeTile closest = null;
            float closestSqrDistance = float.PositiveInfinity;

            for (int i = 0; i < tiles.Count; i++)
            {
                float sqrDistance = (tiles[i].transform.position - position).sqrMagnitude;

                if (sqrDistance >= closestSqrDistance)
                    continue;

                closestSqrDistance = sqrDistance;
                closest = tiles[i];
            }

            return closest;
        }
    }
}
