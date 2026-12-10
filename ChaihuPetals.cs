// FlowerProjectile.cs（挂到每个花朵 Prefab）
using UnityEngine;
using DG.Tweening;

public class ChaihuPetals : MonoBehaviour
{
    public int damage = 40;                  // 伤害值
    public float flightDuration = 0.8f;      // 【public】飞行总时间（控制速度：值小=快，值大=慢）
    public float jumpPower = 2f;             // 【public】抛物线高度（调弧线）

    private Vector3 targetPos;
    private BoxCollider2D boxCollider;       // 碰撞体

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
                // 落地后销毁
                Destroy(gameObject);
            });
    }

    // 飞行中/落地触碰僵尸：伤害 + 消失
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombie z = collision.GetComponent<Zombie>();
            if (z != null) z.TakeDamage(damage);

            Destroy(gameObject);
        }
    }
}