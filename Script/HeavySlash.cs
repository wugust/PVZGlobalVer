using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeavySlash : MonoBehaviour
{
    // Start is called before the first frame update
    public int atkValue = 20;
    // Start is called before the first frame update
    void Start()
    {


    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            var z = collision.GetComponent<Zombie>();
            if (z != null)
            {
                z.TakeDamage(atkValue);
                z.Stun(0.15f); // 仅 Slash 造成伤害时触发  顿帧
            }
            Destroy(gameObject, 0.15f);
        }
    }
}
