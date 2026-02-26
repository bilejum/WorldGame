using System.Collections;
using UnityEngine;

/// <summary>
/// 存储地块数据
/// </summary>
/// 
public struct TileData
{
    private TileType _tileType;
    private Color _color;

    /// <summary>
    /// 构造函数
    /// </summary>
    /// <param name="tileType">地块类型</param>
    /// <param name="color">地块颜色</param>
    public TileData(TileType tileType, Color color)
    {
        _tileType = tileType;
        _color = color;
    }

    /// <summary>
    /// 获取地块类型
    /// </summary>
    /// <returns>地块类型</returns>
    public TileType GetTileType()
    {
        return _tileType;
    }

    /// <summary>
    /// 获取地块颜色
    /// </summary>
    /// <returns>地块颜色</returns>
    public Color GetColor()
    {
        return _color;
    }
}


public enum TileType
{
    Grass,
    Water,
    Mountain,
    Desert
}
