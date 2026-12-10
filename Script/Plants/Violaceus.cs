using System.Collections.Generic;
using UnityEngine;

public class Violaceus : Plant
{
    [Header("Buff«¯”Ú")]
    public Collider2D buffRegion;
    public float healInterval = 5f;
    public float healPercent = 0.2f;

    private List<Plant> buffedPlants = new List<Plant>();
    private float healTimer = 0f;

    protected override void Start()
    {
        base.Start();
        if (buffRegion == null)
        {
            Transform regionTrans = transform.Find("buffRegion");
            if (regionTrans != null)
                buffRegion = regionTrans.GetComponent<Collider2D>();
        }
    }

    protected override void EnableUpdate()
    {
        UpdateBuff();

        healTimer += Time.deltaTime;
        if (healTimer >= healInterval)
        {
            healTimer = 0f;
            HealAllBuffedPlants();
        }
    }

    private void UpdateBuff()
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
                if (p != null)
                    plantsInArea.Add(p);
            }
        }

        foreach (var p in plantsInArea)
        {
            if (!buffedPlants.Contains(p))
            {
                p.AddViolaceusBuff();
                buffedPlants.Add(p);
            }
        }

        for (int i = buffedPlants.Count - 1; i >= 0; i--)
        {
            Plant p = buffedPlants[i];
            if (p == null || !plantsInArea.Contains(p))
            {
                if (p != null) p.RemoveViolaceusBuff();
                buffedPlants.RemoveAt(i);
            }
        }
    }

    private void HealAllBuffedPlants()
    {
        foreach (var p in buffedPlants)
        {
            if (p == null) continue;
            int healAmount = Mathf.RoundToInt(p.OriginHP * healPercent);
            p.HP += healAmount;
            if (p.HP > p.MaxHP)
                p.HP = p.MaxHP;
        }
    }

    protected override void Die()
    {
        foreach (var p in buffedPlants)
        {
            if (p != null) p.RemoveViolaceusBuff();
        }
        buffedPlants.Clear();
        base.Die();
    }
}
