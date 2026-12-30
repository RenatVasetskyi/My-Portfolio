using System;
using Architecture.Services.Interfaces;
using Game.Character.Interfaces;
using Game.Levels.Interfaces;
using UnityEngine;
using Zenject;

namespace Game.Levels
{
    /// <summary>Ends the race for the first character that touches it.</summary>
    public class Finish : MonoBehaviour, IGameOverReporter
    {
        public event Action OnWin;
        public event Action OnLose;

        private bool _isReached;
        private ILevelProgressService _levelProgressService;

        [Inject]
        public void Construct(ILevelProgressService levelProgressService)
        {
            _levelProgressService = levelProgressService;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!_isReached && other.TryGetComponent(out IFinishDetectable character))
                FinishRace(character);
        }

        private void FinishRace(IFinishDetectable character)
        {
            _isReached = true;
            character.DoFinishAnimation(transform);

            if (!character.IsPlayer)
            {
                OnLose?.Invoke();
                return;
            }

            _levelProgressService.SetNextLevelToPass();
            OnWin?.Invoke();
        }
    }
}
