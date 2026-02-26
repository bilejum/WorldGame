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
}
