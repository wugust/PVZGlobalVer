using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Millet : Plant
{
    [Header("攻击设置")]
    
    public int atkDamage = 40;
    public GameObject milletBulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 8f;
    public float bulletArcHeight = 1.5f;

    [Header("丰收范围设置")]
    public float harvestRegionHeight = 3.2f;

    private float atkTimer = 0f;
    private Animator anim;
    private int milletBuffStacks = 0;
    private bool hasBloomed = false; // 确保每次丰收只触发一次，或根据你的需求调整
    private bool isHarvestBuffed = false;
    private BoxCollider2D regionCol;
    private float originalRegionHeight;
    // 每帧检查 BUFF 状态
    void Update()
    {
        // 逻辑：如果处于丰收范围内 (milletBuffStacks > 0) 且还未开花
        if (totalHarvestStacks > 0 && !hasBloomed)
        {
            TriggerBloom();
        }
    }

    protected override void Start()
    {
        base.Start();
        anim = GetComponent<Animator>();
        if (Region != null)
            regionCol = Region.GetComponent<BoxCollider2D>();
        if (regionCol != null)
            originalRegionHeight = regionCol.size.y;
    }

    void TriggerBloom()
    {
        hasBloomed = true;
        // 1. 触发动画
        isHarvestBuffed = true;
        anim.SetBool("bloom", true);
        ExpandRegion();//bloom为true，启用丰收状态动画

        
    }
    private void ExpandRegion()
        {
            if (regionCol == null) return;
            Vector2 size = regionCol.size;
            size.y = harvestRegionHeight;
            regionCol.size = size;
        }
    private void RestoreRegion()
    {
        if (regionCol == null) return;
        Vector2 size = regionCol.size;
        size.y = originalRegionHeight;
        regionCol.size = size;
    }

    

    private void TryAttack()
    {
        List<Zombie> zombies = GetZombiesInRegion();
        if (zombies.Count == 0) return;

        if (isHarvestBuffed)
            FireHarvestBullets(zombies);
        else
            FireNormalBullet(zombies);
    }
    private void FireNormalBullet(List<Zombie> zombies)
    {
        Zombie target = GetLeftmost(zombies);
        if (target == null) return;
        SpawnBullet(target.transform.position);
    }


    private void FireHarvestBullets(List<Zombie> zombies)
    {
        Dictionary<int, List<Zombie>> rowGroups = new Dictionary<int, List<Zombie>>();
        foreach (var z in zombies)
        {
            if (z == null) continue;
            int r = z.pos_row;
            if (!rowGroups.ContainsKey(r))
                rowGroups[r] = new List<Zombie>();
            rowGroups[r].Add(z);
        }

        List<int> rows = new List<int>(rowGroups.Keys);

        for (int i = 0; i < 3; i++)
        {
            if (i < rows.Count)
            {
                Zombie target = GetLeftmost(rowGroups[rows[i]]);
                if (target != null)
                    SpawnBullet(target.transform.position);
            }
            else
            {
                Zombie target = GetLeftmost(zombies);
                if (target != null)
                    SpawnBullet(target.transform.position);
            }
        }
    }

    private Zombie GetLeftmost(List<Zombie> list)
    {
        Zombie result = null;
        float minX = float.MaxValue;
        foreach (var z in list)
        {
            if (z != null && z.transform.position.x < minX)
            {
                minX = z.transform.position.x;
                result = z;
            }
        }
        return result;
    }
    private void SpawnBullet(Vector3 targetPos)
    {
        if (milletBulletPrefab == null || firePoint == null) return;
        GameObject obj = Instantiate(milletBulletPrefab, firePoint.position, Quaternion.identity);
        MilletBullet bullet = obj.GetComponent<MilletBullet>();
        if (bullet != null)
            bullet.Init(targetPos, atkDamage, bulletSpeed, bulletArcHeight);
    }

    private List<Zombie> GetZombiesInRegion()
    {
        List<Zombie> result = new List<Zombie>();
        if (regionCol == null) return result;
        Collider2D[] hits = Physics2D.OverlapBoxAll(regionCol.bounds.center, regionCol.bounds.size, 0f);
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Zombie"))
            {
                Zombie z = hit.GetComponent<Zombie>();
                if (z != null)
                    result.Add(z);
            }
        }
        return result;
    }
}