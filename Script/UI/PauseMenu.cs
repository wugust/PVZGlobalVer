using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

/// <summary>
/// 关卡暂停功能：按 ESC 暂停/恢复，暂停时 Time.timeScale=0 冻结世界。
///
/// 使用方式（UI 由你自行搭建）：
///   1. 新建一个物体挂本脚本（该物体需始终保持激活）
///   2. 在 Inspector 中拖入：
///      - pausePanel：按下 ESC 时要显示/隐藏的暂停面板物体（含背景 Image 的那一层）
///      - resumeButton：继续游戏按钮
///      - menuButton：返回主菜单按钮
///      - mainMenuSceneName：返回主菜单要加载的场景名（为空则点击时仅警告）
///   3. 运行时 ESC 切换暂停；点两个按钮分别恢复 / 返回主菜单。
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [Header("暂停面板（ESC 时显示/隐藏的物体，建议为子物体）")]
    public GameObject pausePanel;

    [Header("按钮（拖入场景中已配好的 Button 组件）")]
    public Button resumeButton;   // 继续游戏
    public Button menuButton;     // 返回主菜单

    [Header("行为")]
    public string mainMenuSceneName = "MainMenu";   // 返回主菜单要加载的场景名

    private bool isPaused = false;

    private void Start()
    {
        // 未拖入时尝试自动查找子物体
        if (pausePanel == null && transform.Find("PausePanel") != null)
        {
            pausePanel = transform.Find("PausePanel").gameObject;
        }

        if (resumeButton != null) resumeButton.onClick.AddListener(Resume);
        else Debug.LogWarning("[PauseMenu] resumeButton 未绑定，无法点击继续");

        if (menuButton != null) menuButton.onClick.AddListener(BackToMainMenu);
        else Debug.LogWarning("[PauseMenu] menuButton 未绑定，无法返回主菜单");

        // 初始隐藏暂停面板
        if (pausePanel != null)
        {
            if (pausePanel == gameObject)
                Debug.LogWarning("[PauseMenu] pausePanel 不要绑定到挂本脚本的物体上，否则隐藏后脚本会失效");
            else
                pausePanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[PauseMenu] pausePanel 未绑定，暂停时将只冻结时间不显示 UI");
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        SetPaused(!isPaused);
    }

    public void SetPaused(bool paused)
    {
        isPaused = paused;
        if (pausePanel != null) pausePanel.SetActive(paused);
        Time.timeScale = paused ? 0f : 1f;   // 冻结/恢复所有基于缩放时间的逻辑（移动、动画、协程、DOTween……）
        AudioListener.pause = paused;        // 同时暂停所有音频
    }

    public void Resume()
    {
        SetPaused(false);
    }

    public void BackToMainMenu()
    {
        SetPaused(false);   // 先恢复时间再切场景
        if (string.IsNullOrEmpty(mainMenuSceneName))
        {
            Debug.LogWarning("[PauseMenu] mainMenuSceneName 未配置，无法返回主菜单");
            return;
        }
        SceneManager.LoadScene(mainMenuSceneName);
    }

    private void OnDestroy()
    {
        // 防止场景卸载时把全局时间永久冻结
        if (Time.timeScale == 0f) Time.timeScale = 1f;
        AudioListener.pause = false;
    }
}
