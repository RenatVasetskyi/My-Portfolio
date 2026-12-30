using System;
using Game.Levels.Enums;
using UnityEngine.AddressableAssets;

namespace Data
{
    /// <summary>
    ///     Points at a level by address. A direct reference to the prefab would pull every level into memory together
    ///     with the settings asset.
    /// </summary>
    [Serializable]
    public class LevelData
    {
        public LevelType Type;
        public AssetReferenceGameObject Prefab;
    }
}
