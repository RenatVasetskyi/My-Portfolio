using Game.Character.Animations;
using Game.Character.StateMachine.Interfaces;
using UnityEngine;

namespace Game.Character.AI.States
{
    /// <summary>The last stretch, after the last bridge. The finish itself ends it.</summary>
    public class BotRunToFinishState : ICharacterState
    {
        private readonly PlayerAnimator _animator;
        private readonly Bot _bot;
        private readonly Transform _finish;

        public BotRunToFinishState(Bot bot, PlayerAnimator animator, Transform finish)
        {
            _bot = bot;
            _animator = animator;
            _finish = finish;
        }

        public void Enter()
        {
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
            Vector3 target = _finish.position;
            target.y = _bot.transform.position.y;

            _bot.Move(target);
        }
    }
}
