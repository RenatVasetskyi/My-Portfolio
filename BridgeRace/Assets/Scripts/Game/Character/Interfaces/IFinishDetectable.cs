using UnityEngine;

namespace Game.Character.Interfaces
{
    public interface IFinishDetectable
    {
        /// <summary>The race is won by the player and lost to anyone else.</summary>
        bool IsPlayer { get; }

        void DoFinishAnimation(Transform finish);
    }
}
