using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 选关界面逻辑：挂载在"选关Bg"（三个选关背景的父对象）上。
///
/// 场景结构：
///   选关Bg (本脚本 LevelSelect)
///   ├── 背景1（下挂选关按钮 + 切换按钮）
///   ├── 背景2（下挂选关按钮 + 切换按钮）
///   └── 背景3（下挂选关按钮 + 切换按钮）
///
/// 使用方式（由你自己在 Inspector 绑定）：
/// 1. 把三个背景子对象拖入本脚本的 pages 数组（顺序即显示顺序）；
/// 2. 每个选关按钮挂 LevelSelectButton 组件（填 modeId/levelId），
///    Button.OnClick 绑定该组件的 OnClick()；
/// 3. 每个切换按钮挂 LevelSelectPageButton 组件（填目标页索引 pageIndex），
///    Button.OnClick 绑定该组件的 OnClick()；
/// 4. 按下选关按钮后：把 modeId/levelId 写入静态参数（跨场景传递），
///    再加载战斗场景，战斗场景里的 ZombieManager 会自动应用所选关卡，
///    GameManager 按该关卡配置自动切换环境（风沙/高炉/丰收雨）与生成僵尸。
///
/// 例：冒险模式第2关 => modeId=1, levelId=2；挑战模式第1关 => modeId=2, levelId=1
/// </summary>
public class LevelSelect : MonoBehaviour
{
    [Header("战斗场景名（加载的目标场景，如 SampleScene）")]
    public string gameSceneName = "SampleScene";

    [Header("分页背景（三个选关背景子对象，顺序即显示顺序）")]
    public GameObject[] pages;

    [Header("默认显示第几页（0 开始，默认显示背景1）")]
    public int defaultPage = 0;

    private void Start()
    {
        ShowPage(defaultPage);
        defaultPage = 0;
    }

    /// <summary>切换到指定页（index 从 0 开始，0=背景1 1=背景2 2=背景3），其余页隐藏</summary>
    public void ShowPage(int index)
    {
        if (pages == null || pages.Length == 0)
        {
            Debug.LogWarning("[LevelSelect] 未配置 pages 数组，无法切换页面");
            return;
        }
        if (index < 0 || index >= pages.Length)
        {
            Debug.LogWarning($"[LevelSelect] 页面索引越界：{index}（共 {pages.Length} 页）");
            return;
        }

        for (int i = 0; i < pages.Length; i++)
        {
            if (pages[i] != null) pages[i].SetActive(i == index);
        }
        Debug.Log($"[LevelSelect] 切换到第 {index + 1} 页背景");
    }

    /// <summary>
    /// 选关入口：由按钮上的 LevelSelectButton 组件调用（也可以自行调用）。
    /// 跨场景把 id(模式) 与 levelId(关卡) 传给战斗场景的 ZombieManager。
    /// </summary>
    public void LoadLevel(int modeId, int levelId)
    {
        // 跨场景传递：选关场景没有 ZombieManager 实例，先存入静态参数
        ZombieManager.SetPendingLevel(modeId, levelId);

        Debug.Log($"[LevelSelect] 选择 模式 {modeId} 第 {levelId} 关，加载场景：{gameSceneName}");
        SceneManager.LoadScene(gameSceneName);
    }
}
