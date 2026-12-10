using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class landlord : NewZombie
{
    public GameObject locustPrefab;
    public GameObject Region;
    // Start is called before the first frame update
    

    private void Whip()
    {
        Debug.Log("抽鞭子");
        anim.SetTrigger("Whip");

    }

    public void ReleaseLocusts()
    {
        Plant[] allPlants = FindObjectsByType<Plant>(FindObjectsInactive.Include, FindObjectsSortMode.None);

        if (allPlants.Length == 0) return;

        List<Plant> wheatPlants = new List<Plant>();
        List<Plant> nonWheatPlants = new List<Plant>();

        foreach (Plant plant in allPlants)
        {
            if (plant.GetComponent<Wheat>() != null)
            {
                wheatPlants.Add(plant);
            }
            else
            {
                nonWheatPlants.Add(plant);
            }
        }

        if (wheatPlants.Count == 0)
        {
            List<Plant> randomTargets = new List<Plant>(allPlants);
            Shuffle(randomTargets);

            int count = Mathf.Min(3, randomTargets.Count);
            for (int i = 0; i < count; i++)
            {
                SpawnLocust(randomTargets[i]);
            }
        }
        else
        {
            Plant targetWheat = wheatPlants[Random.Range(0, wheatPlants.Count)];
            SpawnLocust(targetWheat);

            List<Plant> remainingPlants = new List<Plant>(allPlants);
            remainingPlants.Remove(targetWheat);
            Shuffle(remainingPlants);

            int additionalCount = Mathf.Min(2, remainingPlants.Count);
            for (int i = 0; i < additionalCount; i++)
            {
                SpawnLocust(remainingPlants[i]);
            }
        }
    }

    private void SpawnLocust(Plant targetPlant)
    {
        GameObject locustObj = Instantiate(locustPrefab, transform.position, Quaternion.identity);
        Locust locustScript = locustObj.GetComponent<Locust>();
        if (locustScript != null)
        {
            locustScript.Init(targetPlant, this);
        }
    }

    private void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);
            T temp = list[i];
            list[i] = list[randomIndex];
            list[randomIndex] = temp;
        }
    }

    private void HealAround()
    {
        Debug.Log("治疗周围");
        if (Region != null)
        {
            BoxCollider2D boxCollider = Region.GetComponent<BoxCollider2D>();
            if (boxCollider == null)
            {
                boxCollider = Region.AddComponent<BoxCollider2D>();
                boxCollider.isTrigger = true;
            }
            
            Collider2D[] colliders = Physics2D.OverlapBoxAll(Region.transform.position, boxCollider.size, 0f);
            foreach (Collider2D collider in colliders)
            {
                Zombie zombie = collider.GetComponent<Zombie>();
                
                if (zombie != null)
                {
                    zombie.HealByPercent(0.5f);
                    Debug.Log("治疗" + zombie.name);
                }
            }
        }
    }
    public override void BeBlast()
    {
        TakeDamage(1800);
    }

}
