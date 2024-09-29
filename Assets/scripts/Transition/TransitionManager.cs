using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class TransitionManager : Singleton<TransitionManager>
{
    [Header("开始场景选择")]
    public SceneName startScene;

    [Header("Fade设置")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 1.0f;

    [Header("Pixel大小")]
    [Range(0.0001f, 0.15f)]
    public float adjustableMaxPixelSize = 0.1f;

    [Header("像素化效果")]
    public bool enablePixelEffect = false;

    [Header("CRT效果")]
    public bool enableCRTEffect = false;

    private bool isFade;
    private SceneName currentScene;

    // 引用 PixelizeRenderFeature 和 CRTRenderFeature
    private PixelizeRenderFeature pixelizeFeature;
    private CRTRenderFeature crtFeature;

    // 跟踪效果开关的上一次状态
    private bool previousEnablePixelEffect;
    private bool previousEnableCRTEffect;

    private void Start()
    {
        // 初始化上一次状态
        previousEnablePixelEffect = enablePixelEffect;
        previousEnableCRTEffect = enableCRTEffect;

        // 开始过渡到起始场景
        StartCoroutine(TransitionToScene(SceneName.Empty, startScene));
    }

    private void OnEnable()
    {
        EventHandler.contuine += OnCallContinue;
    }

    private void OnDisable()
    {
        EventHandler.contuine -= OnCallContinue;
    }

    private void OnCallContinue()
    {
        StartCoroutine(TransitionToScene(startScene, currentScene));
    }

    /// <summary>
    /// 从当前场景过渡到主界面
    /// </summary>
    public void ComeToMainInterface()
    {
        StartCoroutine(TransitionToScene(currentScene, startScene));
    }

    /// <summary>
    /// 场景过渡方法
    /// </summary>
    public void Transition(SceneName from, SceneName to)
    {
        currentScene = to;
        if (!isFade)
            StartCoroutine(TransitionToScene(from, to));
    }

    /// <summary>
    /// 场景过渡协程
    /// </summary>
    private IEnumerator TransitionToScene(SceneName sfrom, SceneName sto)
    {
        string from = sfrom.ToString();
        string to = sto.ToString();
        yield return Fade(1);

        if (sfrom != SceneName.Empty)
        {
            EventHandler.CallBeforeSceneUnLoadEvent();
            yield return SceneManager.UnloadSceneAsync(from); // 卸载前一个场景
        }

        yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive); // 加载新场景

        Scene newScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newScene); // 激活新场景

        EventHandler.CallAfterSceneLoadedEvent();
        yield return Fade(0);
    }

    /// <summary>
    /// 淡入淡出协程
    /// </summary>
    private IEnumerator Fade(float targetAlpha)
    {
        isFade = true;
        fadeCanvasGroup.blocksRaycasts = true;

        float speed = Mathf.Abs(fadeCanvasGroup.alpha - targetAlpha) / fadeDuration;

        while (!Mathf.Approximately(fadeCanvasGroup.alpha, targetAlpha))
        {
            fadeCanvasGroup.alpha = Mathf.MoveTowards(fadeCanvasGroup.alpha, targetAlpha, speed * Time.deltaTime);
            yield return null;
        }

        fadeCanvasGroup.blocksRaycasts = false;
        isFade = false;
    }

    /// <summary>
    /// 注册 PixelizeRenderFeature
    /// </summary>
    public void RegisterPixelizeFeature(PixelizeRenderFeature feature)
    {
        if (pixelizeFeature == null)
        {
            pixelizeFeature = feature;
            Debug.Log("PixelizeRenderFeature 已注册到 TransitionManager.");
        }
        else if (pixelizeFeature != feature)
        {
            Debug.LogWarning("另一个 PixelizeRenderFeature 尝试注册。");
        }
        // 如果是同一个实例，什么都不做
    }

    /// <summary>
    /// 注册 CRTRenderFeature
    /// </summary>
    public void RegisterCRTRenderFeature(CRTRenderFeature feature)
    {
        if (crtFeature == null)
        {
            crtFeature = feature;
            Debug.Log("CRTRenderFeature 已注册到 TransitionManager.");
        }
        else if (crtFeature != feature)
        {
            Debug.LogWarning("另一个 CRTRenderFeature 尝试注册。");
        }
        // 如果是同一个实例，什么都不做
    }

    /// <summary>
    /// 启用或禁用 Pixelize 特效
    /// </summary>
    public void EnablePixelize(bool enable)
    {
        if (pixelizeFeature != null)
        {
            pixelizeFeature.SetActive(enable); // 使用 SetActive 方法
            Debug.Log($"PixelizeRenderFeature 已被 {(enable ? "启用" : "禁用")}.");
        }
        else
        {
            Debug.LogWarning("PixelizeRenderFeature 尚未注册.");
        }
    }

    /// <summary>
    /// 启用或禁用 CRT 特效
    /// </summary>
    public void EnableCRT(bool enable)
    {
        if (crtFeature != null)
        {
            crtFeature.SetActive(enable); // 使用 SetActive 方法
            Debug.Log($"CRTRenderFeature 已被 {(enable ? "启用" : "禁用")}.");
        }
        else
        {
            Debug.LogWarning("CRTRenderFeature 尚未注册.");
        }
    }

    private void Update()
    {
        // 实时控制像素化和CRT效果的开关
        if (pixelizeFeature != null)
        {
            pixelizeFeature.maxPixelSize = adjustableMaxPixelSize;
        }

        // 检查并应用 Pixelize 效果的开关
        if (enablePixelEffect != previousEnablePixelEffect)
        {
            EnablePixelize(enablePixelEffect);
            previousEnablePixelEffect = enablePixelEffect;
        }

        // 检查并应用 CRT 效果的开关
        if (enableCRTEffect != previousEnableCRTEffect)
        {
            EnableCRT(enableCRTEffect);
            previousEnableCRTEffect = enableCRTEffect;
        }
    }
}
