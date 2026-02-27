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

    // Tilemap组件（用于射线检测）
    [SerializeField] private Tilemap tilemap;

    // 瓦片高亮器（可选）
    [SerializeField] private TileHighlighter tileHighlighter;

    // 信息面板组件
    [SerializeField] private InfoPanel infoPanel;

    private Camera _mainCamera;

    private void Awake()
    {
        Instance = this;
        _mainCamera = Camera.main;

        // 查找场景中的InfoPanel
        infoPanel = FindObjectOfType<InfoPanel>();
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
        if (infoPanel != null && infoPanel.IsVisible && infoPanel.IsClickingCloseButton())
        {
            infoPanel.Close();
            return;
        }

        // 处理地图点击
        if (tilemap == null)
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
            // 获取瓦片数据
            MapTile tile = mapData.GetTile(tilePos.x, tilePos.y);
            MapChunk chunk = mapData.GetChunkByTile(tilePos.x, tilePos.y);

            // 更新信息面板
            if (tile != null && infoPanel != null)
            {
                infoPanel.UpdateTileInfo(tilePos.x, tilePos.y, tile, chunk);
            }
        }
    }
}
