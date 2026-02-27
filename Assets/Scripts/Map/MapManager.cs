using UnityEngine;

public class MapManager : MonoBehaviour
{
    // 单例实例
    private static MapManager _instance;
    // 单例公共访问属性
    public static MapManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<MapManager>();
            }
            return _instance;
        }
    }

    // MapData引用
    [SerializeField] private MapData mapData;
    public MapData MapData => mapData;

    // MapGenerator引用
    [SerializeField] private MapGenerator mapGenerator;
    public MapGenerator MapGenerator => mapGenerator;

    // 瓦片大小（从MapRender获取）
    private float _tileSize = 1f;

    private void Awake()
    {
        // 确保单例唯一
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }

    /// <summary>
    /// 设置瓦片大小
    /// </summary>
    public void SetTileSize(float size)
    {
        _tileSize = size;
    }

    /// <summary>
    /// 获取瓦片大小
    /// </summary>
    public float GetTileSize()
    {
        return _tileSize;
    }

    /// <summary>
    /// 将网格坐标转换为世界坐标
    /// </summary>
    public Vector3 GridToWorld(float x, float y, float z = 0f)
    {
        return new Vector3(x * _tileSize, y * _tileSize, z);
    }

    /// <summary>
    /// 将世界坐标转换为网格坐标
    /// </summary>
    public Vector2Int WorldToGrid(Vector3 worldPos)
    {
        int x = Mathf.FloorToInt(worldPos.x / _tileSize);
        int y = Mathf.FloorToInt(worldPos.y / _tileSize);
        return new Vector2Int(x, y);
    }

    /// <summary>
    /// 在指定位置添加自然物
    /// </summary>
    public NatureObject AddNatureObject(MapChunk chunk, NatureType type, int x, int y, GameObject prefab, float yOffset = 0f, float xOffset = 0f, string sortingLayerName = "Default", int sortingOrder = 0)
    {
        if (chunk == null) return null;

        MapTile tile = chunk.tiles.Find(t => t.localX == x && t.localY == y);
        if (tile == null) return null;

        NatureObject natureObj = new NatureObject(type, x, y, tile);

        // 实例化游戏对象
        if (prefab != null)
        {
            Vector3 worldPos = GridToWorld(tile.x, tile.y, 0f);
            worldPos.y += yOffset;
            worldPos.x += xOffset;
            GameObject obj = Instantiate(prefab, worldPos, Quaternion.identity);
            
            // 设置父对象
            if (chunk.natureParent != null)
            {
                obj.transform.SetParent(chunk.natureParent);
            }
            
            // 设置SortingLayer
            SpriteRenderer spriteRenderer = obj.GetComponent<SpriteRenderer>();
            if (spriteRenderer != null)
            {
                spriteRenderer.sortingLayerName = sortingLayerName;
                spriteRenderer.sortingOrder = sortingOrder;
            }
            
            natureObj.gameObject = obj;
        }

        // 标记瓦片有东西
        tile.hasObject = true;

        chunk.natureObjects.Add(natureObj);
        return natureObj;
    }

    /// <summary>
    /// 移除指定位置的自然物
    /// </summary>
    public void RemoveNatureObject(MapChunk chunk, NatureObject natureObj)
    {
        if (chunk == null || natureObj == null) return;

        // 销毁游戏对象
        if (natureObj.gameObject != null)
        {
            Destroy(natureObj.gameObject);
        }

        // 取消瓦片标记
        if (natureObj.tile != null)
        {
            natureObj.tile.hasObject = false;
        }

        chunk.natureObjects.Remove(natureObj);
    }

    /// <summary>
    /// 清除区块所有自然物
    /// </summary>
    public void ClearChunkNatureObjects(MapChunk chunk)
    {
        if (chunk == null) return;

        foreach (NatureObject natureObj in chunk.natureObjects)
        {
            if (natureObj.gameObject != null)
            {
                Destroy(natureObj.gameObject);
            }
            if (natureObj.tile != null)
            {
                natureObj.tile.hasObject = false;
            }
        }

        chunk.natureObjects.Clear();
    }

    /// <summary>
    /// 获取指定坐标的瓦片是否有自然物
    /// </summary>
    public bool HasNatureObject(int x, int y)
    {
        MapTile tile = mapData?.GetTile(x, y);
        return tile?.hasObject ?? false;
    }
}
