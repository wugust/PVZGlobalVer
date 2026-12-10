using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocustZombie : NewZombie
{
    [Header("蝗虫技能设置")]
    public GameObject locustPrefab; // 在面板拖入蝗虫群预制体

    private bool hasTriggeredGrass = false; // 是否已经踩过草地

    // 重写父类的碰撞检测
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. 保留父类的逻辑（正常啃食碰到的植物）
        base.OnTriggerEnter2D(collision);

        // 2. 蝗虫僵尸的专属逻辑：踩到草地触发技能
        if (!hasTriggeredGrass && collision.gameObject.CompareTag("grass"))
        {
            hasTriggeredGrass = true;
            Debug.Log("[LocustZombie] 踩到草地，3秒后释放蝗虫！");

            // 开启蝗虫释放循环协程
            StartCoroutine(LocustSwarmRoutine());
        }
    }

    // 蝗虫技能循环协程
    private IEnumerator LocustSwarmRoutine()
    {
        // 第一次延迟 3 秒
        yield return new WaitForSeconds(3f);

        // 只要僵尸还没死，就一直循环释放
        while (currentHP > 0 && zombieState != ZombieState.Die)
        {
            SpawnLocust();

            // 之后每次间隔 10 秒
            yield return new WaitForSeconds(10f);
        }
    }

    // 生成并初始化蝗虫
    private void SpawnLocust()
    {
        // 获取场上所有的植物
        Plant[] allPlants = FindObjectsByType<Plant>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        // 如果场上没有植物，就不释放蝗虫
        if (allPlants.Length == 0) return;

        // 随机抽取一颗植物
        Plant targetPlant = allPlants[Random.Range(0, allPlants.Length)];

        // 在僵尸当前位置生成蝗虫群
        GameObject locustObj = Instantiate(locustPrefab, transform.position, Quaternion.identity);

        Locust locustScript = locustObj.GetComponent<Locust>();
        if (locustScript != null)
        {
            // 将目标植物和僵尸自己(作为主人)传递给蝗虫
            locustScript.Init(targetPlant, this);
        }
    }
}