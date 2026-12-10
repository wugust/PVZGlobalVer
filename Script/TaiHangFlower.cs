using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TaiHangFlower : Plant
{
    public Transform left;
    public Transform right;

    public GameObject Laser;
    // Start is called before the first frame update
    private void Start()
    {
        Region.GetComponent<DetectZombie>().SetRegion();
        OriginHP = HP;
        TransitionToDisable();
    }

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
    private void Die()
    {
        Destroy(gameObject);
    }
    private void Attack()
    {

    }
    private void leftShoot()
    {
        GameObject lsL = GameObject.Instantiate(Laser, left.position, Quaternion.identity);
    }
    private void rightShoot()
    {
        GameObject lsR = GameObject.Instantiate(Laser, right.position, Quaternion.identity);
    }
    
}
