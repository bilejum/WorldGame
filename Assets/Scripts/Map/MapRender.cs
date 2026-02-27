using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// 地图渲染器，使用Tilemap渲染
/// </summary>
public class MapRender : MonoBehaviour
{
    // Tilemap组件
    [SerializeField] private Tilemap tilemap;
    // 地块大小
    [SerializeField] private float tileSize = 1f;
    // 是否已经渲染
    private bool hasRendered = false;

    // RuleTile资源
    [SerializeField] private TileBase grassTile;
    [SerializeField] private TileBase waterTile;
    [SerializeField] private TileBase mountainTile;
    [SerializeField] private TileBase desertTile;

    private void LateUpdate()
    {
        if (!hasRendered)
        {
            RenderMap();
            hasRendered = true;
        }
    }

    /// <summary>
    /// 渲染地图
    /// </summary>
    public void RenderMap()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null || tilemap == null)
        {
            Debug.LogWarning("MapRender: MapData or Tilemap is null");
            return;
        }

        // 设置瓦片大小
        MapManager.Instance.SetTileSize(tileSize);

        // 遍历地图数据并设置瓦片
        for (int x = 0; x < mapData.mapWidth; x++)
        {
            for (int y = 0; y < mapData.mapHeight; y++)
            {
                MapTile tile = mapData.GetTile(x, y);
                if (tile == null) continue;

                Vector3Int tilePos = new Vector3Int(x, y, 0);
                TileBase tileBase = GetTileBase(tile.tileType);

                if (tileBase != null)
                {
                    tilemap.SetTile(tilePos, tileBase);
                }
            }
        }

        // 调整Tilemap的transform以适应地图大小
        AdjustTilemapTransform();

        Debug.Log("MapRender: 地图渲染完成");
    }

    /// <summary>
    /// 获取对应地形类型的瓦片
    /// </summary>
    private TileBase GetTileBase(TileType tileType)
    {
        return tileType switch
        {
            TileType.Grass => grassTile,
            TileType.Water => waterTile,
            TileType.Mountain => mountainTile,
            TileType.Desert => desertTile,
            _ => grassTile
        };
    }

    /// <summary>
    /// 调整Tilemap的transform
    /// </summary>
    private void AdjustTilemapTransform()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null) return;

        // 设置tilemap的位置和大小
        tilemap.transform.position = Vector3.zero;
        tilemap.transform.localScale = Vector3.one;
    }

    /// <summary>
    /// 刷新地图渲染
    /// </summary>
    public void RefreshMap()
    {
        hasRendered = false;
    }
}
