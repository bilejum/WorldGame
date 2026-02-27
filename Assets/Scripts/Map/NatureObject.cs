using UnityEngine;

/// <summary>
/// 自然物类型
/// </summary>
public enum NatureType
{
    Tree,
    Grass,
    Rock,
    Flower,
    Bush
}

/// <summary>
/// 自然物 - 用于存储生成的自然物体数据
/// </summary>
public class NatureObject
{
    // 自然物类型
    public NatureType type;
    // 位置
    public int x;
    public int y;
    // 对应的瓦片
    public MapTile tile;
    // 游戏对象引用
    public GameObject gameObject;
    // 缩放
    public float scale = 1f;
    // 旋转
    public float rotation = 0f;

    public NatureObject(NatureType type, int x, int y, MapTile tile)
    {
        this.type = type;
        this.x = x;
        this.y = y;
        this.tile = tile;
    }
}

/// <summary>
/// 自然物配置
/// </summary>
[System.Serializable]
public class NatureConfig
{
    // 自然物类型
    public NatureType type;
    // 预制体
    public GameObject prefab;
    // 生成概率 (0-1)
    [Range(0f, 1f)]
    public float spawnChance = 0.1f;
    // 最小缩放
    public float minScale = 0.8f;
    // 最大缩放
    public float maxScale = 1.2f;
    // 最大旋转角度
    public float maxRotation = 15f;
    // X轴偏移
    public float xOffset = 0f;

    // Y轴偏移
    public float yOffset = 0f;
    // Sorting Layer名称
    public string sortingLayerName = "Default";
    // Sorting Order
    public int sortingOrder = 0;
    // 允许生成的地形类型
    public TileType[] allowedTiles;
    // 邻居检测（避免与同类自然物相邻）
    public bool checkNeighbours = true;
    // 邻居检测半径
    public int neighbourRadius = 1;
}
