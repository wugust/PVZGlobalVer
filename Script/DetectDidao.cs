using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 挂载在对地道僵尸对策植物的子物体（Region）上。
/// 检测区内：
///   - 存在标签 Zombie      的碰撞体 -> 动画机 bool enemy  = true
///   - 存在标签 DidaoZombie 的碰撞体 -> 动画机 bool Didao = true
///   - 同时存在时，两个 bool 都为 true（互不覆盖）
///   - 对应对象一旦消失（离开范围/死亡/销毁）立即将对应 bool 设为 false
/// </summary>
public class DetectDidao : DetectZombie
{
    private readonly HashSet<Collider2D> enemyZombies = new HashSet<Collider2D>();  // 标签 Zombie
    private readonly HashSet<Collider2D> didaoZombies = new HashSet<Collider2D>();  // 标签 DidaoZombie

    // 僵尸 -> 碰撞体 映射，死亡事件回调时能快速找到要移除的碰撞体
    private readonly Dictionary<Zombie, Collider2D> zombieToCollider = new Dictionary<Zombie, Collider2D>();

    private Animator anim;

    // 注意：不要声明 Awake（父类私有 Awake 负责初始化 SetRegion 所需的碰撞体）
    private void Start()
    {
        if (myPlant != null)
            anim = myPlant.GetComponent<Animator>();
        else
            anim = GetComponentInParent<Animator>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;

        Zombie zombie = collision.GetComponent<Zombie>();

        if (collision.CompareTag("DidaoZombie"))
        {
            if (didaoZombies.Add(collision))
            {
                SetAnimBool("Didao", true);
                if (zombie != null)
                {
                    zombieToCollider[zombie] = collision;
                    zombie.OnDied += OnZombieDied;
                }
            }
        }
        else if (collision.CompareTag("Zombie"))
        {
            if (enemyZombies.Add(collision))
            {
                SetAnimBool("enemy", true);
                if (zombie != null)
                {
                    zombieToCollider[zombie] = collision;
                    zombie.OnDied += OnZombieDied;
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;
        RemoveZombie(collision);
    }

    // 僵尸死亡：碰撞体在 Dead() 后还会保留 2 秒（Destroy(gameObject, 2)），
    // 此时 OnTriggerExit2D 不会触发，必须靠此事件立刻清掉对应 bool
    private void OnZombieDied(GameObject zombieObj)
    {
        if (zombieObj == null) return;

        Zombie zombie = zombieObj.GetComponent<Zombie>();
        Collider2D col;
        if (zombie != null && zombieToCollider.TryGetValue(zombie, out col) && col != null)
        {
            RemoveZombie(col);
        }
    }

    // 从对应集合移除，集合清空时才把对应 bool 设为 false
    private void RemoveZombie(Collider2D collision)
    {
        if (enemyZombies.Remove(collision) && enemyZombies.Count == 0)
        {
            SetAnimBool("enemy", false);
        }

        if (didaoZombies.Remove(collision) && didaoZombies.Count == 0)
        {
            SetAnimBool("Didao", false);
        }

        // 注销死亡事件，防止残留
        Zombie zombie = collision != null ? collision.GetComponent<Zombie>() : null;
        if (zombie != null)
        {
            zombie.OnDied -= OnZombieDied;
            zombieToCollider.Remove(zombie);
        }
    }

    private void SetAnimBool(string name, bool value)
    {
        if (anim == null) return;
        if (anim.GetBool(name) != value)
        {
            anim.SetBool(name, value);
        }
    }

    private void OnDestroy()
    {
        foreach (Zombie zombie in zombieToCollider.Keys)
        {
            if (zombie != null)
            {
                zombie.OnDied -= OnZombieDied;
            }
        }
        zombieToCollider.Clear();
        enemyZombies.Clear();
        didaoZombies.Clear();
    }
}
