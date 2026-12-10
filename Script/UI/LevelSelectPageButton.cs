using UnityEngine;

/// <summary>
/// 页面切换按钮组件：挂载在每个"切换背景"的按钮上。
///
/// 使用方式：
/// 1. 在 Inspector 里填 pageIndex = 要切换到的目标页索引（0=背景1 1=背景2 2=背景3）；
///    例如背景1里的"下一页"按钮填 1，背景2里的"上一页"按钮填 0；
/// 2. 把按钮的 Button.OnClick 绑定本组件的 OnClick()（无参数方法，Inspector 中必定可选），
///    选中后会调用选关Bg上的 LevelSelect.ShowPage(pageIndex)。
/// </summary>
public class LevelSelectPageButton : MonoBehaviour
{
    [Header("目标页索引（0=背景1 1=背景2 2=背景3）")]
    public int pageIndex = 0;

    [Tooltip("选关Bg上的 LevelSelect 脚本（不填则自动查找）")]
    public LevelSelect levelSelect;

    /// <summary>按钮 OnClick 绑定的入口（无参数，Inspector 必定可选）</summary>
    public void OnClick()
    {
        if (levelSelect == null)
        {
            levelSelect = FindObjectOfType<LevelSelect>();
        }
        if (levelSelect == null)
        {
            Debug.LogError("[LevelSelectPageButton] 场景中没有 LevelSelect 脚本！请挂载在选关Bg上");
            return;
        }

        levelSelect.ShowPage(pageIndex);
    }
}
