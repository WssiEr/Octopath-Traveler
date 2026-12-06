using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 全局淡入淡出控制器（单例）。
/// 场景切换时用一块全屏黑色 Image（fadePanel）做渐隐/渐现遮罩，
/// 典型流程：FadeOut(黑屏) → 切换场景 → FadeIn(恢复可见)。
/// </summary>
public class FadeController : Singleton<FadeController>
{
    [SerializeField] private FadeStyle defaultFadeStyle = FadeStyle.PanelFade;

    [Header("Fade Panel")] [SerializeField]
    private Image fadePanel; // 全屏遮罩 Image，靠修改它的 alpha 实现渐变

    // Range 特性让 Inspector 中出现滑条，防止填出离谱的时长
    [Header("Timing")] [SerializeField, Range(0.05f, 3f)]
    private float panelFadeDuration = 0.35f;

    [Header("Wipe Mask")] [SerializeField] private RawImage wipeRawImage;

    [SerializeField, Range(0.05f, 3f)] private float wipeMaskDuration = 0.6f;

    private FadeStyle _currentFadeStyle;

    // 当前正在运行的协程句柄。留它是为了两点：
    // 1. 判断是否有淡入淡出正在进行；2. 新请求到来时先停掉旧的，避免两条协程同时改 alpha 互相打架
    private Coroutine _fadeCoroutine;

    // "一次性"时长覆盖：调用方可以先 SetNextFadeDurations 指定下一次的时长，用完即清（见 ResolveDuration）
    private float _nextFadeOutDurationOverride = -1f;
    private float _nextFadeInDurationOverride = -1f;

    private Material _wipeRuntimeMaterial;

    protected override void Awake()
    {
        base.Awake();
        _currentFadeStyle = defaultFadeStyle;
        // 初始状态：遮罩隐藏且完全透明，玩家进游戏看不到黑块
        fadePanel.enabled = false;
        SetPanelAlpha(0);

        wipeRawImage.enabled = false;
        _wipeRuntimeMaterial = Instantiate(wipeRawImage.material);
        wipeRawImage.material = _wipeRuntimeMaterial;
        SetWipeProgress(0);
    }

    public void SetStyle(FadeStyle style)
    {
        _currentFadeStyle = style;
    }

    /// <summary>
    /// 设置"下一次"淡入/淡出的时长（秒）。传 0 或负数表示不覆盖。
    /// 用完一次就自动失效，不影响之后的调用，属于一次性配置。
    /// </summary>
    public void SetNextFadeDurations(float fadeInDuration, float fadeOutDuration)
    {
        _nextFadeInDurationOverride = fadeInDuration > 0f ? fadeInDuration : -1f;
        _nextFadeOutDurationOverride = fadeOutDuration > 0f ? fadeOutDuration : -1f;
    }

    /// <summary>渐隐到黑屏。target = 1 表示 alpha 渐变到 1（完全不透明）。</summary>
    /// <param name="onDone">淡出完成后的回调，比如在这里触发场景加载。</param>
    public void FadeOut(Action onDone = null)
    {
        StartFade(1f, ResolveDuration(true), onDone);
    }

    /// <summary>从黑屏渐显。target = 0 表示 alpha 渐变回 0（完全透明）。</summary>
    public void FadeIn(Action onDone = null)
    {
        StartFade(0f, ResolveDuration(false), onDone);
    }

    private void StartFade(float target, float duration, Action onDone)
    {
        // 打断保护：如果上一次淡入淡出还没结束（例如快速连续切场景），
        // 先停掉旧协程再启动新的，保证同一时刻只有一条协程在改 alpha
        if (_fadeCoroutine != null)
        {
            StopCoroutine(_fadeCoroutine);
        }

        // StartCoroutine 启动协程：Unity 不会阻塞在这里，
        // 而是把 FadeRoutine 交给调度器"分帧执行"，并返回一个句柄供日后停止
        _fadeCoroutine = StartCoroutine(FadeRoutine(target, duration, onDone));
    }

    /// <summary>
    /// 协程本体。返回值必须是 IEnumerator，配合 yield 实现"暂停/继续"。
    /// 本质：把一段需要持续若干秒的逻辑，切成每帧执行一小步。
    /// </summary>
    private IEnumerator FadeRoutine(float target, float duration, Action onDone)
    {
        fadePanel.enabled = _currentFadeStyle == FadeStyle.PanelFade;
        wipeRawImage.enabled = _currentFadeStyle == FadeStyle.WipeMask;

        float start = ReadCurrentValue(); // 从当前 alpha 开始插值，中途重启也不会跳变
        float elapsed = 0f;

        // 渐变主循环：每帧推进一点
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime; // deltaTime = 上一帧到这一帧经过的秒数，帧率无关
            float t = elapsed / duration; // 归一化进度 0~1
            float alpha = Mathf.Lerp(start, target, t); // 在 start 和 target 之间线性插值
            ApplyValue(alpha);

            // 核心：yield return null = "本帧到此为止，等下一帧再从这里继续"
            // 没有它，while 会在同一帧内瞬间跑完，就看不到渐变了
            yield return null;
        }

        // 循环结束后精确落到目标值（消除最后一帧的误差）
        ApplyValue(target);
        if (target < 0.0001f)
        {
            fadePanel.enabled = false;
            wipeRawImage.enabled = false;
            SetPanelAlpha(0);
            SetWipeProgress(0);
        }

        onDone?.Invoke(); // 通知调用方"淡入淡出完成了"（如：可以开始加载场景了）
        _fadeCoroutine = null; // 清空句柄，表示当前没有协程在跑
    }

    private float ReadCurrentValue()
    {
        if (_currentFadeStyle == FadeStyle.PanelFade)
            return fadePanel.color.a;
        return wipeRawImage.material.GetFloat("_Progress");
    }

    private void ApplyValue(float value01)
    {
        value01 = Mathf.Clamp01(value01);
        if (_currentFadeStyle == FadeStyle.PanelFade)
        {
            SetPanelAlpha(value01);
            return;
        }

        SetWipeProgress(value01);
    }

    /// <summary>只改 alpha，不动 RGB，避免每帧构造新 Color 时把颜色本身改掉。</summary>
    private void SetPanelAlpha(float alpha)
    {
        Color color = fadePanel.color;
        color.a = alpha;
        fadePanel.color = color;
    }

    private void SetWipeProgress(float progress)
    {
        _wipeRuntimeMaterial.SetFloat("_Progress", Mathf.Clamp01(progress));
    }

    /// <summary>
    /// 解析本次淡入淡出的时长：优先用"一次性覆盖值"（用完即清），否则用当前风格的默认时长。
    /// </summary>
    private float ResolveDuration(bool isFadeOut)
    {
        if (isFadeOut && _nextFadeOutDurationOverride >= 0f)
        {
            float value = _nextFadeOutDurationOverride;
            _nextFadeOutDurationOverride = -1f;
            return value;
        }

        if (!isFadeOut && _nextFadeInDurationOverride >= 0f)
        {
            float value = _nextFadeInDurationOverride;
            _nextFadeInDurationOverride = -1f;
            return value;
        }

        return _currentFadeStyle == FadeStyle.PanelFade ? panelFadeDuration : wipeMaskDuration;
    }
}