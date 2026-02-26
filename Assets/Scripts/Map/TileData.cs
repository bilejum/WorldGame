using System.Collections;
using UnityEngine;

/// <summary>
/// 存储地块数据
/// </summary>
public class TileData
{
    private TileType _tileType;

    public TileData(TileType tileType)
    {
        _tileType = tileType;
    }

    public TileType GetTileType()
    {
        return _tileType;
    }
}

public enum TileType
{
    Grass,
    Water,
    Mountain,
    Desert
}
