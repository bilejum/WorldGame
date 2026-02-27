using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 瓦片高亮器 - 负责处理瓦片悬停高亮效果
/// </summary>
public class TileHighlighter : MonoBehaviour
{
    // 高亮是否启用
    [SerializeField] private bool isEnabled = false;
    // 高亮方块对象
    private GameObject highlightObj;
    // 高亮渲染器
    private SpriteRenderer highlightSprite;
    // 高亮颜色
    private Color highlightColor = new Color(1f, 1f, 1f, 0.5f);
    // Tilemap引用
    private Tilemap tilemap;
    // 主相机引用
    private Camera mainCamera;

    /// <summary>
    /// 初始化高亮器
    /// </summary>
    public void Initialize(Tilemap tilemap, Camera camera)
    {
        this.tilemap = tilemap;
        this.mainCamera = camera;
        CreateHighlightObject();
    }

    private void Start()
    {
        // 如果没有初始化过，自动初始化
        if (highlightObj == null && tilemap == null)
        {
            Tilemap[] tilemaps = FindObjectsOfType<Tilemap>();
            foreach (var t in tilemaps)
            {
                if (t.gameObject.name.Contains("Tilemap"))
                {
                    tilemap = t;
                    break;
                }
            }
            mainCamera = Camera.main;
            CreateHighlightObject();
        }
    }

    /// <summary>
    /// 开启/关闭高亮功能
    /// </summary>
    public void SetEnabled(bool enabled)
    {
        isEnabled = enabled;
        if (highlightObj != null)
        {
            highlightObj.SetActive(enabled);
        }
    }

    /// <summary>
    /// 设置高亮颜色
    /// </summary>
    public void SetHighlightColor(Color color)
    {
        highlightColor = color;
        if (highlightSprite != null)
        {
            highlightSprite.color = color;
        }
    }

    /// <summary>
    /// 更新高亮位置（每帧调用）
    /// </summary>
    public void UpdateHighlight()
    {
        if (!isEnabled || highlightObj == null || tilemap == null || mainCamera == null)
            return;

        // 获取MapData
        MapData mapData = MapManager.Instance?.MapData;

        // 获取鼠标世界坐标
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -mainCamera.transform.position.z;
        Vector3 worldPos = mainCamera.ScreenToWorldPoint(mousePos);

        // 转换为瓦片坐标
        Vector3Int tilePos = tilemap.WorldToCell(worldPos);

        // 检查是否在有效范围内
        if (mapData == null || tilePos.x < 0 || tilePos.x >= mapData.mapWidth || tilePos.y < 0 || tilePos.y >= mapData.mapHeight)
        {
            highlightObj.SetActive(false);
            return;
        }

        // 获取瓦片中心世界坐标
        Vector3 cellCenter = tilemap.GetCellCenterWorld(tilePos);

        // 更新高亮位置
        highlightObj.transform.position = new Vector3(cellCenter.x, cellCenter.y, -1f);
        highlightObj.SetActive(true);
    }

    /// <summary>
    /// 创建高亮方块
    /// </summary>
    private void CreateHighlightObject()
    {
        // 创建高亮对象
        highlightObj = new GameObject("TileHighlight");
        highlightObj.transform.SetParent(transform);
        highlightObj.transform.localPosition = new Vector3(0, 0, -1f);

        // 添加SpriteRenderer
        highlightSprite = highlightObj.AddComponent<SpriteRenderer>();

        // 创建方块精灵
        highlightSprite.sprite = CreateSquareSprite();
        highlightSprite.color = highlightColor;

        // 设置大小
        MapData mapData = MapManager.Instance?.MapData;
        float size = mapData?.tileSize ?? 1f;
        highlightObj.transform.localScale = new Vector3(size/5, size/5, 1f);

        highlightSprite.sortingLayerName = "UI";

        // 默认隐藏
        highlightObj.SetActive(false);
    }

    /// <summary>
    /// 创建方块精灵
    /// </summary>
    private Sprite CreateSquareSprite()
    {
        // 创建一个简单的方块纹理
        Texture2D texture = new Texture2D(64, 64);
        Color[] colors = new Color[64 * 64];
        for (int i = 0; i < colors.Length; i++)
        {
            colors[i] = Color.white;
        }
        texture.SetPixels(colors);
        texture.Apply();

        return Sprite.Create(texture, new Rect(0, 0, 64, 64), new Vector2(0.5f, 0.5f));
    }

    /// <summary>
    /// 销毁高亮对象
    /// </summary>
    private void OnDestroy()
    {
        if (highlightObj != null)
        {
            Destroy(highlightObj);
        }
    }
}
