using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class bird : Zombie
{

    public override void Dead()
    {
        base.Dead();
    }
        protected override void DestroySelfAfterDelay()
        {
        // 不执行任何操作，或者执行其他逻辑
        // 这里直接不调用 Destroy 方法
        Destroy(gameObject); // 立刻销毁自身
        }

    

    private IEnumerator SpawnAfterDelay()
        {
        yield return new WaitForSeconds(2f); // 等待2秒
        Debug.Log("羽毛");
        GameObject.Instantiate(zombieHeadPrefab, transform.position, Quaternion.identity);
        }
}







