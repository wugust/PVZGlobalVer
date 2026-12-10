using DG.Tweening;
using System.Collections.Generic;
using UnityEngine;

public class SoyBeanBullet : MonoBehaviour
{
    [Header("子弹参数")]
    public int atkValue = 40;                  // 伤害值
    public float flightDuration = 0.8f;      // 【public】飞行总时间（控制速度：值小=快，值大=慢）
    public float jumpPower = 2f;             // 【public】抛物线高度（调弧线）

    [Header("旋转参数")]
    public float rotationSpeed = 720f;       // 【public】自转速度（度/秒）

    private Vector3 targetPos;
    private BoxCollider2D boxCollider;       // 碰撞体
    private HashSet<Zombie> damagedZombies = new HashSet<Zombie>();
    public GameObject hitPrefab;
    private void Awake()
    {
        boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            boxCollider.enabled = false;     // 【初始关闭】
        }
    }

    public void SetTarget(Vector3 target)
    {
        targetPos = target;

        // 抛物线飞行
        Tween tween = transform.DOJump(targetPos, jumpPower, 1, flightDuration)
            .SetEase(Ease.OutQuad)
            .OnUpdate(() =>
            {
                // 距离终点 < 0.1f 时启用碰撞体（落地附近开始碰撞）
                if (Vector3.Distance(transform.position, targetPos) < 0.1f)
                {
                    if (boxCollider != null && !boxCollider.enabled)
                    {
                        boxCollider.enabled = true;
                    }
                }
            })
            .OnComplete(() =>
            {
                // 落地后释放特效并销毁
                GameObject tx = Instantiate(hitPrefab, transform.position, Quaternion.identity);
                Destroy(gameObject);
                Destroy(tx, 0.6f);
            });
    }

    // 【新增】每帧持续旋转（放在 Update 中更可靠）
    private void Update()
    {
        transform.Rotate(0, 0, rotationSpeed * Time.deltaTime);
    }

    // 飞行中/落地触碰僵尸：伤害 + 消失
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombie zombie = collision.GetComponent<Zombie>();
            if (zombie != null && !damagedZombies.Contains(zombie))
            {
                zombie.TakeDamage(atkValue);
                damagedZombies.Add(zombie);
            }
        }
    }
}