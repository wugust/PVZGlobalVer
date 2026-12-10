using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SPBullet : MonoBehaviour
{
    public float speed = 5;

    public int atkValue = 40;
    public GameObject SPBulletHitPrefab;
    public Transform upShootPointTransform;
    public Transform downShootPointTransform;

    public GameObject smallBulletup;
    public GameObject smallBulletdown;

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
            Shoot();
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            GameObject go = GameObject.Instantiate(SPBulletHitPrefab, transform.position, Quaternion.identity);
            Destroy(go, 1);
        }
    }
    void Shoot()
    {
        // 实体化一个
        GameObject pb1 = GameObject.Instantiate(smallBulletup, upShootPointTransform.position, Quaternion.identity);

        GameObject pb2 = GameObject.Instantiate(smallBulletdown, downShootPointTransform.position, Quaternion.identity);

    }
}
