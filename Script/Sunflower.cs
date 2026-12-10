using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sunflower : Plant
{
    public float produceDuration = 5;
    private float produceTimer = 0;


    public GameObject sunPrefab;
    public float jumpMinDistance = 0.3f;
    public float jumpMaxDistance = 1;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }

    protected override void EnableUpdate()
    {
        produceTimer += Time.deltaTime;

        // 【核心修改】：获取动态的生产间隔
        float currentDuration = GetProduceDuration(produceDuration);

        if (produceTimer > currentDuration)
        {
            produceTimer = 0;
            anim.SetTrigger("IsGlowing");
        }
    }

    public void ProduceSun()
    {
        GameObject go = GameObject.Instantiate(sunPrefab, transform.position,Quaternion.identity);

        float distance = Random.Range(jumpMinDistance, jumpMaxDistance);
        distance = Random.Range(0, 2) < 1 ? -distance : distance;
        Vector3 position = transform.position;
        position.x += distance;

        go.GetComponent<SunAnim>().JumpTo(position);
    }
}
