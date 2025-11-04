using UnityEngine;
using System.Collections.Generic;

namespace MapSystem
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField]
        private int _gridWidth = 40;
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
            Wall
        }

        // Wall cluster positions
        private List<WallCluster> _wallClusters = new List<WallCluster>
        {
            // Left side clusters
            new WallCluster(4, 6, 4, 6),
            new WallCluster(4, 16, 4, 6),
            new WallCluster(4, 28, 4, 4),

            // Center-left clusters
            new WallCluster(12, 4, 4, 4),
            new WallCluster(12, 14, 6, 4),
            new WallCluster(12, 24, 4, 6),

            // Center clusters
            new WallCluster(20, 8, 4, 6),
            new WallCluster(20, 20, 4, 4),
            new WallCluster(20, 30, 4, 4),

            // Center-right clusters
            new WallCluster(28, 4, 4, 4),
            new WallCluster(28, 12, 6, 6),
            new WallCluster(28, 26, 4, 4),

            // Right side clusters
            new WallCluster(36, 6, 2, 6),
            new WallCluster(36, 18, 2, 4),
            new WallCluster(36, 28, 2, 6)
        };


        private void Start()
        {
            InitializeGrid();
            CreateFloor();
            CreateBorderWalls();
            ApplyWallClusters();
            GenerateMap();
        }

        private void InitializeGrid()
        {
            _grid = new TileType[_gridWidth, _gridHeight];
        }

        private void CreateFloor()
        {
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int z = 0; z < _gridHeight; z++)
                {
                    SetTile(x, z, TileType.Floor);
                }
            }
        }

        private void CreateBorderWalls()
        {
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int z = 0; z < _gridHeight; z++)
                {
                    if (x == 0 || z == 0 || x == _gridWidth - 1 || z == _gridHeight - 1)
                    {
                        SetTile(x, z, TileType.Wall);
                    }
                }
            }
        }

        // Apply wall clusters instead of repeating pattern
        private void ApplyWallClusters()
        {
            foreach (WallCluster cluster in _wallClusters)
            {
                for (int x = cluster.x; x < cluster.x + cluster.width; x++)
                {
                    for (int z = cluster.z; z < cluster.z + cluster.height; z++)
                    {
                        SetTile(x, z, TileType.Wall);
                    }
                }
            }
        }

        private void GenerateMap()
        {
            for (int x = 0; x < _gridWidth; x++)
            {
                for (int z = 0; z < _gridHeight; z++)
                {
                    Vector3 position = new Vector3(x, 0, z);

                    Instantiate(_floorPrefab, position, Quaternion.identity, transform);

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
    }
}
