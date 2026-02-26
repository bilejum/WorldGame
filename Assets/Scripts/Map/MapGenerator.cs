using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [SerializeField] private int _mapWidth = 100;
    [SerializeField] private int _mapHeight = 100;

    private void Start()
    {
        Debug.Log("MapGenerator Start: 开始生成地图");
        for (int x = 0; x < _mapWidth; x++)
        {
            for (int y = 0; y < _mapHeight; y++)
            {
                MapManager.Instance.MapData.SetTile(x, y, new TileData(TileType.Grass, Color.green));
            }

        }
        Debug.Log("MapGenerator Start: 地图生成完成");
        // MapManager.Instance.MapData.PrintMap();
    }
}
