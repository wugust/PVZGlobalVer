using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PeonyBlast : MonoBehaviour
{
    public int atkValue = 10;
    private HashSet<Zombie> damagedZombies = new HashSet<Zombie>();
    public BoxCollider2D box;
    // Start is called before the first frame update
    void Start()
    {
        box = GetComponent<BoxCollider2D>();
        box.enabled = false;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Explode()
    {
        box.enabled = true;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie"))
        {
            
            Zombie zombie = collision.GetComponent<Zombie>();
            if (zombie != null && !damagedZombies.Contains(zombie))
            {
                zombie.BeBlast();
                damagedZombies.Add(zombie);
            }
        }
    }
    public void Remove()
    {
        Destroy(this.gameObject);
    }
}
