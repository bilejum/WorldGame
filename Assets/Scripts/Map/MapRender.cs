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
        if (mapData == null || mapData.mapDataDic == null)
        {
            Debug.LogWarning("MapData is null or empty");
            return;
        }

        tilemap.ClearAllTiles();

        List<Vector3Int> positions = new List<Vector3Int>();
        List<TileBase> tiles = new List<TileBase>();

        foreach (var kvp in mapData.mapDataDic)
        {
            Vector2Int pos = kvp.Key;
            TileData tileData = kvp.Value;

            var tile = GetTileByType(tileData.GetTileType());
            Debug.Log($"pos: {pos}, tileType: {tileData.GetTileType()}");
            
            positions.Add(new Vector3Int(pos.x, pos.y, 0));
            tiles.Add(tile);
        }

        if (positions.Count > 0)
        {
            tilemap.SetTiles(positions.ToArray(), tiles.ToArray());
        }

        Debug.Log($"地图渲染完成，共 {positions.Count} 个地块");
    }

    /// <summary>
    /// 根据地块类型获取Tile
    /// </summary>
    private TileBase GetTileByType(TileType tileType)
    {
        switch (tileType)
        {
            case TileType.Grass:
                return grassTile;
            case TileType.Water:
                return waterTile;
            case TileType.Mountain:
                return mountainTile;
            case TileType.Desert:
                return desertTile;
            default:
                return grassTile;
        }
    }

    /// <summary>
    /// 刷新单个地块
    /// </summary>
    public void RefreshTile(int x, int y)
    {
        MapData mapData = MapManager.Instance.MapData;
        TileData tileData = mapData.GetTile(x, y);

        if (tileData != null)
        {
            Vector3Int pos = new Vector3Int(x, y, 0);
            tilemap.SetTile(pos, GetTileByType(tileData.GetTileType()));
        }
    }
}
