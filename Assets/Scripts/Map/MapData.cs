using System.Collections;
using UnityEngine;

/// <summary>
/// Mapdata用于储存地图数据
/// </summary>
public class MapData : MonoBehaviour
{
    // 地图宽度
    public int mapWidth = 100;
    // 地图高度
    public int mapHeight = 100;
    // 使用一维数组存储地块数据，性能更高
    public TileData[] tileDataArray;

    /// <summary>
    /// 初始化地图数据
    /// </summary>
    public void Initialize(int width, int height)
    {
        mapWidth = width;
        mapHeight = height;
        tileDataArray = new TileData[width * height];
    }

    /// <summary>
    /// 设置指定位置的地块数据
    /// </summary>
    /// <param name="x">X坐标</param>
    /// <param name="y">Y坐标</param>
    /// <param name="tileData">地块数据</param>
    public void SetTile(int x, int y, TileData tileData)
    {
        int index = y * mapWidth + x;
        if (index >= 0 && index < tileDataArray.Length)
        {
            tileDataArray[index] = tileData;
        }
    }

    /// <summary>
    /// 获取指定位置的地块数据
    /// </summary>
    /// <param name="x">X坐标</param>
    /// <param name="y">Y坐标</param>
    /// <returns>地块数据</returns>
    public TileData GetTile(int x, int y)
    {
        int index = y * mapWidth + x;
        if (index >= 0 && index < tileDataArray.Length)
        {
            return tileDataArray[index];
        }
        return new TileData(TileType.Grass);
    }

    /// <summary>
    /// 获取地块颜色
    /// </summary>
    public Color GetTileColor(int x, int y)
    {
        TileData tile = GetTile(x, y);
        return GetColorByType(tile.GetTileType());
    }

    /// <summary>
    /// 根据地块类型获取颜色
    /// </summary>
    public Color GetColorByType(TileType tileType)
    {
        switch (tileType)
        {
            case TileType.Grass:
                return Color.green;
            case TileType.Water:
                return Color.blue;
            case TileType.Mountain:
                return Color.gray;
            case TileType.Desert:
                return new Color(1f, 0.9f, 0.5f);
            default:
                return Color.white;
        }
    }

    /// <summary>
    /// 打印地图用于测试
    /// </summary>
    public void PrintMap()
    {
        Debug.Log("========== 地图数据 ==========");
        for (int y = 0; y < mapHeight; y++)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                TileData tile = GetTile(x, y);
                Debug.Log($"位置: ({x}, {y}) - 类型: {tile.GetTileType()}");
            }
        }
        Debug.Log($"总计地块数量: {tileDataArray.Length}");
        Debug.Log("==============================");
    }
}
