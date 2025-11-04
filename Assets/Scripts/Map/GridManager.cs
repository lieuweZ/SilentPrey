using UnityEngine;
using System.Collections.Generic;

namespace MapSystem
{
    public class GridManager : MonoBehaviour
    {
        [SerializeField]
        private int _gridWidth = 20;
        [SerializeField]
        private int _gridHeight = 20;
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
            new WallCluster(2, 3, 2, 3),
            new WallCluster(2, 8, 2, 3),
            new WallCluster(2, 14, 2, 2),
            
            // Center-left clusters
            new WallCluster(6, 2, 2, 2),
            new WallCluster(6, 7, 3, 2),
            new WallCluster(6, 12, 2, 3),
            
            // Center clusters
            new WallCluster(10, 4, 2, 3),
            new WallCluster(10, 10, 2, 2),
            new WallCluster(10, 15, 2, 2),
            
            // Center-right clusters
            new WallCluster(14, 2, 2, 2),
            new WallCluster(14, 6, 3, 3),
            new WallCluster(14, 13, 2, 2),
            
            // Right side clusters
            new WallCluster(18, 3, 1, 3),
            new WallCluster(18, 9, 1, 2),
            new WallCluster(18, 14, 1, 3)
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
