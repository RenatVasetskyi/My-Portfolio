using UnityEngine;

namespace Game.Levels
{
    public class Level : MonoBehaviour
    {
        public Transform PlayerSpawnPoint;
        public Transform BotSpawnPoint;
        public Finish Finish;
        public Platform[] Platforms;
    }
}