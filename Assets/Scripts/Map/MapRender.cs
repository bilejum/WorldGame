using UnityEngine;

/// <summary>
/// 地图渲染器，使用Texture2D高性能渲染地图
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class MapRender : MonoBehaviour
{
    // 纹理
    private Texture2D _texture;
    // 精灵渲染器
    private SpriteRenderer _spriteRenderer;

    private void Start()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    /// <summary>
    /// 渲染地图
    /// </summary>
    public void RenderMap(int width, int height, MapData mapData)
    {
        // 创建纹理，设置过滤模式为Point保证像素感
        _texture = new Texture2D(width, height);
        _texture.filterMode = FilterMode.Point;
        _texture.wrapMode = TextureWrapMode.Clamp;

        // 准备像素颜色数组
        Color[] colorArray = new Color[width * height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                int index = y * width + x;
                colorArray[index] = mapData.GetTileColor(x, y);
            }
        }

        // 将颜色应用到纹理
        _texture.SetPixels(colorArray);
        _texture.Apply();

        // 将纹理转换为Sprite显示
        _spriteRenderer.sprite = Sprite.Create(_texture, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 1f);

        Debug.Log($"地图渲染完成，尺寸: {width}x{height}");
    }

    /// <summary>
    /// 刷新单个像素点
    /// </summary>
    public void RefreshTile(int x, int y, MapData mapData)
    {
        if (_texture != null)
        {
            Color color = mapData.GetTileColor(x, y);
            _texture.SetPixel(x, y, color);
            _texture.Apply();
        }
    }
}
