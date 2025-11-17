using UnityEngine;
using System.Collections.Generic;

namespace MapSystem
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField]
        private int _gridWidth = 30;

        [SerializeField]
        private int _gridHeight = 30;

        private TileType[,] _grid;

        public enum TileType
        {
            Empty,
            Wall,
            Table,
            Weapon
        }

        private void Start()
        {
            InitializeGrid();
        }

        private void InitializeGrid()
        {
            _grid = new TileType[_gridWidth, _gridHeight];

            for (int x = 0; x < _gridWidth; x++)
            {
                for (int z = 0; z < _gridHeight; z++)
                {
                    _grid[x, z] = TileType.Empty;
                }
            }
        }

        public void SetTile(int x, int z, TileType type)
        {
            if (x >= 0 && x < _gridWidth && z >= 0 && z < _gridHeight)
            {
                _grid[x, z] = type;
            }
        }

        public TileType GetTile(int x, int z)
        {
            if (x >= 0 && x < _gridWidth && z >= 0 && z < _gridHeight)
            {
                return _grid[x, z];
            }
            return TileType.Empty;
        }
    }
}
