using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Laser : MonoBehaviour
{
    public int atkValue = 20; 
    private HashSet<Zombie> damagedZombies = new HashSet<Zombie>();
    private HashSet<NewZombie> damagedNewZombies = new HashSet<NewZombie>();

    // Start is called before the first frame update
    void Start()
    {
        float startX = transform.position.x;
        float length = 9.5f - startX;
        // 假设原始长度为1，这里只缩放x轴
        Vector3 scale = transform.localScale;
        scale.x = length / 7f;
        // 防止出现非正缩放，至少保持一个很小的正值
        scale.x = Mathf.Max(scale.x, 0.01f);
        transform.localScale = scale;
    }

    // Update is called once per frame
    void Destroy()
    {
        Destroy(gameObject);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            NewZombie newZom = collision.GetComponent<NewZombie>();
            if (newZom != null)
            {
                Debug.Log("NewZombie");
                newZom.TakeDamage(atkValue);
                damagedNewZombies.Add(newZom);
            }
            Zombie zombie = collision.GetComponent<Zombie>();
            if (zombie != null && !damagedZombies.Contains(zombie))
            {
                zombie.TakeDamage(atkValue);
                damagedZombies.Add(zombie);
            }
        }
    }
}
