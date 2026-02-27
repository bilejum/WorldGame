using UnityEngine;

/// <summary>
/// 地图生成器
/// </summary>
public class MapGenerator : MonoBehaviour
{
    [SerializeField] private int _mapWidth = 100; // 地图宽度
    [SerializeField] private int _mapHeight = 100; // 地图高度
    [SerializeField] private float _perlinScale = 5f; // Perlin噪声缩放
    [SerializeField] private float _seed = 0f; // 随机种子
    [SerializeField] private bool _useMainPerlin = true; // 主Perlin噪声
    [SerializeField] private bool _usePerlinStage2 = true; // 第二层Perlin噪声
    [SerializeField] private bool _usePerlinStage3 = true; // 第三层Perlin噪声
    [SerializeField] private bool _useRoundEdge = true; // 圆形边缘渐变

    private void Start()
    {
        Debug.Log("MapGenerator Start: 开始生成地图");
        
        // 初始化MapData
        MapManager.Instance.MapData.Initialize(_mapWidth, _mapHeight);
        
        // 生成地图
        GenerateMap();
        
        // 初始化区块系统
        MapChunkManager.Instance.Initialize();
        
        // 计算区域
        MapChunkManager.Instance.CalculateAllRegions();
        
        Debug.Log("MapGenerator Start: 地图生成完成");

        // 广播地图生成完成事件
        GameEvent.OnGenerateComplete.Invoke();
    }

    /// <summary>
    /// 生成地图
    /// </summary>
    private void GenerateMap()
    {
        // 计算随机偏移
        float seedX = Random.Range(0, 15000) + _seed;
        float seedY = Random.Range(0, 15000) + _seed;
        
        // 计算宽高比
        float widthRatio = 1f;
        float heightRatio = 1f;
        if (_mapWidth > _mapHeight)
        {
            widthRatio = (float)(_mapWidth / _mapHeight);
        }
        else
        {
            heightRatio = (float)(_mapHeight / _mapWidth);
        }

        // 遍历每个格子
        for (int x = 0; x < _mapWidth; x++)
        {
            for (int y = 0; y < _mapHeight; y++)
            {
                float height = 0f;

                // 第一层：主Perlin噪声（低频）
                if (_useMainPerlin)
                {
                    height += GetPerlinNoise(x, y, seedX, seedY, 1f, _perlinScale, widthRatio, heightRatio);
                }

                // 第二层：细节噪声（中频，减法模式）
                if (_usePerlinStage2)
                {
                    float seedX2 = Random.Range(0, 10000);
                    float seedY2 = Random.Range(0, 10000);
                    height -= GetPerlinNoise(x, y, seedX2, seedY2, 0.2f, _perlinScale * 4f, widthRatio, heightRatio);
                }

                // 第三层：微调噪声（高频，减法模式）
                if (_usePerlinStage3)
                {
                    float seedX3 = Random.Range(0, 10000);
                    float seedY3 = Random.Range(0, 10000);
                    height -= GetPerlinNoise(x, y, seedX3, seedY3, 0.1f, _perlinScale * 10f, widthRatio, heightRatio);
                }

                // 应用圆形边缘渐变
                if (_useRoundEdge)
                {
                    height = ApplyRoundEdgeGradient(x, y, height);
                }

                // 根据高度获取地形类型
                TileType tileType = GetTileTypeByHeight(height);

                // 设置地块数据
                MapManager.Instance.MapData.SetTile(x, y, tileType);
            }
        }
    }

    /// <summary>
    /// 获取Perlin噪声值
    /// </summary>
    private float GetPerlinNoise(int x, int y, float seedX, float seedY, float alphaMod, float scaleMod, float widthRatio, float heightRatio)
    {
        float alpha = 255f * alphaMod;
        
        float nx = (seedX + x) / _mapWidth;
        float ny = (seedY + y) / _mapHeight;
        
        int value = (int)(Mathf.PerlinNoise(nx * scaleMod * widthRatio, ny * scaleMod * heightRatio) * alpha);
        
        return (float)value / 255f;
    }

    /// <summary>
    /// 应用圆形边缘渐变
    /// </summary>
    private float ApplyRoundEdgeGradient(int x, int y, float height)
    {
        float centerX = _mapWidth / 2f;
        float centerY = _mapHeight / 2f;
        
        // 外圈半径和内圈半径
        float outerRadius = (_mapWidth / 2) * 0.99f;
        float innerRadius = (_mapWidth / 2) * 0.85f;
        float gradientWidth = outerRadius - innerRadius;
        
        // 计算到中心的距离
        float dx = x - centerX;
        float dy = y - centerY;
        float dist = Mathf.Sqrt(dx * dx + dy * dy);
        
        // 超出外圈的直接设为0（海洋）
        if (dist > outerRadius)
        {
            return 0f;
        }
        
        // 在渐变区域内，根据距离衰减高度
        if (dist < outerRadius && dist > innerRadius)
        {
            float factor = (outerRadius - dist) / gradientWidth;
            height = height * factor;
        }
        
        return height;
    }

    /// <summary>
    /// 根据高度获取地形类型
    /// </summary>
    private TileType GetTileTypeByHeight(float height)
    {
        if (height < 0.2f)
        {
            return TileType.Water;
        }
        else if (height < 0.3f)
        {
            return TileType.Desert;
        }
        else if (height < 0.5f)
        {
            return TileType.Grass;
        }
        else
        {
            return TileType.Mountain;
        }
    }
}
