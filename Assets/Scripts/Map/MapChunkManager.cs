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

        Debug.Log("MapChunkManager: 区域计算完成");
    }

    /// <summary>
    /// 为所有区块创建自然物父对象
    /// </summary>
    public void CreateNatureParents()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
            return;

        foreach (MapChunk chunk in mapData.mapChunks)
        {
            GameObject natureObj = new GameObject($"Nature_Chunk_{chunk.x}_{chunk.y}");
            chunk.natureParent = natureObj.transform;
        }

        Debug.Log("MapChunkManager: 自然物父对象创建完成");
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
}
