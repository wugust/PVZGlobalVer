using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using DG.Tweening;

/// <summary>
/// 胜利界面：WinUI 下有一个 Image 子物体（胜利图标）。
/// 1. Show() 时用 DOTween 让该子物体做抛物线（向右移动 moveDistance、顶点高度 jumpHeight），
///    同时从出现到落地不断放大到 targetScale；
/// 2. 点击该子物体（自动挂 Button 绑定，也可手动绑定 OnWinObjectClicked）：
///    读取当前关卡的 id(模式) 与 levelId(关卡)，id 不变、levelId + 1，
///    通过 ZombieManager.SetPendingLevel 传给战斗场景后重新加载游戏场景。
/// </summary>
public class WinUI : MonoBehaviour
{
    [Header("点击跳转的胜利物体（WinUI 下的 Image 子物体），由本脚本做抛物线 + 放大")]
    public RectTransform winObject;

    [Header("抛物线参数（局部坐标：x 轴移动距离 / 顶点高度）")]
    public float moveDistance = 2f;
    public float jumpHeight = 2f;
    public float flyDuration = 1.5f;

    [Header("落地时的缩放")]
    public float targetScale = 2f;

    [Header("点击后加载的战斗场景名")]
    public string gameSceneName = "SampleScene";

    private Animator anim;
    private Vector3 startPos;
    private Vector3 startScale;
    private Tween flyTween;
    private bool clicked = false;
    private bool bound = false;

    private void Awake()
    {
        anim = GetComponent<Animator>();

        if (winObject == null)
        {
            Image img = GetComponentInChildren<Image>();
            if (img != null) winObject = img.rectTransform;
        }

        if (winObject != null)
        {
            startPos = winObject.localPosition;
            startScale = winObject.localScale;
            AutoBindClick();
        }
    }

    private void Start()
    {
        Hide();
    }

    public void Hide()
    {
        if (anim != null) anim.enabled = false;
        clicked = false;
        if (flyTween != null)
        {
            flyTween.Kill();
            flyTween = null;
        }
        if (winObject != null)
        {
            winObject.localPosition = startPos;
            winObject.localScale = startScale;
            winObject.gameObject.SetActive(false); // 初始/隐藏时子物体不显示
        }
    }

    public void Show()
    {
        if (winObject == null)
        {
            Debug.LogWarning("[WinUI] 未设置 winObject（WinUI 下的 Image 子物体）");
            return;
        }

        if (anim != null) anim.enabled = true;
        AudioManager.Instance.PlayClip("win");

        // 显示子物体，重置起点，再做抛物线 + 放大
        winObject.gameObject.SetActive(true);
        winObject.localPosition = startPos;
        winObject.localScale = startScale;

        flyTween?.Kill();
        // 抛物线：x 线性右移 moveDistance；y = 4*h*t*(1-t)，t=0.5 时到达顶点 h
        flyTween = DOTween.To(() => 0f, t =>
        {
            float x = startPos.x + moveDistance * t;
            float y = startPos.y + 4f * jumpHeight * t * (1f - t);
            winObject.localPosition = new Vector3(x, y, startPos.z);
        }, 1f, flyDuration).SetEase(Ease.Linear);

        // 从出现到落地不断变大到 targetScale
        winObject.DOScale(targetScale, flyDuration).SetEase(Ease.Linear);
    }

    /// <summary>点击子物体触发：id 不变，levelId + 1，按新关卡加载游戏场景</summary>
    public void OnWinObjectClicked()
    {
        if (clicked) return; // 防重复点击
        clicked = true;

        int modeId = 1;
        int levelId = 1;
        if (ZombieManager.Instance != null)
        {
            modeId = ZombieManager.Instance.currentModeId;
            levelId = ZombieManager.Instance.currentLevelId;
        }
        int nextLevelId = levelId + 1;

        // 跨场景传参：模式不变、关卡 + 1，战斗场景的 ZombieManager.Awake 会自动应用
        ZombieManager.SetPendingLevel(modeId, nextLevelId);

        Debug.Log($"[WinUI] 进入下一关：模式 {modeId} 第 {nextLevelId} 关，加载场景 {gameSceneName}");
        SceneManager.LoadScene(gameSceneName);
    }

    // 自动给子物体挂 Button 并绑定点击（无 Button 时自动添加）
    private void AutoBindClick()
    {
        if (bound || winObject == null) return;

        Button btn = winObject.GetComponent<Button>();
        if (btn == null) btn = winObject.gameObject.AddComponent<Button>();
        btn.onClick.AddListener(OnWinObjectClicked);
        bound = true;
    }
}
