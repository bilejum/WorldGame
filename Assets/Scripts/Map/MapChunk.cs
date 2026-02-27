using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 地图区块类
/// </summary>
public class MapChunk
{
    // 区块ID
    public int id;
    // 区块坐标
    public int x;
    public int y;
    // 瓦片列表
    public List<MapTile> tiles = new List<MapTile>();
    // 区域列表
    public List<MapRegion> regions = new List<MapRegion>();
    // 邻居区块
    public MapChunk chunkLeft;
    public MapChunk chunkRight;
    public MapChunk chunkUp;
    public MapChunk chunkDown;
    public List<MapChunk> neighbours = new List<MapChunk>();
    public List<MapChunk> neighboursAll = new List<MapChunk>();
    // 自然物列表
    public List<NatureObject> natureObjects = new List<NatureObject>();
    // 自然物父对象Transform
    public Transform natureParent;
    // 是否在地图边缘
    public bool worldEdge = false;
    // 是否需要更新
    public bool dirtyRegions = false;

    /// <summary>
    /// 添加瓦片到区块
    /// </summary>
    public void AddTile(MapTile tile, int localX, int localY)
    {
        tile.chunk = this;
        tile.localX = localX;
        tile.localY = localY;
        tiles.Add(tile);
    }

    /// <summary>
    /// 添加邻居区块
    /// </summary>
    public void AddNeighbour(MapChunk neighbour, TileDirection direction, bool diagonal = false)
    {
        if (neighbour == null)
        {
            worldEdge = true;
            return;
        }

        if (!diagonal)
        {
            neighbours.Add(neighbour);
        }
        neighboursAll.Add(neighbour);

        switch (direction)
        {
            case TileDirection.Left:
                chunkLeft = neighbour;
                break;
            case TileDirection.Right:
                chunkRight = neighbour;
                break;
            case TileDirection.Up:
                chunkUp = neighbour;
                break;
            case TileDirection.Down:
                chunkDown = neighbour;
                break;
        }
    }

    /// <summary>
    /// 计算区域
    /// </summary>
    public void CalculateRegions()
    {
        dirtyRegions = false;
        regions.Clear();

        // 重置瓦片状态
        foreach (MapTile tile in tiles)
        {
            tile.isChecked = false;
            tile.region = null;
        }

        // 遍历瓦片，使用BFS创建区域
        foreach (MapTile tile in tiles)
        {
            if (tile.region == null)
            {
                MapRegion region = new MapRegion();
                region.type = tile.tileType;
                region.chunk = this;
                CreateRegion(tile, region);
                if (region.tiles.Count > 0)
                {
                    regions.Add(region);
                }
            }
        }
    }

    /// <summary>
    /// 创建区域（BFS）
    /// </summary>
    private void CreateRegion(MapTile startTile, MapRegion region)
    {
        Queue<MapTile> queue = new Queue<MapTile>();
        queue.Enqueue(startTile);
        startTile.isChecked = true;
        startTile.region = region;
        region.tiles.Add(startTile);

        while (queue.Count > 0)
        {
            MapTile current = queue.Dequeue();

            // 检查四个方向的邻居
            MapTile[] neighbours = current.GetNeighbours();
            for (int i = 0; i < neighbours.Length; i++)
            {
                MapTile neighbour = neighbours[i];
                if (neighbour != null && !neighbour.isChecked && neighbour.chunk == this && neighbour.tileType == current.tileType)
                {
                    neighbour.isChecked = true;
                    neighbour.region = region;
                    region.tiles.Add(neighbour);
                    queue.Enqueue(neighbour);
                }
            }
        }
    }
}

/// <summary>
/// 区块方向
/// </summary>
public enum TileDirection
{
    Null,
    Left,
    Right,
    Up,
    Down
}
