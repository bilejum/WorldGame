using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 人类管理器 - 管理所有人类实体
/// </summary>
public class ActorManager : MonoBehaviour
{
    // 单例
    public static ActorManager Instance { get; private set; }

    // 人类列表
    private List<Actor> actors = new List<Actor>();
    // 预制体
    [SerializeField] private GameObject actorPrefab;
    // 生成配置
    [SerializeField] private int initialPopulation = 10;
    [SerializeField] private int maxPopulation = 100;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        // 订阅地图生成完成事件
        GameEvent.OnGenerateComplete.AddListener(OnMapGenerated);
    }

    private void OnMapGenerated()
    {
        // 生成初始人口
        SpawnInitialPopulation();
    }

    /// <summary>
    /// 生成初始人口
    /// </summary>
    public void SpawnInitialPopulation()
    {
        for (int i = 0; i < initialPopulation; i++)
        {
            SpawnRandomActor();
        }
        Debug.Log($"ActorManager: 生成了 {initialPopulation} 个人类");
    }

    /// <summary>
    /// 生成随机人类
    /// </summary>
    public Actor SpawnRandomActor()
    {
        if (actorPrefab == null)
        {
            Debug.LogWarning("ActorManager: 预制体为空");
            return null;
        }

        // 随机选择草地瓦片
        MapTile spawnTile = GetRandomGrassTile();
        if (spawnTile == null)
        {
            Debug.LogWarning("ActorManager: 没有可用的生成瓦片");
            return null;
        }

        return SpawnActor(actorPrefab, spawnTile);
    }

    /// <summary>
    /// 在指定位置生成人类
    /// </summary>
    public Actor SpawnActor(GameObject prefab, MapTile spawnTile)
    {
        // 实例化
        GameObject obj = Instantiate(prefab, transform);
        Actor actor = obj.GetComponent<Actor>();

        if (actor == null)
        {
            actor = obj.AddComponent<Actor>();
        }

        // 创建数据
        ActorData data = new ActorData();
        data.name = GenerateRandomName();
        data.level = 1;
        data.health = 100f;
        data.maxHealth = 100f;
        data.hunger = 100f;
        data.happiness = 100f;
        data.speed = 2f + Random.value * 2f;
        data.attack = 10f + Random.value * 10f;
        data.defense = 5f + Random.value * 5f;

        // 初始化
        actor.Init(data, spawnTile);
        
        // 注册回调
        actor.onDeath.AddListener(OnActorDeath);

        // 添加到列表
        actors.Add(actor);

        return actor;
    }

    /// <summary>
    /// 移除人类
    /// </summary>
    public void RemoveActor(Actor actor)
    {
        if (actor == null) return;

        actor.onDeath.RemoveListener(OnActorDeath);
        actors.Remove(actor);
        
        // 销毁对象
        Destroy(actor.gameObject);
    }

    /// <summary>
    /// 人类死亡回调
    /// </summary>
    private void OnActorDeath(Actor actor)
    {
        Debug.Log($"ActorManager: {actor.data.name} 死亡");
    }

    /// <summary>
    /// 获取随机草地瓦片
    /// </summary>
    private MapTile GetRandomGrassTile()
    {
        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null) return null;

        // 尝试多次找到合适的瓦片
        for (int i = 0; i < 50; i++)
        {
            int x = Random.Range(0, mapData.mapWidth);
            int y = Random.Range(0, mapData.mapHeight);
            
            MapTile tile = mapData.GetTile(x, y);
            if (tile != null && tile.tileType == TileType.Grass && !tile.hasObject)
            {
                return tile;
            }
        }

        return null;
    }

    /// <summary>
    /// 生成随机名称
    /// </summary>
    private string GenerateRandomName()
    {
        string[] firstNames = { "张", "李", "王", "刘", "陈", "杨", "赵", "黄", "周", "吴", "徐", "孙", "胡", "朱", "高" };
        string[] lastNames = { "伟", "芳", "娜", "秀英", "敏", "静", "丽", "强", "磊", "军", "洋", "勇", "艳", "杰", "涛" };
        
        return firstNames[Random.Range(0, firstNames.Length)] + lastNames[Random.Range(0, lastNames.Length)];
    }

    /// <summary>
    /// 获取所有人类
    /// </summary>
    public List<Actor> GetAllActors()
    {
        return new List<Actor>(actors);
    }

    /// <summary>
    /// 获取人类数量
    /// </summary>
    public int GetActorCount()
    {
        return actors.Count;
    }

    /// <summary>
    /// 更新所有人类
    /// </summary>
    private void Update()
    {
        // 更新逻辑可以在这里处理
    }

    private void OnDestroy()
    {
        GameEvent.OnGenerateComplete.RemoveListener(OnMapGenerated);
    }
}
