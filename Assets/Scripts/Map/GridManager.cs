using UnityEngine;
using System.Collections.Generic;

namespace MapSystem
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField]
        private int _gridWidth = 30;

        [SerializeField]
        private int _gridHeight = 40;

        [SerializeField]
        private GameObject _floorPrefab;

        [SerializeField]
        private GameObject _wallPrefab;


        private TileType[,] _grid;

        public enum TileType
        {
            Floor,
            Wall,
        }

        // Text-based map representation (30x40 Chase & Hide Arena)
        // '#' = Wall, '.' = Floor
        private readonly string[] _mapLayout = new string[]
        {
            "##############################",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#..........#",
            "#.....#.....#.....#..........#",
            "#.....#.....#.....#.....#....#",
            "#.####.#####.#####.#####.###.#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.####.#####.#####.#####.###.#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#...........#....#",
            "#.....#.....#...........#....#",
            "#.####.#####.#####.#####.###.#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.####.#####.#####.#####.###.#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#......#####.#####.###....##.#",
            "#.....#.....#.....#..........#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.####.#####.#####.#####.###.#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#.....#.....#....#",
            "#.....#.....#...........#....#",
            "#.####.#####.#####.#####.###.#",
            "#.....#.....#.....#..........#",
            "#.....#.....#.....#..........#",
            "#.....#.....#.....#.....#....#",
            "##############################"
        };

        private void Start()
        {
            InitializeGrid();
            LoadMapFromText();
            GenerateMap();
        }

        private void InitializeGrid()
        {
            _grid = new TileType[_gridWidth, _gridHeight];
        }

        private void LoadMapFromText()
        {
            // Ensure map dimensions match grid dimensions
            if (_mapLayout.Length != _gridHeight)
            {
                Debug.LogWarning($"Map height ({_mapLayout.Length}) doesn't match grid height ({_gridHeight})");
                return;
            }

            // Load each row from the text map
            for (int z = 0; z < _gridHeight && z < _mapLayout.Length; z++)
            {
                string row = _mapLayout[z];

                if (row.Length != _gridWidth)
                {
                    Debug.LogWarning($"Map row {z} width ({row.Length}) doesn't match grid width ({_gridWidth})");
                }

                for (int x = 0; x < _gridWidth && x < row.Length; x++)
                {
                    // Flip z because text is read top-to-bottom but Unity z-axis goes bottom-to-top
                    int flippedZ = _gridHeight - 1 - z;

                    if (row[x] == '#')
                    {
                        SetTile(x, flippedZ, TileType.Wall);
                    }
                    else
                    {
                        SetTile(x, flippedZ, TileType.Floor);
                    }
                }
            }

            Debug.Log($"Map loaded: {_gridWidth}x{_gridHeight} arena");
        }

        private void GenerateMap()
        {
            // Instantiate all floor and wall tiles
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int z = 0; z < _gridHeight; z++)
                {
                    // Always spawn floor prefab
                    Vector3 position = new Vector3(x, 0, z);
                    Instantiate(_floorPrefab, position, Quaternion.identity, transform);

                    // Spawn wall if grid cell is wall
                    if (_grid[x, z] == TileType.Wall)
                    {
                        Vector3 wallPosition = new Vector3(x, 1, z);
                        Instantiate(_wallPrefab, wallPosition, Quaternion.identity, transform);
                    }
                }
            }

        }

 
        public void SetTile(int x, int z, TileType tileType)
        {
            if (x >= 0 && x < _gridWidth && z >= 0 && z < _gridHeight)
            {
                _grid[x, z] = tileType;
            }
        }

        public TileType GetTile(int x, int z)
        {
            if (x >= 0 && x < _gridWidth && z >= 0 && z < _gridHeight)
            {
                return _grid[x, z];
            }
            return TileType.Wall;
        }
    }
}
