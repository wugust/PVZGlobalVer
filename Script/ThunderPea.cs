using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ThunderPea : Plant
{
    public float shootDuration = 2;
    public Transform shootPointTransform;
    public ThunderBullet thunderBulletPrefab;

    public float bulletSpeed = 5;
    public int atkValue = 20;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void Shoot()
    {
        ThunderBullet tb= GameObject.Instantiate(thunderBulletPrefab, shootPointTransform.position, Quaternion.identity);
        
        AudioManager.Instance.PlayClip(Config.shoot);
        
        Debug.Log("ThunderPea Shoot"); 
    }
}
