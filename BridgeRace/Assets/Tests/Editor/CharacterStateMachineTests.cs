using System;
using System.Collections.Generic;
using Game.Character.StateMachine;
using Game.Character.StateMachine.Interfaces;
using NUnit.Framework;

namespace Tests
{
    [TestFixture]
    public class CharacterStateMachineTests
    {
        private readonly List<string> _log = new();
        private CharacterStateMachine _stateMachine;

        [SetUp]
        public void SetUp()
        {
            _log.Clear();
            _stateMachine = new CharacterStateMachine();
        }

        [Test]
        public void EnterState_LeavesThePreviousStateFirst()
        {
            _stateMachine.AddState(new First(_log));
            _stateMachine.AddState(new Second(_log));

            _stateMachine.EnterState<First>();
            _stateMachine.EnterState<Second>();

            Assert.That(_log, Is.EqualTo(new[] { "enter First", "exit First", "enter Second" }));
            Assert.That(_stateMachine.ActiveState, Is.InstanceOf<Second>());
        }

        [Test]
        public void EnterState_StateMovesOnFromItsOwnEnter_TheLastOneStaysActive()
        {
            _stateMachine.AddState(new First(_log, () => _stateMachine.EnterState<Second>()));
            _stateMachine.AddState(new Second(_log));

            _stateMachine.EnterState<First>();

            Assert.That(_log, Is.EqualTo(new[] { "enter First", "exit First", "enter Second" }));
            Assert.That(_stateMachine.ActiveState, Is.InstanceOf<Second>());
        }

        private class First : ICharacterState
        {
            private readonly List<string> _log;
            private readonly Action _onEnter;

            public First(List<string> log, Action onEnter = null)
            {
                _log = log;
                _onEnter = onEnter;
            }

            public void Enter()
            {
                _log.Add("enter " + GetType().Name);
                _onEnter?.Invoke();
            }

            public void Exit()
            {
                _log.Add("exit " + GetType().Name);
            }

            public void FrameUpdate()
            {
            }

            public void PhysicsUpdate()
            {
            }
        }

        private class Second : First
        {
            public Second(List<string> log) : base(log)
            {
            }
        }
    }
}
