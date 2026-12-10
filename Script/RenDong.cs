using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class RenDong : Plant
{
    public float shootDuration = 2.91f;
    public float shootTimer = 1.48f;
    public Transform shootPointTransform; 
    public RDBullet RDBulletPrefab;

    public float bulletSpeed = 5;
    public int atkValue = 20;
    
    public bool enableUpdateActive = false;

    void Start()
    {
        TransitionToDisable();
        OriginHP = HP;
    }
    protected override void EnableUpdate()
    {
        if (!enableUpdateActive) return; // 未激活直接返回fucking GitHub！！！

        shootTimer += Time.deltaTime;
        if (shootTimer > shootDuration)
        {
            Shoot();
            shootTimer = 0;

        }

    }

    public void ActivateEnableUpdate()
    {
        enableUpdateActive = true;
    }

    public void DeactivateEnableUpdate()
    {
        enableUpdateActive = false;
        shootTimer = 1.86f; // 可选：重置计时器
    }


    void Shoot()
    {
        // 实体化一个
        RDBullet pb1 = GameObject.Instantiate(RDBulletPrefab, shootPointTransform.position, Quaternion.identity);
        pb1.SetSpeed(bulletSpeed);
        pb1.SetATKValue(GetAtkValue(atkValue));

        
    }

   
    


}
