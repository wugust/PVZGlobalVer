using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MilletBoom : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 爆炸命中：碰撞到 tag 为 Zombie 的物体时，令其眩晕（挂 BoxCollider2D 且 Is Trigger 勾选）
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            Zombie zombie = collision.GetComponent<Zombie>();
            if (zombie != null)
            {
                zombie.Dizzy(0.5f);
            }
        }
    }
}
