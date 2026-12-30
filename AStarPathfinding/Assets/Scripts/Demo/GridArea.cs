using UnityEngine;

namespace Demo
{
    /// <summary>Maps a flat rectangle of the world onto grid cells and back.</summary>
    public readonly struct GridArea
    {
        private readonly float _cellSize;
        private readonly Vector3 _corner;

        public int Height { get; }
        public int Width { get; }

        public GridArea(Vector3 center, Vector2 size, float cellSize)
        {
            _cellSize = cellSize;
            _corner = center - new Vector3(size.x, 0f, size.y) * 0.5f;
            Width = Mathf.RoundToInt(size.x / cellSize);
            Height = Mathf.RoundToInt(size.y / cellSize);
        }

        public Vector3 GetCellCenter(int x, int y)
        {
            return _corner + new Vector3(x + 0.5f, 0f, y + 0.5f) * _cellSize;
        }

        /// <summary>A point outside the area maps to the nearest cell on its edge.</summary>
        public Vector2Int GetCell(Vector3 worldPosition)
        {
            Vector3 offset = (worldPosition - _corner) / _cellSize;
            return new Vector2Int(
                Mathf.Clamp(Mathf.FloorToInt(offset.x), 0, Width - 1),
                Mathf.Clamp(Mathf.FloorToInt(offset.z), 0, Height - 1));
        }
    }
}
