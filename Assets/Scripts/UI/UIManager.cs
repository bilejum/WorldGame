using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Tilemaps;
using TMPro;

/// <summary>
/// UI管理器
/// </summary>
public class UIManager : MonoBehaviour
{
    // 单例
    public static UIManager Instance { get; private set; }

    // 信息面板
    [SerializeField] private GameObject infoPanel;
    // 坐标文本
    [SerializeField] private TextMeshProUGUI positionText;
    // 地形类型文本
    [SerializeField] private TextMeshProUGUI tileTypeText;
    // 所属区块ID文本
    [SerializeField] private TextMeshProUGUI chunkIdText;
    // 区域ID文本
    [SerializeField] private TextMeshProUGUI regionIdText;
    // 局部坐标文本
    [SerializeField] private TextMeshProUGUI localPosText;
    // 关闭按钮
    [SerializeField] private Button closeButton;
    // 关闭按钮的RectTransform（用于点击检测）
    private RectTransform closeButtonRect;

    // Tilemap组件（用于射线检测）
    [SerializeField] private Tilemap tilemap;

    // 瓦片高亮器（可选）
    [SerializeField] private TileHighlighter tileHighlighter;

    // 字体资源
    [SerializeField] private TMP_FontAsset fontAsset;

    private Canvas _canvas;
    private Camera _mainCamera;

    private void Awake()
    {
        Instance = this;
        _mainCamera = Camera.main;

        // 加载字体
        LoadFont();

        // 自动创建UI（如果没有手动配置）
        if (infoPanel == null)
        {
            CreateUI();
        }

        // 隐藏信息面板
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }

    /// <summary>
    /// 加载字体资源
    /// </summary>
    private void LoadFont()
    {
        if (fontAsset == null)
        {
            // 尝试加载NotoSansSC字体
            fontAsset = Resources.Load<TMP_FontAsset>("Fonts/NotoSansSC SDF");
            if (fontAsset == null)
            {
                // 使用默认字体
                fontAsset = TMP_Settings.defaultFontAsset;
            }
        }
    }

    /// <summary>
    /// 自动创建UI（用于快速测试）
    /// </summary>
    private void CreateUI()
    {
        // 创建EventSystem（如果没有）
        CreateEventSystem();

        // 创建Canvas
        GameObject canvasObj = new GameObject("UICanvas");
        _canvas = canvasObj.AddComponent<Canvas>();
        _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        
        canvasObj.AddComponent<GraphicRaycaster>();

        // 创建信息面板（居中显示）
        infoPanel = CreatePanel(canvasObj, "InfoPanel", 350, 280, Vector2.zero);

        // 创建标题
        CreateText(infoPanel, "TitleText", "Tile Info", new Vector2(0, 110), 24, FontStyle.Bold);

        // 创建文本组件
        positionText = CreateText(infoPanel, "PositionText", "Position: (0, 0)", new Vector2(0, 60), 20);
        tileTypeText = CreateText(infoPanel, "TileTypeText", "Type: Grass", new Vector2(0, 25), 20);
        chunkIdText = CreateText(infoPanel, "ChunkIdText", "Chunk ID: 0", new Vector2(0, -10), 20);
        regionIdText = CreateText(infoPanel, "RegionIdText", "Region ID: 0", new Vector2(0, -45), 20);
        localPosText = CreateText(infoPanel, "LocalPosText", "Local: (0, 0)", new Vector2(0, -80), 20);

        // 创建关闭按钮
        closeButton = CreateButton(infoPanel, "CloseButton", "Close", new Vector2(0, -115));
        closeButtonRect = closeButton.GetComponent<RectTransform>();
    }

    /// <summary>
    /// 创建EventSystem
    /// </summary>
    private void CreateEventSystem()
    {
        // 检查是否已存在EventSystem
        if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() != null)
            return;

        GameObject eventSystemObj = new GameObject("EventSystem");
        eventSystemObj.AddComponent<UnityEngine.EventSystems.EventSystem>();
        eventSystemObj.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
    }

    /// <summary>
    /// 创建面板
    /// </summary>
    private GameObject CreatePanel(GameObject parent, string name, float width, float height, Vector2 anchorPos)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(parent.transform, false);

        RectTransform rect = panel.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchorPos;
        rect.sizeDelta = new Vector2(width, height);

        Image image = panel.AddComponent<Image>();
        image.color = new Color(0.1f, 0.1f, 0.15f, 0.95f);

        return panel;
    }

    /// <summary>
    /// 创建文本
    /// </summary>
    private TextMeshProUGUI CreateText(GameObject parent, string name, string content, Vector2 anchorPos, int fontSize, FontStyle fontStyle = FontStyle.Normal)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent.transform, false);

        RectTransform rect = textObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchorPos;
        rect.sizeDelta = new Vector2(320, 35);

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.color = Color.white;
        text.fontStyle = fontStyle == FontStyle.Bold ? FontStyles.Bold : FontStyles.Normal;
        text.alignment = TextAlignmentOptions.Center;
        text.richText = true;

        if (fontAsset != null)
        {
            text.font = fontAsset;
        }

        return text;
    }

    /// <summary>
    /// 创建按钮
    /// </summary>
    private Button CreateButton(GameObject parent, string name, string content, Vector2 anchorPos)
    {
        GameObject buttonObj = new GameObject(name);
        buttonObj.transform.SetParent(parent.transform, false);

        RectTransform rect = buttonObj.AddComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = anchorPos;
        rect.sizeDelta = new Vector2(120, 45);

        Image image = buttonObj.AddComponent<Image>();
        image.color = new Color(0.2f, 0.6f, 0.9f, 1f);

        Button button = buttonObj.AddComponent<Button>();
        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(CloseInfoPanel);

        ColorBlock colors = button.colors;
        colors.normalColor = new Color(0.2f, 0.6f, 0.9f, 1f);
        colors.highlightedColor = new Color(0.3f, 0.7f, 1f, 1f);
        colors.pressedColor = new Color(0.1f, 0.4f, 0.8f, 1f);
        button.colors = colors;

        // 按钮文本
        GameObject textObj = new GameObject("Text");
        textObj.transform.SetParent(buttonObj.transform, false);

        RectTransform textRect = textObj.AddComponent<RectTransform>();
        textRect.anchorMin = new Vector2(0, 0);
        textRect.anchorMax = new Vector2(1, 1);
        textRect.offsetMin = Vector2.zero;
        textRect.offsetMax = Vector2.zero;

        TextMeshProUGUI text = textObj.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = 18;
        text.color = Color.white;
        text.fontStyle = FontStyles.Bold;
        text.alignment = TextAlignmentOptions.Center;

        if (fontAsset != null)
        {
            text.font = fontAsset;
        }

        return button;
    }

    private void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0))
        {
            HandleMouseClick();
        }

        // 高亮功能
        if (tileHighlighter != null)
        {
            tileHighlighter.UpdateHighlight();
        }
    }

    /// <summary>
    /// 处理鼠标点击
    /// </summary>
    private void HandleMouseClick()
    {
        // 检查是否点击了关闭按钮
        if (infoPanel != null && infoPanel.activeSelf && closeButtonRect != null)
        {
            if (IsClickingOnButton(closeButtonRect))
            {
                CloseInfoPanel();
                return;
            }
        }

        // 处理地图点击
        if (tilemap == null)
        {
            // 尝试自动获取Tilemap
            Tilemap[] tilemaps = FindObjectsOfType<Tilemap>();
            foreach (var t in tilemaps)
            {
                if (t.gameObject.name.Contains("Tilemap"))
                {
                    tilemap = t;
                    break;
                }
            }

            if (tilemap == null)
            {
                Debug.LogWarning("UIManager: Tilemap not found");
                return;
            }
        }

        // 获取鼠标世界坐标
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = -_mainCamera.transform.position.z;
        Vector3 worldPos = _mainCamera.ScreenToWorldPoint(mousePos);

        // 转换为瓦片坐标
        Vector3Int tilePos = tilemap.WorldToCell(worldPos);

        // 检查是否在有效范围内
        MapData mapData = MapManager.Instance.MapData;
        if (mapData != null && tilePos.x >= 0 && tilePos.x < mapData.mapWidth && tilePos.y >= 0 && tilePos.y < mapData.mapHeight)
        {
            ShowTileInfo(tilePos.x, tilePos.y);
        }
    }

    /// <summary>
    /// 检测是否点击在按钮上
    /// </summary>
    private bool IsClickingOnButton(RectTransform buttonRect)
    {
        RectTransform canvasRect = _canvas.GetComponent<RectTransform>();
        
        // 将鼠标位置转换为Canvas本地坐标
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect, 
            Input.mousePosition, 
            null, 
            out localPoint
        );

        // 检查是否在按钮范围内
        Vector2 buttonPos = buttonRect.anchoredPosition;
        Vector2 buttonSize = buttonRect.sizeDelta;

        float left = buttonPos.x - buttonSize.x / 2;
        float right = buttonPos.x + buttonSize.x / 2;
        float bottom = buttonPos.y - buttonSize.y / 2;
        float top = buttonPos.y + buttonSize.y / 2;

        return localPoint.x >= left && localPoint.x <= right && 
               localPoint.y >= bottom && localPoint.y <= top;
    }

    /// <summary>
    /// 显示瓦片信息
    /// </summary>
    public void ShowTileInfo(int x, int y)
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null)
            return;

        // 获取瓦片
        MapTile tile = mapData.GetTile(x, y);
        if (tile == null)
            return;

        // 更新UI文本
        if (positionText != null)
            positionText.text = $"Position: ({x}, {y})";

        if (tileTypeText != null)
            tileTypeText.text = $"Type: {tile.tileType}";

        // 获取区块信息
        MapChunk chunk = mapData.GetChunkByTile(x, y);
        if (chunkIdText != null)
            chunkIdText.text = chunk != null ? $"Chunk ID: {chunk.id}" : "Chunk ID: None";

        // 获取区域信息
        if (regionIdText != null)
        {
            if (tile.region != null)
                regionIdText.text = $"Region ID: {tile.region.id}";
            else
                regionIdText.text = "Region ID: None";
        }

        // 局部坐标
        if (localPosText != null)
            localPosText.text = $"Local: ({tile.localX}, {tile.localY})";

        // 显示面板
        if (infoPanel != null)
            infoPanel.SetActive(true);
    }

    /// <summary>
    /// 关闭信息面板
    /// </summary>
    public void CloseInfoPanel()
    {
        Debug.Log("Close button clicked!");
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    /// <summary>
    /// 隐藏信息面板
    /// </summary>
    public void HideInfoPanel()
    {
        CloseInfoPanel();
    }
}
