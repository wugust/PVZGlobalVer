using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LastwaveUI : MonoBehaviour
{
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
        AudioManager.Instance.PlayClip(Config.final);
    }
}
