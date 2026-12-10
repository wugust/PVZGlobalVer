using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 定义一个枚举，表示移动方向
public enum MoveDirection
{
    RightUp,    // 向右上方（45°）
    RightDown   // 向右下方（45°）
}

public class SmallSPB : MonoBehaviour
{
    

    public int atkValue = 10;
    // 移动速度
    public float speed = 5.0f; // 可在 Inspector 中调整

    // 方向向量
    private Vector3 direction;

    // 用户选择的移动方向（在 Inspector 面板中配置）
    public MoveDirection moveDirection = MoveDirection.RightUp;

    

    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }
    


    

    // Start 是在第一帧更新之前调用
    void Start()
    {
        
        Destroy(gameObject, 10);

        // 根据用户选择的方向，设置方向向量
        switch (moveDirection)
        {
            case MoveDirection.RightUp:
                direction = new Vector3(1, 1, 0);
                break;
            case MoveDirection.RightDown:
                direction = new Vector3(1, -1, 0);
                break;
            default:
                direction = new Vector3(1, 1, 0); // 默认为向右上方
                break;
        }

        // 归一化方向向量，确保移动速度一致
        direction = direction.normalized;
    }

    // Update 每帧都调用一次
    void Update()
    {
        // 更新游戏对象的位置
        transform.position += direction * speed * Time.deltaTime;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            
            
        }
    }
}
