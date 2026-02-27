using System.Collections.Generic;

/// <summary>
/// 地图区域（同一地形类型的连续瓦片集合）
/// </summary>
public class MapRegion
{
    // 区域ID
    public int id;
    // 地形类型
    public TileType type;
    // 所属区块
    public MapChunk chunk;
    // 瓦片列表
    public List<MapTile> tiles = new List<MapTile>();

    /// <summary>
    /// 获取区域大小
    /// </summary>
    public int Count
    {
        get { return tiles.Count; }
    }
}
