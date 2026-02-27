using UnityEngine;

/// <summary>
/// 人类数据 - 存储人类的基本属性
/// </summary>
[System.Serializable]
public class ActorData
{
    // 名称
    public string name;
    // 等级
    public int level = 1;
    // 经验
    public float experience = 0f;
    // 年龄
    public float age = 0f;
    // 最大年龄
    public float maxAge = 100f;
    // 生命值
    public float health = 100f;
    public float maxHealth = 100f;
    // 饥饿值
    public float hunger = 100f;
    // 快乐值
    public float happiness = 100f;
    // 速度
    public float speed = 3f;
    // 攻击力
    public float attack = 10f;
    // 防御力
    public float defense = 5f;
    // 是否是领袖
    public bool isLeader = false;
    // 职业
    public string job = "Civilian";
    // 所属国家ID
    public int kingdomId = -1;
}
