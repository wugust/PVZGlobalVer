using System.Collections.Generic;
using UnityEngine;

public class PedRegion : MonoBehaviour
{
    public GameObject myPlant;
    // 使用 HashSet 确保同一个敌人不会被重复记录
    public HashSet<GameObject> enemiesInRange = new HashSet<GameObject>();

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie") || collision.CompareTag("Locust"))
        {
            Debug.Log("PedRegion: " + collision.gameObject.name + " entered");
            enemiesInRange.Add(collision.gameObject);
            UpdateAnimator(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Zombie") || collision.CompareTag("Locust"))
        {
            enemiesInRange.Remove(collision.gameObject);
            if (enemiesInRange.Count == 0)
            {
                UpdateAnimator(false);
            }
        }
    }

    private void UpdateAnimator(bool hasEnemy)
    {
        Animator anim = myPlant.GetComponent<Animator>();
        if (anim != null) anim.SetBool("enemy", hasEnemy);
    }
}