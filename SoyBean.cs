using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoyBean : Plant
{
    [Header("大豆特有设置")]
    public Transform shootPoint;               // 发射点（Inspector 拖入）
    public GameObject soyBeanBulletPrefab;     // 大豆子弹 Prefab
    public GameObject bigSoyBeanBulletPrefab;  // 大豆子弹 Prefab（大豆特有）
    public float ripeTime = 3f;                // 成熟时间（可被其他脚本修改）

    private bool hasRiped = false;

    public override void TransitionToEnable()
    {
        plantState = PlantState.Enable;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        if (Region != null)
        {
            Region.GetComponent<Collider2D>().enabled = true;
            Region.GetComponent<DetectZombie>().SetRegion();
        }

        // 开始成熟计时
        StartCoroutine(RipeCoroutine());
    }

    private IEnumerator RipeCoroutine()
    {
        yield return new WaitForSeconds(ripeTime);

        if (!hasRiped)
        {
            hasRiped = true;
            GetComponent<Animator>().SetTrigger("ripe");
        }
    }

    // 【Animation Event】在攻击动画合适帧调用此方法
    public void Shoot()
    {
        if (soyBeanBulletPrefab == null || shootPoint == null) return;

        // 【修改】获取最近僵尸的 Vector3 位置
        Vector3 targetPos = GetNearestZombiePosition();
        if (targetPos == Vector3.zero) return;
        if (wheatBuffStacks == 0)
        {
            // 生成子弹
            GameObject bullet = Instantiate(soyBeanBulletPrefab, shootPoint.position, Quaternion.identity);

            SoyBeanBullet sb = bullet.GetComponent<SoyBeanBullet>();

            if (sb != null)
            {
                sb.SetTarget(targetPos);   // 传递 Vector3
            }
        }
        else
        {
            GameObject bullet = Instantiate(bigSoyBeanBulletPrefab, shootPoint.position, Quaternion.identity);

            SoyBeanBullet sb = bullet.GetComponent<SoyBeanBullet>();

            if (sb != null)
            {
                sb.SetTarget(targetPos);   // 传递 Vector3
            }
        }
    }

    // 获取当前 Region 内最近僵尸的 Vector3 位置
    private Vector3 GetNearestZombiePosition()
    {
        List<Zombie> zombies = GetCurrentZombiesInRegion();
        if (zombies.Count == 0) return Vector3.zero;

        Zombie nearest = null;

        // 【修改点1】将比较基准初始化为最大值
        float closestX = float.MaxValue;

        foreach (Zombie z in zombies)
        {
            // 【修改点2】寻找 X 坐标更小（更靠左）的僵尸
            if (z.transform.position.x < closestX)
            {
                closestX = z.transform.position.x;
                nearest = z;
            }
        }

        return nearest.transform.position;
    }

    // 获取当前 Region 内所有僵尸（参照 Chaihu 逻辑）
    private List<Zombie> GetCurrentZombiesInRegion()
    {
        List<Zombie> list = new List<Zombie>();
        BoxCollider2D col = detectZombie.GetComponent<BoxCollider2D>();
        if (col == null) return list;

        Vector2 center = (Vector2)detectZombie.transform.position + col.offset;
        Collider2D[] hits = Physics2D.OverlapBoxAll(center, col.size, 0f);

        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Zombie"))
            {
                Zombie z = hit.GetComponent<Zombie>();
                if (z != null)
                {
                    list.Add(z);
                }
            }
        }
        return list;
    }

    // 缓存 DetectZombie
    private DetectZombie detectZombie;
    private void Awake()
    {
        detectZombie = GetComponentInChildren<DetectZombie>();
    }
}