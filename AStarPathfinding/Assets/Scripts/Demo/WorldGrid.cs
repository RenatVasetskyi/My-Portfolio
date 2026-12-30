using System.Collections.Generic;
using Pathfinding;
using UnityEngine;

namespace Demo
{
    /// <summary>Builds a <see cref="NodeGrid" /> from the colliders in the scene and draws it with gizmos.</summary>
    public class WorldGrid : MonoBehaviour
    {
        [SerializeField] private Vector2 _size;
        [SerializeField] private LayerMask _unwalkableLayer;
        [SerializeField] private float _distanceBetweenNodes;
        [SerializeField] private float _nodeDiameter;

        [Tooltip("On: draw only the path. Off: draw every cell as well, which is slow on a large grid.")]
        [SerializeField] private bool _displayPathGizmos;

        private readonly List<Node> _path = new();
        private GridArea _area;
        private PathFinder _pathFinder;

        public NodeGrid Nodes { get; private set; }

        private void Awake()
        {
            _area = new GridArea(transform.position, _size, _nodeDiameter);
            Nodes = new NodeGrid(ScanObstacles());
            _pathFinder = new PathFinder(Nodes);
        }

        public bool TryFindPath(Vector3 from, Vector3 to)
        {
            return _pathFinder.TryFindPath(GetNode(from), GetNode(to), _path);
        }

        private Node GetNode(Vector3 worldPosition)
        {
            Vector2Int cell = _area.GetCell(worldPosition);
            return Nodes[cell.x, cell.y];
        }

        private bool[,] ScanObstacles()
        {
            bool[,] walkable = new bool[_area.Width, _area.Height];

            for (int x = 0; x < _area.Width; x++)
            for (int y = 0; y < _area.Height; y++)
                walkable[x, y] = !Physics.CheckSphere(_area.GetCellCenter(x, y), _nodeDiameter * 0.5f, _unwalkableLayer);

            return walkable;
        }

        private void OnDrawGizmos()
        {
            Gizmos.DrawWireCube(transform.position, new Vector3(_size.x, 1f, _size.y));

            if (Nodes == null)
                return;

            if (!_displayPathGizmos)
                DrawAllCells();

            Gizmos.color = Color.black;

            foreach (Node node in _path)
                DrawCell(node);
        }

        private void DrawAllCells()
        {
            for (int x = 0; x < Nodes.Width; x++)
            for (int y = 0; y < Nodes.Height; y++)
            {
                Gizmos.color = Nodes[x, y].Walkable ? Color.white : Color.red;
                DrawCell(Nodes[x, y]);
            }
        }

        private void DrawCell(Node node)
        {
            Gizmos.DrawCube(_area.GetCellCenter(node.GridX, node.GridY),
                Vector3.one * (_nodeDiameter - _distanceBetweenNodes));
        }
    }
}
