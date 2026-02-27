using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 地图数据管理
/// </summary>
public class MapData : MonoBehaviour
{
    // 地图宽度
    public int mapWidth;
    // 地图高度
    public int mapHeight;


    /// <summary>
    /// 瓦片像素大小
    /// </summary>
    public float tileSize = 8f;

    /// <summary>
    /// 地图中心点
    /// </summary>
    public Vector3 mapCenter;


    // 地图数据字典
    public Dictionary<Vector2Int, MapTile> mapDataDic = new Dictionary<Vector2Int, MapTile>();
    


    // 区块大小（8x8瓦片）
    public const int CHUNK_SIZE = 8;
    // 区块网格
    public MapChunk[,] chunkGrid;
    // 区块列表
    public List<MapChunk> mapChunks = new List<MapChunk>();
    // 区块数量
    public int chunkCountX;
    public int chunkCountY;

    private void Awake()
    {
        EnsureInitialized();
    }

    /// <summary>
    /// 确保字典已初始化
    /// </summary>
    public void EnsureInitialized()
    {
        if (mapDataDic == null)
        {
            mapDataDic = new Dictionary<Vector2Int, MapTile>();
        }
    }

    /// <summary>
    /// 初始化地图
    /// </summary>
    public void Initialize(int width, int height)
    {
        mapWidth = width;
        mapHeight = height;
        mapCenter = new Vector3(mapWidth / 2f, mapHeight / 2f, 0f);
        EnsureInitialized();
        mapDataDic.Clear();
    }

    /// <summary>
    /// 初始化区块系统
    /// </summary>
    public void InitializeChunks()
    {
        // 计算区块数量
        chunkCountX = Mathf.CeilToInt((float)mapWidth / CHUNK_SIZE);
        chunkCountY = Mathf.CeilToInt((float)mapHeight / CHUNK_SIZE);

        // 创建区块数组
        chunkGrid = new MapChunk[chunkCountX, chunkCountY];
        mapChunks.Clear();

        // 创建所有区块
        int id = 0;
        for (int y = 0; y < chunkCountY; y++)
        {
            for (int x = 0; x < chunkCountX; x++)
            {
                MapChunk chunk = new MapChunk();
                chunk.id = id++;
                chunk.x = x;
                chunk.y = y;

                chunkGrid[x, y] = chunk;
                mapChunks.Add(chunk);

                // 填充区块瓦片
                FillChunk(chunk);
            }
        }

        Debug.Log($"MapData: 区块系统初始化完成: {chunkCountX}x{chunkCountY} = {mapChunks.Count} 个区块");
    }

    /// <summary>
    /// 填充区块瓦片
    /// </summary>
    private void FillChunk(MapChunk chunk)
    {
        int startX = chunk.x * CHUNK_SIZE;
        int startY = chunk.y * CHUNK_SIZE;

        for (int y = 0; y < CHUNK_SIZE; y++)
        {
            for (int x = 0; x < CHUNK_SIZE; x++)
            {
                int worldX = startX + x;
                int worldY = startY + y;

                // 检查是否超出地图范围
                if (worldX >= mapWidth || worldY >= mapHeight)
                    continue;

                // 从mapDataDic获取瓦片
                MapTile tile = GetTile(worldX, worldY);
                if (tile != null)
                {
                    chunk.AddTile(tile, x, y);
                }
            }
        }
    }

    /// <summary>
    /// 获取指定坐标的区块
    /// </summary>
    public MapChunk GetChunk(int x, int y)
    {
        if (chunkGrid == null || x < 0 || x >= chunkCountX || y < 0 || y >= chunkCountY)
            return null;
        return chunkGrid[x, y];
    }

    /// <summary>
    /// 根据瓦片坐标获取所属区块
    /// </summary>
    public MapChunk GetChunkByTile(int tileX, int tileY)
    {
        int chunkX = tileX / CHUNK_SIZE;
        int chunkY = tileY / CHUNK_SIZE;
        return GetChunk(chunkX, chunkY);
    }

    /// <summary>
    /// 设置地块
    /// </summary>
    public void SetTile(int x, int y, TileType tileType)
    {
        EnsureInitialized();

        Vector2Int key = new Vector2Int(x, y);
        MapTile tile;

        if (mapDataDic.ContainsKey(key))
        {
            tile = mapDataDic[key];
            tile.tileType = tileType;
        }
        else
        {
            tile = new MapTile();
            tile.x = x;
            tile.y = y;
            tile.tileType = tileType;
            mapDataDic.Add(key, tile);
        }

        // 标记区块需要更新
        if (MapChunkManager.Instance != null)
        {
            MapChunkManager.Instance.MarkChunkDirty(x, y);
        }
    }

    /// <summary>
    /// 获取地块
    /// </summary>
    public MapTile GetTile(int x, int y)
    {
        EnsureInitialized();

        Vector2Int key = new Vector2Int(x, y);
        if (mapDataDic.ContainsKey(key))
        {
            return mapDataDic[key];
        }
        return null;
    }

    /// <summary>
    /// 打印地图（测试用）
    /// </summary>
    public void PrintMap()
    {
        string mapString = "";
        for (int y = mapHeight - 1; y >= 0; y--)
        {
            for (int x = 0; x < mapWidth; x++)
            {
                MapTile tile = GetTile(x, y);
                if (tile != null)
                {
                    mapString += GetTileTypeChar(tile.tileType);
                }
                else
                {
                    mapString += "?";
                }
            }
            mapString += "\n";
        }
        Debug.Log(mapString);
    }

    /// <summary>
    /// 获取地形类型的字符表示
    /// </summary>
    private string GetTileTypeChar(TileType type)
    {
        switch (type)
        {
            case TileType.Water:
                return "~";
            case TileType.Desert:
                return ".";
            case TileType.Grass:
                return "#";
            case TileType.Mountain:
                return "M";
            default:
                return "?";
        }
    }
}
