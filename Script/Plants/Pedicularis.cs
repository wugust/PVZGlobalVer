using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pedicularis : Plant 
{
    // Start is called before the first frame update
    public BoxCollider2D pedRegion;
    public PedWave pedWave;
    public Transform shootPoint;

    public new void Start()
    {
        currentMaxHP = HP; // 初始化血量
        OriginHP = HP;
        TransitionToDisable();
    }
    // Update is called once per frame
    void Update()
    {
        


    }

    public void Knock()
    {
        PedWave wave = Instantiate(pedWave, shootPoint.position, Quaternion.identity);
        // 获取子物体 PedRegion 上的脚本
        PedRegion region = GetComponentInChildren<PedRegion>();
        if (region == null) return;

        // 复制列表：注意遍历时先转为 List，防止在遍历过程中集合发生变化导致报错
        List<GameObject> targets = new List<GameObject>(region.enemiesInRange);

        foreach (GameObject target in targets)
        {
            if (target == null) continue;

            // 判断 A：是僵尸
            Zombie zombie = target.GetComponent<Zombie>();
            if (zombie != null)
            {
                zombie.Knockback(1.5f);
            }

            // 判断 B：是蝗虫
            Locust locust = target.GetComponent<Locust>();
            if (locust != null)
            {
                locust.StopEatingAndReturn();
            }
        }
    }





}
