using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.UIElements;

public class PiLan : Plant
{
    public Transform rightPoint;
    public Transform leftPoint;
    public GameObject rightSmallWave;
    public GameObject leftSmallWave;
    public GameObject leftBigWave;
    public GameObject rightBigWave;

    // 各方向独立计数：调用两次 Small 后第三次生成 Big（然后重置）
    private int rightCounter = 0;
    private int leftCounter = 0;
    // Start is called before the first frame update
    private void Start()
    {
        TransitionToDisable();
        OriginHP = HP;
    }

    // Update is called once per frame
    void Attack()
    {
        
    }

    
    public void RightEnemy()
    {
        rightCounter++;
        if (rightCounter >= 3)
        {
            // 生成 big，重置计数
            
              Instantiate(rightBigWave, rightPoint.position, Quaternion.identity);
            
            rightCounter = 0;
        }
        else
        {
            // 生成 small
            
              Instantiate(rightSmallWave, rightPoint.position, Quaternion.identity);
            
        }
    }
    public override void TransitionToEnable()
    {
        plantState = PlantState.Enable;
        GetComponent<Animator>().enabled = true;
        GetComponent<Collider2D>().enabled = true;

        // 判断Region是否有DetectZombie脚本再执行SetRegion


        if (Region != null)
        {
            Region.GetComponent<Collider2D>().enabled = true;
            Region.GetComponent<PiLanRegion>().SetRegion();
            Debug.Log("Setregion");
        }

    }
    public void LeftEnemy()
    {
        
        leftCounter++;
        if (leftCounter >= 3)
        {
            
              Instantiate(leftBigWave, leftPoint.position, Quaternion.identity);
            leftCounter = 0;
        }
        else
        {
            
              Instantiate(leftSmallWave, leftPoint.position, Quaternion.identity);
        }
    }



}
