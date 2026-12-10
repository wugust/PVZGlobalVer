using System.Collections;
using UnityEngine;

public class ZhanguTest : MonoBehaviour
{
    public GameObject 轴心;

    private IEnumerator Start()
    {
        yield return new WaitForSeconds(2f);
        if (轴心 != null)
            Instantiate(轴心, transform.position, Quaternion.identity);
    }
}
