using UnityEngine;

/// <summary>
/// 地形类型
/// </summary>
public enum TileType
{
    Grass,
    Water,
    Mountain,
    Desert
}

/// <summary>
/// 地图瓦片
/// </summary>
public class MapTile
{
    // 全局坐标
    public int x;
    public int y;
    // 局部坐标（相对于区块）
    public int localX;
    public int localY;
    // 地形类型
    public TileType tileType;
    // 所属区块
    public MapChunk chunk;
    // 区域
    public MapRegion region;
    // 是否已检查
    public bool isChecked = false;
    // 是否有物体
    public bool hasObject = false;

    /// <summary>
    /// 获取四个方向的邻居瓦片
    /// </summary>
    public MapTile[] GetNeighbours()
    {
        MapTile[] neighbours = new MapTile[4];
        MapData mapData = MapManager.Instance.MapData;

        neighbours[0] = mapData.GetTile(x - 1, y); // 左
        neighbours[1] = mapData.GetTile(x + 1, y); // 右
        neighbours[2] = mapData.GetTile(x, y - 1); // 下
        neighbours[3] = mapData.GetTile(x, y + 1); // 上

        return neighbours;
    }

    /// <summary>
    /// 获取所有方向的邻居瓦片（包括对角线）
    /// </summary>
    public MapTile[] GetNeighboursAll()
    {
        MapTile[] neighbours = new MapTile[8];
        MapData mapData = MapManager.Instance.MapData;

        neighbours[0] = mapData.GetTile(x - 1, y);     // 左
        neighbours[1] = mapData.GetTile(x + 1, y);     // 右
        neighbours[2] = mapData.GetTile(x, y - 1);     // 下
        neighbours[3] = mapData.GetTile(x, y + 1);     // 上
        neighbours[4] = mapData.GetTile(x - 1, y - 1);  // 左下
        neighbours[5] = mapData.GetTile(x - 1, y + 1);  // 左上
        neighbours[6] = mapData.GetTile(x + 1, y - 1);  // 右下
        neighbours[7] = mapData.GetTile(x + 1, y + 1); // 右上

        return neighbours;
    }
}
