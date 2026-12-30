using Data;
using Game.Levels.Enums;

namespace Architecture.Services.Interfaces
{
    public interface ILevelProgressService
    {
        LevelType CurrentLevelToPass { get; }
        void SetLevelToPass(LevelType level);
        void Load();
        LevelData GetCurrentLevel();
        void SetNextLevelToPass();
    }
}