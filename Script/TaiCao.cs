using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaiCao : Plant
{
    public Transform shootPoint;
    public TaiBullet bullet;
    public int SlashValue = 10;
    public GameObject SlashPrefab;

    // 引用 DetectZombie
    private DetectFar detect;
    private Animator animator; // 缓存自己的 Animator

    void Start()
    {
        TransitionToDisable();
        OriginHP = HP;

        // 获取 Region 下的 DetectZombie
        detect = transform.Find("Region").GetComponent<DetectFar>();
        if (detect != null)
        {
            detect.myPlant = gameObject; // 设置 myPlant 用于距离计算
            detect.SetRegion(); // 初始化检测区域
        }

        animator = GetComponent<Animator>();
    }

    void Update()
    {
        if (detect == null) return;

        int zombieCount = detect.ZombieCount;
        if (zombieCount > 0)
        {
            // 有僵尸：设置 enemy true，并根据最近距离判断 Far/Near
            
            float minDist = detect.MinDist;
            animator.SetBool("Far", minDist > 3.8f);
            animator.SetBool("Near", minDist <= 3.8f);
        }
        else
        {
            // 无僵尸：全部 false
            
            animator.SetBool("Far", false);
            animator.SetBool("Near", false);
        }
    }

    // Far 动画事件触发：射击
    void Shoot()
    {
        TaiBullet tb = Instantiate(bullet, shootPoint.position, Quaternion.identity);
        // 根据 TaiBullet 脚本添加速度/方向，例如：
        // tb.GetComponent<Rigidbody2D>().velocity = Vector2.right * 5f;
    }

    // Near 动画事件触发：斩击最近僵尸
    void Slash()
    {
        Transform nearest = detect?.NearestZombie;
        if (nearest != null)
        {
            Vector3 spawnPos = nearest.position;
            spawnPos.x = nearest.position.x - 0.3f; // x 减去 0.3，其余保持 nearest 的坐标

            // 生成斩击特效
            GameObject slash = Instantiate(SlashPrefab, spawnPos, Quaternion.identity);
            // 可选：1秒后销毁

        }
    }
}