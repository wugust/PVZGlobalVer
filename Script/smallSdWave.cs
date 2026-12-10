using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class smallSdWave : MonoBehaviour
{
    public float speed = 3;

    public int atkValue = 20;
    public GameObject HitPrefab;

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
        Destroy(gameObject, 1);
    }
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Zombie")
        {
            Destroy(this.gameObject);
            collision.GetComponent<Zombie>().TakeDamage(atkValue);
            GameObject go = GameObject.Instantiate(HitPrefab, transform.position, Quaternion.identity);
            Destroy(go, 1);
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.right * speed * Time.deltaTime);
    }
}
