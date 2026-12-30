using UnityEngine;

namespace Demo
{
    /// <summary>Searches again whenever the start or the end moves: drag either one in the Scene view to see it.</summary>
    public class PathFindingDemo : MonoBehaviour
    {
        [SerializeField] private WorldGrid _grid;
        [SerializeField] private Transform _start;
        [SerializeField] private Transform _end;

        private void Update()
        {
            if (!_start.hasChanged && !_end.hasChanged)
                return;

            _start.hasChanged = false;
            _end.hasChanged = false;
            _grid.TryFindPath(_start.position, _end.position);
        }
    }
}
