using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 自然物生成器 - 通用自然物生成系统
/// </summary>
public class NatureGenerator : MonoBehaviour
{
    // 自然物配置列表
    [SerializeField] private List<NatureConfig> natureConfigs = new List<NatureConfig>();
    // 随机种子
    [SerializeField] private int seed = 12345;

    private void Start()
    {
        // 订阅地图生成完成事件
        GameEvent.OnGenerateComplete.AddListener(OnMapGenerated);
    }

    private void OnMapGenerated()
    {
        GenerateNature();
    }

    /// <summary>
    /// 生成自然物
    /// </summary>
    public void GenerateNature()
    {
        // 创建自然物父对象
        MapChunkManager.Instance.CreateNatureParents();

        // 设置随机种子
        Random.InitState(seed);

        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
        {
            Debug.LogWarning("NatureGenerator: MapData is null");
            return;
        }

        // 遍历所有区块
        foreach (MapChunk chunk in mapData.mapChunks)
        {
            GenerateChunkNature(chunk);
        }

        Debug.Log($"NatureGenerator: 自然物生成完成");
    }

    /// <summary>
    /// 生成单个区块的自然物
    /// </summary>
    private void GenerateChunkNature(MapChunk chunk)
    {
        if (chunk == null) return;

        foreach (MapTile tile in chunk.tiles)
        {
            // 遍历所有自然物配置
            foreach (NatureConfig config in natureConfigs)
            {
                if (config == null || config.prefab == null) continue;

                // 检查地形是否允许
                if (!IsTileAllowed(tile, config)) continue;

                // 检查是否与同类自然物相邻
                if (config.checkNeighbours && HasNearbyNatureObject(tile, config))
                {
                    continue;
                }

                // 根据概率生成
                if (Random.value < config.spawnChance)
                {
                    SpawnNatureObject(chunk, tile, config);
                }
            }
        }
    }

    /// <summary>
    /// 检查地形是否允许生成
    /// </summary>
    private bool IsTileAllowed(MapTile tile, NatureConfig config)
    {
        if (config.allowedTiles == null || config.allowedTiles.Length == 0)
        {
            return true; // 没有限制，默认允许
        }

        foreach (TileType allowedType in config.allowedTiles)
        {
            if (tile.tileType == allowedType)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    /// 检查附近是否有同类自然物
    /// </summary>
    private bool HasNearbyNatureObject(MapTile tile, NatureConfig config)
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null) return false;

        int radius = config.neighbourRadius;

        for (int dx = -radius; dx <= radius; dx++)
        {
            for (int dy = -radius; dy <= radius; dy++)
            {
                if (dx == 0 && dy == 0) continue;

                MapTile neighbour = mapData.GetTile(tile.x + dx, tile.y + dy);
                if (neighbour != null && neighbour.hasObject)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>
    /// 生成自然物对象
    /// </summary>
    private void SpawnNatureObject(MapChunk chunk, MapTile tile, NatureConfig config)
    {
        // 通过MapManager添加自然物
        NatureObject natureObj = MapManager.Instance.AddNatureObject(
            chunk, config.type, tile.localX, tile.localY, config.prefab,
            config.yOffset, config.xOffset, config.sortingLayerName, config.sortingOrder);
        
        if (natureObj != null && natureObj.gameObject != null)
        {
            // 应用随机缩放
            float scale = Random.Range(config.minScale, config.maxScale);
            natureObj.gameObject.transform.localScale = new Vector3(scale, scale, 1f);
            natureObj.scale = scale;

            // 应用随机旋转
            float rotation = Random.Range(-config.maxRotation, config.maxRotation);
            natureObj.gameObject.transform.rotation = Quaternion.Euler(0, 0, rotation);
            natureObj.rotation = rotation;
        }

        // 标记瓦片
        tile.hasObject = true;
    }

    /// <summary>
    /// 添加自然物配置
    /// </summary>
    public void AddNatureConfig(NatureConfig config)
    {
        if (config != null)
        {
            natureConfigs.Add(config);
        }
    }

    /// <summary>
    /// 移除自然物配置
    /// </summary>
    public void RemoveNatureConfig(NatureType type)
    {
        natureConfigs.RemoveAll(c => c.type == type);
    }

    /// <summary>
    /// 设置随机种子
    /// </summary>
    public void SetSeed(int newSeed)
    {
        seed = newSeed;
    }

    /// <summary>
    /// 清除所有自然物
    /// </summary>
    public void ClearAllNature()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null) return;

        foreach (MapChunk chunk in mapData.mapChunks)
        {
            MapManager.Instance.ClearChunkNatureObjects(chunk);
        }
    }
}
