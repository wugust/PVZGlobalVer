using System.Collections.Generic;
using UnityEngine;

public class GreenOnion : Plant
{
    [Header("óË°å")]
    public Tablet tablet;

    [Header("ÉíºóBuff")]
    public float buffMultiplier = 1.1f;
    public float harvestBuffMultiplier = 1.2f;

    [Header("¹¥»÷·¶Î§")]
    public float cellWidth = 1.2f;

    private float currentBuff;
    private BoxCollider2D regionCol;
    private float originalRegionWidth;
    private float originalRegionOffset;
    private bool hasHarvest;
    private Collider2D buffRegion;
    private List<Plant> buffedPlants = new List<Plant>();

    public override void TransitionToEnable()
    {
        plantState = PlantState.Enable;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        if (Rice.GlobalRiceStacks > 0)
        {
            riceBuffStacks = Rice.GlobalRiceStacks;
            RefreshBuffEffects();
        }

        if (Region != null)
            Region.GetComponent<Collider2D>().enabled = true;
    }

    protected override void Start()
    {
        base.Start();
        currentBuff = buffMultiplier;

        if (Region != null)
        {
            regionCol = Region.GetComponent<BoxCollider2D>();
            if (regionCol != null)
            {
                originalRegionWidth = regionCol.size.x;
                originalRegionOffset = regionCol.offset.x;
            }
        }

        Transform bufTrans = transform.Find("buffRegion");
        if (bufTrans != null)
            buffRegion = bufTrans.GetComponent<Collider2D>();
    }

    protected override void EnableUpdate()
    {
        UpdateBehindBuff();

        if (tablet != null)
        {
            bool enemy = anim.GetBool("enemy");
            tablet.SetEnemy(enemy);
        }
    }

    public override void RefreshBuffEffects()
    {
        base.RefreshBuffEffects();

        bool newHasHarvest = (totalHarvestStacks > 0);
        if (newHasHarvest != hasHarvest)
        {
            hasHarvest = newHasHarvest;
            currentBuff = hasHarvest ? harvestBuffMultiplier : buffMultiplier;
            UpdateRegion();
        }
    }

    private void UpdateBehindBuff()
    {
        if (buffRegion == null) return;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            buffRegion.bounds.center, buffRegion.bounds.size, 0f);

        List<Plant> plantsInArea = new List<Plant>();
        foreach (var hit in hits)
        {
            if (hit.CompareTag("Plant"))
            {
                Plant p = hit.GetComponent<Plant>();
                if (p != null && p != this)
                    plantsInArea.Add(p);
            }
        }

        foreach (var p in plantsInArea)
        {
            if (!buffedPlants.Contains(p))
            {
                p.AddGreenOnionBuff(currentBuff);
                buffedPlants.Add(p);
            }
        }

        for (int i = buffedPlants.Count - 1; i >= 0; i--)
        {
            Plant p = buffedPlants[i];
            if (p == null || !plantsInArea.Contains(p))
            {
                if (p != null) p.RemoveGreenOnionBuff();
                buffedPlants.RemoveAt(i);
            }
        }
    }

    private void UpdateRegion()
    {
        if (regionCol == null) return;

        float extra = hasHarvest ? cellWidth : 0f;

        Vector2 size = regionCol.size;
        size.x = originalRegionWidth + extra;
        regionCol.size = size;

        Vector2 offset = regionCol.offset;
        offset.x = originalRegionOffset + extra / 2f;
        regionCol.offset = offset;
    }

    public void ThrowTablet()
    {
        if (tablet != null)
            tablet.Throw();
    }

    protected override void Die()
    {
        foreach (var p in buffedPlants)
        {
            if (p != null) p.RemoveGreenOnionBuff();
        }
        buffedPlants.Clear();
        base.Die();
    }

    private void OnDestroy()
    {
        foreach (var p in buffedPlants)
        {
            if (p != null) p.RemoveGreenOnionBuff();
        }
        buffedPlants.Clear();
    }
}
