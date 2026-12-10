using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShanPutao : Plant
{
    // Start is called before the first frame update
    public Transform shootPointTransform;
    public SPBullet SPBulletPrefab;

    public float bulletSpeed = 5;
    public int atkValue = 40;

    void Shoot()
    {
        SPBullet pb = GameObject.Instantiate(SPBulletPrefab, shootPointTransform.position, Quaternion.identity);
        pb.SetSpeed(bulletSpeed);
        AudioManager.Instance.PlayClip(Config.shoot);
        pb.SetATKValue(atkValue);
    }
}
