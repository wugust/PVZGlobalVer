using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RDBullet : MonoBehaviour
{
    public float speed = 3;

    public int atkValue = 20;
    public GameObject RDBulletHitPrefab;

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
        if (collision.tag == "Zombie" || collision.tag == "DidaoZombie")
        {
            AudioManager.Instance.PlayClip(Config.hit);
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            GameObject go = GameObject.Instantiate(RDBulletHitPrefab, transform.position, Quaternion.identity);
            Destroy(go, 1);
        }
    }






}
