using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChestRegion : MonoBehaviour
{
    public GameObject myPlant;
    public BoxCollider2D myBox;
    private List<Zombie> zombiesInRegion = new List<Zombie>();


    public int zombieNum = 0;

    // Start is called before the first frame update
    void Start()
    {
        myBox.size = new Vector2(6.4f, 4);
        myBox.offset = new Vector2(0, 0);
        myBox.enabled = true;
        if (myPlant != null)
        {
            var anim = myPlant.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetBool("enemy", false);
            }
        }
    }
    // Update is called once per frame
    void Update()
    {
        



    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision == null) return;
        if (!collision.CompareTag("Zombie")) return;

        Zombie z = collision.GetComponent<Zombie>();
        if (z == null) return;

        if (!zombiesInRegion.Contains(z))
            zombiesInRegion.Add(z);

        if (zombieNum == 0 && myPlant != null)
        {
            var anim = myPlant.GetComponent<Animator>();
            if (anim != null) anim.SetBool("enemy", true);
        }

        zombieNum++;
        Chestnut chest = myPlant != null ? myPlant.GetComponent<Chestnut>() : null;
        if (chest != null) chest.Num++;
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision == null) return;
        if (!collision.CompareTag("Zombie")) return;

        Zombie z = collision.GetComponent<Zombie>();
        if (z == null) return;

        if (zombiesInRegion.Contains(z))
            zombiesInRegion.Remove(z);

        zombieNum = Mathf.Max(0, zombieNum - 1);
        Chestnut chest = myPlant != null ? myPlant.GetComponent<Chestnut>() : null;
        if (chest != null) chest.Num = Mathf.Max(0, chest.Num - 1);

        if (zombieNum == 0 && myPlant != null)
        {
            var anim = myPlant.GetComponent<Animator>();
            if (anim != null) anim.SetBool("enemy", false);
        }
    }

    public List<Zombie> GetZombiesInRegion()
    {
        // 返回当前区域内的僵尸列表
        return new List<Zombie>(zombiesInRegion);
    }


}
