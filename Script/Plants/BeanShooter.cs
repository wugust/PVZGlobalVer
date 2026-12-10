using System.Collections;
using UnityEngine;

public class BeanShooter : Plant
{
    [Header("子弹")]
    public GameObject beanBulletPrefab;
    public Transform firePoint;
    public float bulletSpeed = 5f;
    public int atkValue = 20;

    [Header("间隔")]
    public float bulletInterval = 0.15f;

    [Header("豇豆捆子")]
    public float vineChance = 0.1f;
    public Sprite vineSprite;

    private int bulletsPerShot = 3;

    /// <summary>
    /// 在攻击动画事件帧中调用
    /// </summary>
    public void Shoot()
    {
        StartCoroutine(ShootRoutine());
    }

    private IEnumerator ShootRoutine()
    {
        for (int i = 0; i < bulletsPerShot; i++)
        {
            if (beanBulletPrefab == null || firePoint == null) continue;

            GameObject obj = Instantiate(beanBulletPrefab, firePoint.position, Quaternion.identity);
            BeanBullet bullet = obj.GetComponent<BeanBullet>();
            if (bullet == null) continue;

            bool isVine = Random.value < vineChance;
            bullet.Init(atkValue, bulletSpeed, isVine, vineSprite, this);

            yield return new WaitForSeconds(bulletInterval);
        }
    }

    public int GetShootAtk() => GetAtkValue(atkValue);
}
