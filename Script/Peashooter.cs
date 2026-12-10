using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Peashooter : Plant
{
    public float shootDuration = 2;
    public Transform shootPointTransform;
    public PeaBullet peaBulletPrefab;

    public float bulletSpeed = 5;
    public int atkValue = 20;

    private void Start()
    {
        TransitionToDisable();
    }


    protected virtual void Shoot()
    {
        PeaBullet pb= GameObject.Instantiate(peaBulletPrefab, shootPointTransform.position, Quaternion.identity);
        pb.SetSpeed(bulletSpeed);
        AudioManager.Instance.PlayClip(Config.shoot);
        pb.SetATKValue(atkValue);
    }


}
