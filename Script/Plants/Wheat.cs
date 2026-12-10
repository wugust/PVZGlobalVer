using System.Collections.Generic;
using UnityEngine;

public class Wheat : Plant
{
    [Header("产出设置")]
    public float produceDuration = 20f;
    private float produceTimer = 0f;
    public GameObject sunPrefab;
    public GameObject AuraRingPrefab;

    [Header("Buff 范围")]
    public GameObject wheatRegion;  // 带 Collider2D(IsTrigger) 的范围碰撞体，碰撞到的 Plant 都会获得 Buff

    // 记录当前被施加 Buff 的植物列表，用于后续移除 Buff 时使用
    private List<Plant> currentlyBuffedPlants = new List<Plant>();

    private void Awake()
    {
        if (anim == null) anim = GetComponent<Animator>();
    }

    public override void TransitionToEnable()
    {
        plantState = PlantState.Enable;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        // 判断 Region 是否存在，如果存在则获取 DetectZombie 并调用 SetRegion
        PlayGoldRingEffect(transform.position);

        if (Region != null)
        {
            Region.GetComponent<Collider2D>().enabled = true;
            Region.GetComponent<DetectZombie>().SetRegion();
        }

    }

    protected override void EnableUpdate()
    {
        // 1. 产出阳光（按固定间隔计时）
        produceTimer += Time.deltaTime;
        float currentDuration = GetProduceDuration(produceDuration);

        if (produceTimer >= currentDuration)
        {
            produceTimer = 0f;
            ProduceSun();
        }

        // 2. 检测 wheatRegion 碰撞到的植物，施加 Buff
        UpdateAuraBuff();
    }

    private void UpdateAuraBuff()
    {
        if (wheatRegion == null) return;
        Collider2D regionCollider = wheatRegion.GetComponent<Collider2D>();
        if (regionCollider == null) return;

        // 主动查询当前与 wheatRegion 碰撞的所有 Collider2D（trigger 也计入）
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = true;
        List<Collider2D> hits = new List<Collider2D>();
        regionCollider.Overlap(filter, hits);

        // 收集碰撞到的植物
        List<Plant> plantsInArea = new List<Plant>();
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Plant"))
            {
                Plant p = hit.GetComponent<Plant>();
                if (p != null)
                {
                    plantsInArea.Add(p);
                }
            }
        }

        // A. 对新进入范围的植物施加 Buff 并记录
        foreach (var p in plantsInArea)
        {
            if (!currentlyBuffedPlants.Contains(p))
            {
                p.AddWheatBuff();
                currentlyBuffedPlants.Add(p);
            }
        }

        // B. 对离开范围或被销毁的植物移除 Buff
        for (int i = currentlyBuffedPlants.Count - 1; i >= 0; i--)
        {
            Plant p = currentlyBuffedPlants[i];

            // 植物被销毁时也移除 Buff
            if (p == null || !plantsInArea.Contains(p))
            {
                if (p != null) p.RemoveWheatBuff();
                currentlyBuffedPlants.RemoveAt(i);
            }
        }
    }

    // 生产阳光：在植物位置附近随机偏移生成一个阳光
    public void ProduceSun()
    {
        GameObject go = GameObject.Instantiate(sunPrefab, transform.position, Quaternion.identity);

        float distance = Random.Range(0.3f, 1f);
        distance = Random.Range(0, 2) < 1 ? -distance : distance;
        Vector3 position = transform.position;
        position.x += distance;

        SunAnim sunAnim = go.GetComponent<SunAnim>();
        if (sunAnim != null) sunAnim.JumpTo(position);
    }

    // 当植物死亡时，移除所有被施加的 Buff 效果
    protected override void Die()
    {
        foreach (var p in currentlyBuffedPlants)
        {
            if (p != null) p.RemoveWheatBuff();
        }
        currentlyBuffedPlants.Clear();

        base.Die();
    }

    // 在 Unity 编辑器中可视化显示 Buff 范围（以 wheatRegion 碰撞体的边界绘制，用于调试）
    private void OnDrawGizmosSelected()
    {
        if (wheatRegion == null) return;
        Collider2D regionCollider = wheatRegion.GetComponent<Collider2D>();
        if (regionCollider == null) return;

        Gizmos.color = new Color(1f, 0.8f, 0f, 0.3f);
        Gizmos.DrawCube(wheatRegion.transform.position, regionCollider.bounds.size);
    }

    public void PlayGoldRingEffect(Vector3 position)
    {
        GameObject effect = Instantiate(AuraRingPrefab, position, Quaternion.identity);
        Destroy(effect, 1.1f);  // 1.1 秒后销毁特效
    }


}
