using System.Collections;
using UnityEngine;

/// <summary>
/// 存储地块数据
/// </summary>
public struct TileData
{
    // 地块类型
    private TileType _tileType;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tileType">地块类型</param>
    public TileData(TileType tileType)
    {
        _tileType = tileType;
    }

    /// <summary>
    /// 获取地块类型
    /// </summary>
    public TileType GetTileType()
    {
        return _tileType;
    }

    /// <summary>
    /// 设置地块类型
    /// </summary>
    public void SetTileType(TileType tileType)
    {
        _tileType = tileType;
    }
}

public enum TileType
{
    Grass,
    Water,
    Mountain,
    Desert
}
