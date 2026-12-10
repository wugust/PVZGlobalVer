using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq; // 用于方便的寻找目标

public class PlumBlossom : Plant
{
    public Transform shootPoint;
    public GameObject Mei;
    public GameObject BigMeiPrefab;

    private bool hasBloomed = false; // 确保每次丰收只触发一次，或根据你的需求调整

    // 每帧检查 BUFF 状态
    void Update()
    {
        // 逻辑：如果处于小麦范围内 (wheatBuffStacks > 0) 且还未开花
        if (wheatBuffStacks > 0 && !hasBloomed)
        {
            TriggerBloom();
        }
    }

    void TriggerBloom()
    {
        hasBloomed = true;
        // 1. 触发动画
        anim.SetBool("bloom", true);

        // 2. 发射大梅花
        ReleaseBigMei();
    }

    // 寻找全场最靠左（x坐标最小）的僵尸
    private Transform FindLeftmostZombie()
    {
        GameObject[] zombies = GameObject.FindGameObjectsWithTag("Zombie");
        if (zombies.Length == 0) return null;

        GameObject leftmost = zombies[0];
        float minX = leftmost.transform.position.x;

        foreach (GameObject z in zombies)
        {
            if (z.transform.position.x < minX)
            {
                minX = z.transform.position.x;
                leftmost = z;
            }
        }
        return leftmost.transform;
    }

    private void ReleaseBigMei()
    {
        Transform target = FindLeftmostZombie();
        if (target == null) return;

        GameObject go = Instantiate(BigMeiPrefab, shootPoint.position, Quaternion.identity);
        BigMei bigMeiScript = go.GetComponent<BigMei>();

        if (bigMeiScript != null)
        {
            bigMeiScript.Init(target);
        }
    }

    // 基础射击逻辑（由动画事件调用）
    private void Shoot()
    {
        Instantiate(Mei, shootPoint.position, Quaternion.identity);
    }
}