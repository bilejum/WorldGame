using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Mapdata用于储存地图数据
/// </summary>
public class MapData : MonoBehaviour
{
    // 存储地图数据的字典
    public Dictionary<Vector2Int, TileData> mapDataDic;

    private void Awake()
    {
        // 初始化字典
        mapDataDic = new Dictionary<Vector2Int, TileData>();
        Debug.Log("MapData Awake: 字典初始化完成");
    }

    /// <summary>
    /// 设置指定位置的地块数据
    /// </summary>
    /// <param name="x">X坐标</param>
    /// <param name="y">Y坐标</param>
    /// <param name="tileData">地块数据</param>
    public void SetTile(int x, int y, TileData tileData)
    {
        Vector2Int key = new Vector2Int(x, y);
        mapDataDic[key] = tileData;
        if (x == 0 && y == 0)
        {
            Debug.Log("MapData SetTile: 第一个地块设置成功");
        }
    }

    /// <summary>
    /// 获取指定位置的地块数据
    /// </summary>
    /// <param name="x">X坐标</param>
    /// <param name="y">Y坐标</param>
    /// <returns>地块数据，如果不存在返回null</returns>
    public TileData GetTile(int x, int y)
    {
        Vector2Int key = new Vector2Int(x, y);
        if (mapDataDic.ContainsKey(key))
        {
            return mapDataDic[key];
        }
        return null;
    }

    /// <summary>
    /// 打印地图用于测试
    /// </summary>
    public void PrintMap()
    {
        Debug.Log("========== 地图数据 ==========");
        foreach (var kvp in mapDataDic)
        {
            Vector2Int pos = kvp.Key;
            TileData tile = kvp.Value;
            Debug.Log($"位置: ({pos.x}, {pos.y}) - TileData: {tile}");
        }
        Debug.Log($"总计地块数量: {mapDataDic.Count}");
        Debug.Log("==============================");
    }
}
