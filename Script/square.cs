using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class square : MonoBehaviour
{
    public bool 占有 = false;
    public int 层数;

    // Update is called once per frame
    void Update()
    {
        if(transform.childCount > 0)
        {
            占有 = true;
        }
        else 
        { 
            占有 = false; 
        }

         
        
    }
}
