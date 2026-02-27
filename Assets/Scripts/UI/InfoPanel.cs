using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 信息面板 - 负责显示瓦片信息
/// </summary>
public class InfoPanel : MonoBehaviour
{
    // 信息面板
    [Header("UI组件")]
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

    private void Start()
    {
        // 获取关闭按钮的RectTransform
        if (closeButton != null)
        {
            closeButtonRect = closeButton.GetComponent<RectTransform>();
        }

        // 隐藏信息面板
        if (infoPanel != null)
        {
            infoPanel.SetActive(false);
        }
    }

    /// <summary>
    /// 更新瓦片信息显示
    /// </summary>
    public void UpdateTileInfo(int x, int y, MapTile tile, MapChunk chunk)
    {
        if (positionText != null)
            positionText.text = $"Position: ({x}, {y})";

        if (tileTypeText != null)
            tileTypeText.text = $"Type: {tile.tileType}";

        if (chunkIdText != null)
            chunkIdText.text = chunk != null ? $"Chunk ID: {chunk.id}" : "Chunk ID: None";

        if (regionIdText != null)
        {
            if (tile.region != null)
                regionIdText.text = $"Region ID: {tile.region.id}";
            else
                regionIdText.text = "Region ID: None";
        }

        if (localPosText != null)
            localPosText.text = $"Local: ({tile.localX}, {tile.localY})" + (tile.hasObject ? " (has object)" : " (empty)");


        if (infoPanel != null)
            infoPanel.SetActive(true);
    }

    /// <summary>
    /// 关闭面板
    /// </summary>
    public void Close()
    {
        if (infoPanel != null)
            infoPanel.SetActive(false);
    }

    /// <summary>
    /// 隐藏面板
    /// </summary>
    public void Hide()
    {
        Close();
    }

    /// <summary>
    /// 检查是否点击了关闭按钮
    /// </summary>
    public bool IsClickingCloseButton()
    {
        if (closeButtonRect != null)
        {
            return IsClickingOnButton(closeButtonRect);
        }
        return false;
    }

    /// <summary>
    /// 检查是否点击在按钮上
    /// </summary>
    private bool IsClickingOnButton(RectTransform buttonRect)
    {
        return RectTransformUtility.RectangleContainsScreenPoint(buttonRect, Input.mousePosition, null);
    }

    /// <summary>
    /// 面板是否显示
    /// </summary>
    public bool IsVisible => infoPanel != null && infoPanel.activeSelf;
}
