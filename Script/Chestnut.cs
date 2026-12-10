using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Chestnut : Plant
{

    public int Num = 0;
    public GameObject Bullet;
    public Transform[] bulletPoints;
    [HideInInspector]
    public List<Zombie> targetZombies = new List<Zombie>(); // 区域内的僵尸
    private List<int> bulletAssignment = new List<int>();   // 每个僵尸分配的子弹数


    // Start is called before the first frame update
    

    // Update is called once per frame
    void Update()
    {
        
    }

    void Attack()
    {
        int zombieCount = targetZombies.Count;
        if (zombieCount == 0) return;

        // 计算每个僵尸分配的子弹数
        int baseCount = 4 / zombieCount;
        int remain = 4 % zombieCount;
        int bulletIdx = 0;

        for (int i = 0; i < zombieCount; i++)
        {
            int assign = baseCount + (i < remain ? 1 : 0);
            for (int j = 0; j < assign; j++)
            {
                if (bulletIdx >= bulletPoints.Length) break;
                GameObject bulletObj = Instantiate(Bullet, bulletPoints[bulletIdx].position, Quaternion.identity);
                bulletObj.GetComponent<ChestnutBullet>().SetTarget(targetZombies[i].transform);
                bulletIdx++;
            }
        }
    }

    public void Count()
    {
        // 获取ChestRegion内的僵尸
        ChestRegion region = GetComponentInChildren<ChestRegion>();
        if (region == null) return;

        targetZombies = region.GetZombiesInRegion();
        int zombieCount = targetZombies.Count;

        if (zombieCount == 0)
        {
            anim.SetBool("enemy", false);
            Debug.Log("没有僵尸");
            return;
        }

        // 分配子弹
        bulletAssignment.Clear();
        int baseCount = 4 / zombieCount;
        int remain = 4 % zombieCount;
        for (int i = 0; i < zombieCount; i++)
        {
            bulletAssignment.Add(baseCount + (i < remain ? 1 : 0));
        }

        // 执行Attack
        Attack();
    }

    void Reload()
    {
        if(Num == 0)
        {
            anim.SetBool("enemy", false);
        }
    }


}