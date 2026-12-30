using System;
using System.Linq;
using Architecture.Services.Interfaces;
using Data;
using Game.Levels.Enums;

namespace Architecture.Services
{
    public class LevelProgressService : ILevelProgressService
    {
        private const string CurrentLevelToPassSaveId = "CurrentLevelToPass";

        private readonly GameSettings _gameSettings;
        private readonly ISaveService _saveService;

        public LevelType CurrentLevelToPass { get; private set; }

        private LevelData[] Levels => _gameSettings.Prefabs.Levels;

        public LevelProgressService(GameSettings gameSettings, ISaveService saveService)
        {
            _gameSettings = gameSettings;
            _saveService = saveService;
        }

        public void Load()
        {
            string saved = _saveService.LoadString(CurrentLevelToPassSaveId);
            LevelData savedLevel = Levels.FirstOrDefault(level => level.Type.ToString() == saved);

            // Nothing saved yet, or saved by a build whose level no longer exists.
            CurrentLevelToPass = (savedLevel ?? Levels.First()).Type;
        }

        public LevelData GetCurrentLevel()
        {
            return Levels.FirstOrDefault(level => level.Type == CurrentLevelToPass) ?? Levels.First();
        }

        public void SetLevelToPass(LevelType level)
        {
            CurrentLevelToPass = level;
            _saveService.SaveString(CurrentLevelToPassSaveId, level.ToString());
        }

        public void SetNextLevelToPass()
        {
            int next = Array.IndexOf(Levels, GetCurrentLevel()) + 1;

            if (next < Levels.Length)
                SetLevelToPass(Levels[next].Type);
        }
    }
}
