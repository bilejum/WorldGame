using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    // 地图宽度
    [SerializeField] private int _mapWidth = 100;
    // 地图高度
    [SerializeField] private int _mapHeight = 100;
    // 地图渲染器引用
    [SerializeField] private MapRender _mapRender;

    private void Start()
    {
        // 初始化地图数据
        MapManager.Instance.MapData.Initialize(_mapWidth, _mapHeight);

        // 生成地图数据
        for (int x = 0; x < _mapWidth; x++)
        {
            for (int y = 0; y < _mapHeight; y++)
            {
                MapManager.Instance.MapData.SetTile(x, y, new TileData(TileType.Grass));
            }
        }

        // 渲染地图
        if (_mapRender != null)
        {
            _mapRender.RenderMap(_mapWidth, _mapHeight, MapManager.Instance.MapData);
        }
    }
}
