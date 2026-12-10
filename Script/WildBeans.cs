using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

public class WildBeans : Plant
{
    PlantState plantState = PlantState.Disable;

    public PeaBullet peaBulletPrefab;
    public Transform shootPointTransform;
    public float bulletSpeed = 10f;
    public int atkValue = 1;




    // Start is called before the first frame update
    private void Start()
    {
        TransitionToDisable();
        OriginHP = HP;
    }

    //private void Start()
    //{
    //    TransitionToEnable();
    //}

    // Update is called once per frame
    private void Update()
    {
        switch (plantState)
        {
            case PlantState.Disable:
                DisableUpdate();
                break;
            case PlantState.Enable:
                EnableUpdate();
                break;
            default:
                break;
        }
    }




    public void Shoot()
    { 
        PeaBullet pb = GameObject.Instantiate(peaBulletPrefab, shootPointTransform.position, Quaternion.identity);
        pb.SetSpeed(bulletSpeed);

        AudioManager.Instance.PlayClip(Config.shoot);
        pb.SetATKValue(GetAtkValue(atkValue));
    }



}
