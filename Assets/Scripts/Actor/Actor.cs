using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 人类实体 - 在地图上活动的人类
/// </summary>
public class Actor : MonoBehaviour
{
    // 人类数据
    public ActorData data;
    // 状态
    public ActorState state = ActorState.Idle;
    // 当前位置瓦片
    public MapTile currentTile;
    // 目标瓦片
    public MapTile targetTile;
    // 移动路径
    private List<MapTile> path = new List<MapTile>();
    // 移动速度
    private float moveSpeed = 3f;
    // 精灵渲染器
    private SpriteRenderer spriteRenderer;
    // 朝向
    private bool facingRight = true;
    // 动画状态
    private string currentAnim = "Idle";

    // 回调事件
    public UnityEvent<Actor> onStateChanged;
    public UnityEvent<Actor> onDeath;

    /// <summary>
    /// 初始化人类
    /// </summary>
    public void Init(ActorData actorData, MapTile spawnTile)
    {
        data = actorData;
        currentTile = spawnTile;
        state = ActorState.Idle;
        
        // 设置位置（瓦片中心）
        if (spawnTile != null)
        {
            Vector3 worldPos = MapManager.Instance.GridToWorld(spawnTile.x + 0.5f, spawnTile.y + 0.5f, 0);
            transform.position = worldPos;
        }

        // 获取SpriteRenderer
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        // 初始化属性
        moveSpeed = data.speed;
    }

    /// <summary>
    /// 每帧更新
    /// </summary>
    private void Update()
    {
        if (state == ActorState.Dead) return;

        // 更新年龄
        data.age += Time.deltaTime * 0.1f;
        
        // 检查死亡
        if (data.age >= data.maxAge || data.health <= 0)
        {
            Die();
            return;
        }

        // 更新状态
        UpdateState();
    }

    /// <summary>
    /// 更新状态
    /// </summary>
    private void UpdateState()
    {
        switch (state)
        {
            case ActorState.Moving:
                MoveAlongPath();
                break;
            case ActorState.Idle:
                // 随机移动或休息
                if (Random.value < 0.01f)
                {
                    Wander();
                }
                break;
        }
    }

    /// <summary>
    /// 沿路径移动
    /// </summary>
    private void MoveAlongPath()
    {
        if (path.Count == 0)
        {
            state = ActorState.Idle;
            return;
        }

        // 获取下一个目标瓦片
        MapTile nextTile = path[0];
        Vector3 targetPos = MapManager.Instance.GridToWorld(nextTile.x + 0.5f, nextTile.y + 0.5f, 0);
        
        // 移动
        transform.position = Vector3.MoveTowards(transform.position, targetPos, moveSpeed * Time.deltaTime);
        
        // 更新朝向
        if (targetPos.x > transform.position.x && !facingRight)
        {
            Flip();
        }
        else if (targetPos.x < transform.position.x && facingRight)
        {
            Flip();
        }

        // 到达目标瓦片
        if (Vector3.Distance(transform.position, targetPos) < 0.05f)
        {
            currentTile = nextTile;
            path.RemoveAt(0);
        }
    }

    /// <summary>
    /// 随机漫游
    /// </summary>
    public void Wander()
    {
        if (currentTile == null) return;

        // 随机选择相邻瓦片
        MapTile[] neighbours = GetNeighbourTiles();
        if (neighbours.Length > 0)
        {
            MapTile randomTile = neighbours[Random.Range(0, neighbours.Length)];
            GoTo(randomTile);
        }
    }

    /// <summary>
    /// 前往指定瓦片
    /// </summary>
    public void GoTo(MapTile target)
    {
        if (currentTile == null || target == null) return;

        targetTile = target;
        state = ActorState.Moving;

        // 简单路径规划
        path.Clear();
        FindPath(target);
    }

    /// <summary>
    /// 寻找路径
    /// </summary>
    private void FindPath(MapTile target)
    {
        if (currentTile == null || target == null) return;

        // 简单的BFS寻路
        Queue<MapTile> queue = new Queue<MapTile>();
        Dictionary<MapTile, MapTile> cameFrom = new Dictionary<MapTile, MapTile>();
        
        queue.Enqueue(currentTile);
        cameFrom[currentTile] = null;

        while (queue.Count > 0)
        {
            MapTile current = queue.Dequeue();
            
            if (current == target)
            {
                ReconstructPath(cameFrom, current);
                return;
            }

            foreach (MapTile neighbour in GetNeighbourTiles(current))
            {
                if (!cameFrom.ContainsKey(neighbour) && CanWalk(neighbour))
                {
                    queue.Enqueue(neighbour);
                    cameFrom[neighbour] = current;
                }
            }
        }

        path.Clear();
        path.Add(target);
    }

    /// <summary>
    /// 重建路径
    /// </summary>
    private void ReconstructPath(Dictionary<MapTile, MapTile> cameFrom, MapTile current)
    {
        path.Clear();
        MapTile node = current;
        
        while (node != null && node != currentTile)
        {
            path.Insert(0, node);
            cameFrom.TryGetValue(node, out node);
        }
    }

    /// <summary>
    /// 获取相邻瓦片
    /// </summary>
    private MapTile[] GetNeighbourTiles(MapTile tile = null)
    {
        tile = tile ?? currentTile;
        if (tile == null) return new MapTile[0];

        MapData mapData = MapManager.Instance.MapData;
        if (mapData == null) return new MapTile[0];

        List<MapTile> neighbours = new List<MapTile>();
        
        MapTile up = mapData.GetTile(tile.x, tile.y + 1);
        MapTile down = mapData.GetTile(tile.x, tile.y - 1);
        MapTile left = mapData.GetTile(tile.x - 1, tile.y);
        MapTile right = mapData.GetTile(tile.x + 1, tile.y);

        if (up != null) neighbours.Add(up);
        if (down != null) neighbours.Add(down);
        if (left != null) neighbours.Add(left);
        if (right != null) neighbours.Add(right);

        return neighbours.ToArray();
    }

    /// <summary>
    /// 是否可以行走
    /// </summary>
    private bool CanWalk(MapTile tile)
    {
        if (tile == null) return false;
        
        // 检查地形是否可通行
        if (tile.tileType == TileType.Water) return false;
        if (tile.tileType == TileType.Mountain) return false;
        
        // 检查是否有障碍物（建筑、其他单位等）
        if (tile.hasObject) return false;
        
        return true;
    }

    /// <summary>
    /// 翻转朝向
    /// </summary>
    private void Flip()
    {
        facingRight = !facingRight;
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = !facingRight;
        }
    }

    /// <summary>
    /// 死亡
    /// </summary>
    private void Die()
    {
        state = ActorState.Dead;
        onDeath?.Invoke(this);
        
        ActorManager.Instance.RemoveActor(this);
    }

    /// <summary>
    /// 设置动画
    /// </summary>
    public void SetAnimation(string animName)
    {
        if (currentAnim == animName) return;
        currentAnim = animName;
    }

    /// <summary>
    /// 受到伤害
    /// </summary>
    public void TakeDamage(float damage)
    {
        data.health -= damage;
    }

    /// <summary>
    /// 获取世界坐标位置
    /// </summary>
    public Vector3 GetPosition()
    {
        return transform.position;
    }
}
