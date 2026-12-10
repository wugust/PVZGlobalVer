using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class cardSPt : card
{
    [Header("图片资源引用")]
    [SerializeField] private Sprite sun400;
    [SerializeField] private Sprite sun350;
    [SerializeField] private Sprite sun300;
    [SerializeField] private Sprite sun250;
    [SerializeField] private Sprite sun200;

    public GameObject cards;
    private Sprite[] sprites;
    private int currentIndex;
    

    void Start()
    {
        if (sun400 == null || sun350 == null || sun300 == null || sun250 == null || sun200 == null)
        {
            Debug.LogError("有未赋值的图片资源！");
            return;
        }


        sprites = new Sprite[] { sun400, sun350, sun300, sun250, sun200 };
        currentIndex = 0; // 初始索引为 0，对应 sun400

        


    }

    void switchUpdate()
    {
        if (HandManager.Instance != null && HandManager.Instance.LastPlantWasSpecial)
        {
            // 【切换到下一个 Sprite】
            if (currentIndex < sprites.Length - 1) // 如果当前索引未到数组末尾
            {
                currentIndex++; // 移动到下一个索引
                cards.GetComponent<Image>().sprite = sprites[currentIndex];
                Debug.Log("切换为 " + sprites[currentIndex].name);

                // 【重置 HandManager 的 LastPlantWasSpecial 状态】
                
            }
            else
            {
                Debug.Log("已经切换到最后一个 Sprite，不再继续切换！");
            }
        }


    }

}
