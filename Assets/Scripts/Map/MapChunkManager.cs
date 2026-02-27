using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 地图区块管理器
/// </summary>
public class MapChunkManager : MonoBehaviour
{
    // 单例
    public static MapChunkManager Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    /// <summary>
    /// 初始化区块系统
    /// </summary>
    public void Initialize()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
        {
            Debug.LogError("MapChunkManager: MapData is null");
            return;
        }

        // 初始化区块
        mapData.InitializeChunks();
        
        // 生成邻居关系
        GenerateNeighbours();

        Debug.Log("MapChunkManager: 区块系统初始化完成");
    }

    /// <summary>
    /// 生成邻居关系
    /// </summary>
    private void GenerateNeighbours()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
            return;

        foreach (MapChunk chunk in mapData.mapChunks)
        {
            // 获取四个方向的邻居
            MapChunk left = mapData.GetChunk(chunk.x - 1, chunk.y);
            MapChunk right = mapData.GetChunk(chunk.x + 1, chunk.y);
            MapChunk up = mapData.GetChunk(chunk.x, chunk.y + 1);
            MapChunk down = mapData.GetChunk(chunk.x, chunk.y - 1);

            // 添加邻居
            chunk.AddNeighbour(left, TileDirection.Left, false);
            chunk.AddNeighbour(right, TileDirection.Right, false);
            chunk.AddNeighbour(up, TileDirection.Up, false);
            chunk.AddNeighbour(down, TileDirection.Down, false);

            // 添加对角线邻居
            chunk.AddNeighbour(mapData.GetChunk(chunk.x - 1, chunk.y - 1), TileDirection.Null, true);
            chunk.AddNeighbour(mapData.GetChunk(chunk.x - 1, chunk.y + 1), TileDirection.Null, true);
            chunk.AddNeighbour(mapData.GetChunk(chunk.x + 1, chunk.y - 1), TileDirection.Null, true);
            chunk.AddNeighbour(mapData.GetChunk(chunk.x + 1, chunk.y + 1), TileDirection.Null, true);
        }
    }

    /// <summary>
    /// 计算所有区块的区域
    /// </summary>
    public void CalculateAllRegions()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
            return;

        foreach (MapChunk chunk in mapData.mapChunks)
        {
            chunk.CalculateRegions();
        }
    }

    /// <summary>
    /// 标记区块需要更新
    /// </summary>
    public void MarkChunkDirty(int tileX, int tileY)
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
            return;

        MapChunk chunk = mapData.GetChunkByTile(tileX, tileY);
        if (chunk != null)
        {
            chunk.dirtyRegions = true;
        }
    }

    /// <summary>
    /// 获取指定区块范围内的所有区块
    /// </summary>
    public List<MapChunk> GetChunksInRange(int centerX, int centerY, int range)
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
            return new List<MapChunk>();

        List<MapChunk> result = new List<MapChunk>();

        int startChunkX = Mathf.Max(0, centerX / MapData.CHUNK_SIZE - range);
        int endChunkX = Mathf.Min(mapData.chunkCountX - 1, centerX / MapData.CHUNK_SIZE + range);
        int startChunkY = Mathf.Max(0, centerY / MapData.CHUNK_SIZE - range);
        int endChunkY = Mathf.Min(mapData.chunkCountY - 1, centerY / MapData.CHUNK_SIZE + range);

        for (int y = startChunkY; y <= endChunkY; y++)
        {
            for (int x = startChunkX; x <= endChunkX; x++)
            {
                MapChunk chunk = mapData.GetChunk(x, y);
                if (chunk != null)
                {
                    result.Add(chunk);
                }
            }
        }

        return result;
    }
}
