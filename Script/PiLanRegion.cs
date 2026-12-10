using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class PiLanRegion : MonoBehaviour
{
    private int leftZombieNum = 0;
    private int rightZombieNum = 0;
    public GameObject myPlant;

    private Dictionary<Collider2D, int> zombieSide = new Dictionary<Collider2D, int>();


    public BoxCollider2D myBox;
    // Start is called before the first frame update
    public void SetRegion()
    {
        myBox.size = new Vector2(6.4f, 0.5f);
        myBox.offset = new Vector2(0, 0);
        myBox.enabled = true;

        if (myPlant != null)
        {
            var anim = myPlant.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetBool("left", false);
                anim.SetBool("right", false);
            }
        }

        // Update is called once per frame
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        float centerX = myPlant.transform.position.x;
        float zombieX = collision.transform.position.x;


        int side = zombieX < centerX ? -1 : 1;

        // 防止重复计数：若已经记录则不再重复计数
        if (!zombieSide.ContainsKey(collision))
        {
            zombieSide[collision] = side;
            if (side == -1) leftZombieNum++;
            else rightZombieNum++;
        }

        UpdateAnimatorState();
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // 依据进入时记录的 side 减计数，避免僵尸穿过植物时左右判断不一致
        if (zombieSide.TryGetValue(collision, out int side))
        {
            if (side == -1) leftZombieNum = Mathf.Max(0, leftZombieNum - 1);
            else rightZombieNum = Mathf.Max(0, rightZombieNum - 1);
            zombieSide.Remove(collision);
        }

        PiLan pi = myPlant.GetComponent<PiLan>();
        if (pi != null)
        {
            if (leftZombieNum > 0)
                pi.LeftEnemy();
            else if (rightZombieNum > 0)
                pi.RightEnemy();
        }

        // 关键：僵尸离开后刷新动画状态，否则攻击动画无法退出
        UpdateAnimatorState();
    }

    private void Update()
    {
        // 兜底：僵尸被销毁（Destroy）且未触发 OnTriggerExit2D 时，清理残留计数，避免攻击状态卡住
        bool changed = false;
        List<Collider2D> dead = null;
        foreach (var kv in zombieSide)
        {
            if (kv.Key == null || !kv.Key.gameObject.activeInHierarchy)
            {
                if (dead == null) dead = new List<Collider2D>();
                dead.Add(kv.Key);
            }
        }
        if (dead != null)
        {
            foreach (var c in dead)
            {
                int side = zombieSide[c];
                if (side == -1) leftZombieNum = Mathf.Max(0, leftZombieNum - 1);
                else rightZombieNum = Mathf.Max(0, rightZombieNum - 1);
                zombieSide.Remove(c);
                changed = true;
            }
        }
        if (changed) UpdateAnimatorState();
    }

    private void UpdateAnimatorState()
    {
        if (myPlant == null) return;
        var anim = myPlant.GetComponent<Animator>();
        if (anim == null) return;

        if (leftZombieNum > 0)
        {
            anim.SetBool("left", true);
            anim.SetBool("right", false);
        }
        else if (rightZombieNum > 0)
        {
            anim.SetBool("left", false);
            anim.SetBool("right", true);
        }
        else
        {
            anim.SetBool("left", false);
            anim.SetBool("right", false);
        }
    }


}
