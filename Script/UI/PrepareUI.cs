using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PrepareUI : MonoBehaviour
{
    private Animator anim;
    private Action onComplete;
    void Start()
    {
        anim = GetComponent<Animator>();
        anim.enabled = false;
    }
    public void Show(Action onComplete)
    {
        this.onComplete = onComplete;
        anim.enabled = true;
        AudioManager.Instance.PlayClip(Config.ready);
    }
    void OnShowComplete()
    {
        onComplete?.Invoke();
    }
}
