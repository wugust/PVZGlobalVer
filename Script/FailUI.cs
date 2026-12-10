using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FailUI : MonoBehaviour
{
    public UIShake uiShake;
    private Animator anim;
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
    private void Start()
    {
        Hide();
    }

    public void Hide()
    {
        anim.enabled = false;
    }

    public void Show()
    {
        anim.enabled = true;
    }
    public void Shake()
    {
        uiShake.StartShake();
    }

    public void Stopshake()
    {
        uiShake.StopShake();
    }


}
