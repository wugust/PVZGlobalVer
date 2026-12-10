using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Firework : NewZombie
{
    public bool Fire = true;
    public GameObject FireworkPrefab;
    // Start is called before the first frame update
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Plant")
        {
            Plant plant = collision.GetComponent<Plant>();
            if (plant == null) return;
            if(Fire)
            {
                FireworkExplode();
                this.BeBlast();
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FireworkExplode()
    {
        Debug.Log("±¬Öñ±¬Õ¨");
        GameObject firework = Instantiate(FireworkPrefab, transform.position, transform.rotation);
    }
}
