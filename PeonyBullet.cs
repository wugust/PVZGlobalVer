using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeonyBullet : MonoBehaviour
{
    public float speed = 3;

    public int atkValue = 20;

    public void SetATKValue(int atkValue)
    {
        this.atkValue = atkValue;
    }

    public void SetSpeed(float speed)
    {
        this.speed = speed;
    }
    private void Start()
    {
        Destroy(gameObject, 10);
    }




    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            AudioManager.Instance.PlayClip(Config.hit, 2);
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
        }
    }




}
