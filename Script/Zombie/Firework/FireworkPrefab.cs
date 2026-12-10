using System.Collections.Generic;
using UnityEngine;

public class FireworkPrefab : MonoBehaviour
{
    private BoxCollider2D myCol;
    private HashSet<Plant> hitPlants = new HashSet<Plant>();

    private void Start()
    {
        myCol = GetComponent<BoxCollider2D>();
        Destroy(gameObject, 1f);
    }

    private void Update()
    {
        if (myCol == null) return;

        Collider2D[] hits = Physics2D.OverlapBoxAll(
            myCol.bounds.center, myCol.bounds.size, 0f);

        foreach (var hit in hits)
        {
            if (!hit.CompareTag("Plant")) continue;
            Plant plant = hit.GetComponent<Plant>();
            if (plant == null || hitPlants.Contains(plant)) continue;

            hitPlants.Add(plant);
            plant.BeBoom();
        }
    }
}
