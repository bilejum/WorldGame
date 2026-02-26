using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private int _mapWidth = 100;
    [SerializeField] private int _mapHeight = 100;
    [SerializeField] private float _noiseScale = 0.1f;
    [SerializeField] private float _seed = 0f;

    private void Start()
    {
        Debug.Log("MapGenerator Start: 开始生成地图");
        GenerateMap();
        Debug.Log("MapGenerator Start: 地图生成完成");
    }

    private void GenerateMap()
    {
        float seedX = Random.Range(0f, 1000f) + _seed;
        float seedY = Random.Range(0f, 1000f) + _seed;

        for (int x = 0; x < _mapWidth; x++)
        {
            for (int y = 0; y < _mapHeight; y++)
            {
                float noiseValue = Mathf.PerlinNoise((x + seedX) * _noiseScale, (y + seedY) * _noiseScale);
                TileType tileType = GetTileTypeByNoise(noiseValue);

                MapManager.Instance.MapData.SetTile(x, y, new TileData(tileType));

            }
        }
        // MapManager.Instance.MapData.PrintMap();
    }

    private TileType GetTileTypeByNoise(float noiseValue)
    {
        if (noiseValue < 0.3f)
        {
            return TileType.Water;
        }
        else if (noiseValue < 0.4f)
        {
            return TileType.Desert;
        }
        else if (noiseValue < 0.6f)
        {
            return TileType.Grass;
        }
        else
        {
            return TileType.Mountain;
        }
    }
}
