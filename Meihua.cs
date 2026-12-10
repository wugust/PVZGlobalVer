using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Meihua : MonoBehaviour
{
    public float speed = 3;

    public int atkValue = 40;
    // Start is called before the first frame update
    private void Start()
    {
        Destroy(gameObject, 10);
    }

    public float selfRotateSpeed = 200f; // 可以在面板调节速度和正负（方向）

    void Update()
    {
        // 直线移动
        transform.Translate(Vector3.right * speed * Time.deltaTime, Space.World);
        // 自转
        transform.Rotate(0, 0, selfRotateSpeed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Zombie")
        {
            
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            
        }
    }
}
