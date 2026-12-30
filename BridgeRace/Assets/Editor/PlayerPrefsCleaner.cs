using UnityEditor;
using UnityEngine;

namespace EditorExtensions
{
    public static class PlayerPrefsCleaner
    {
        [MenuItem("Tools/Clear PlayerPrefs")]
        private static void Clean()
        {
            PlayerPrefs.DeleteAll();
        }
    }
}
