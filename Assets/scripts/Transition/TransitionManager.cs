using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

public class TransitionManager : Singleton<TransitionManager>, ISaveable
{
    [Header("开始场景选择")]
    public SceneName startScene;
    [Header("Fade设置")]
    public CanvasGroup fadeCanvasGroup;
    public float fadeDuration = 0.1f;
    public float PLDuration = 0.2f;

    [Header("Pixel大小")]
    [Range(0.0001f, 0.15f)]
    public float adjustableMaxPixelSize = 0.1f;

    [Header("像素化效果")]
    public bool enablePixelEffect = false;
    [Header("CRT效果")]
    public bool enableCRTEffect = false;
    private bool isFade;
    private SceneName currentScene;

    private PixelizeRenderFeature pixelizeFeature;
    private CRTRenderFeature crtFeature;

    // 跟踪效果开关的上一次状态
    private bool previousEnablePixelEffect;
    private bool previousEnableCRTEffect;

    private void Start()
    {
        // 初始化上一次状态
        StartCoroutine(TransitionToScene(SceneName.Empty, startScene));
        previousEnablePixelEffect = enablePixelEffect;
        previousEnableCRTEffect = enableCRTEffect;
        ISaveable saveable = this;
        saveable.SaveableRegister();


    }

    private void OnEnable()
    {
        //EventHandler.gamecontinue += OnCallContinue;
        EventHandler.CRT += EnableCRT;
        EventHandler.PL += EnablePixelize;
    }

  

    private void OnDisable()
    {
        //EventHandler.gamecontinue -= OnCallContinue;
        EventHandler.CRT -= EnableCRT;
        EventHandler.PL -= EnablePixelize;
    }

    public void OnSameSceneaTransition(GameObject objecttrue)
    {
        StartCoroutine(SameSceneaTransition(objecttrue));
    }

    private void OnCallContinue()
    {
        //StartCoroutine(TransitionToScene(startScene, currentScene));
    }

    public void cometoMainInterface()
    {
        StartCoroutine(TransitionToScene(currentScene, startScene));
    }
    public void Transition(SceneName from, SceneName to)
    {
        currentScene = to;
        if (!isFade)
            StartCoroutine(TransitionToScene(from, to));
    }

    public IEnumerator SameSceneaTransition(GameObject gameObjecttrue)//相同场景下的转换
    {
        yield return Pl(0.15f);
        gameObjecttrue.SetActive(true);
        yield return Pl(0.0001f);
    }

    private IEnumerator TransitionToScene(SceneName sfrom, SceneName sto)
    {
        string from = sfrom.ToString();
        string to = sto.ToString();

        if(!enablePixelEffect)
            yield return Fade(1);
        else
            yield return Pl(0.15f);

        if (sfrom != SceneName.Empty)//
        {
            EventHandler.CallBeforeSceneUnLoadEvent();
            yield return SceneManager.UnloadSceneAsync(from);//清除前一个场景
        }

        yield return SceneManager.LoadSceneAsync(to, LoadSceneMode.Additive);//加载另一个场景

        Scene NewScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(NewScene);//激活场景

        EventHandler.CallAfterSceneLoadedEvent();
        if (!enablePixelEffect)
            yield return Fade(0);
        else
            yield return Pl(0.0001f);
        
    }

    private IEnumerator Pl(float plAlpha)
    {

        isFade = true;

        fadeCanvasGroup.blocksRaycasts = true;

        float speed = Mathf.Abs(adjustableMaxPixelSize - plAlpha) / PLDuration;

        while (!Mathf.Approximately(adjustableMaxPixelSize, plAlpha))
        {
            adjustableMaxPixelSize = Mathf.MoveTowards(adjustableMaxPixelSize,plAlpha, speed * Time.deltaTime);
            yield return null;
        }
        fadeCanvasGroup.blocksRaycasts = false;

        isFade = false;

    }

    private IEnumerator Fade(float targetAlpha)
    {
        Debug.Log("fide");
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

    public GameSaveData GenerateSaveData()
    {
        GameSaveData saveData = new GameSaveData();
        saveData.currentScene = currentScene;
        return saveData;
    }

    public void RestoreGameData(GameSaveData SaveData)
    {
        currentScene = SaveData.currentScene;
        Transition(SceneName.界面,SaveData.currentScene);
    }

    public void RegisterPixelizeFeature(PixelizeRenderFeature feature)
    {
        if (pixelizeFeature == null)
        {
            pixelizeFeature = feature;
            Debug.Log("PixelizeRenderFeature 已注册到 TransitionManager.");
        }
        else if (pixelizeFeature != feature)
        {
            //Debug.LogWarning("另一个 PixelizeRenderFeature 尝试注册。");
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
            enablePixelEffect = enable;//我写的，测试一下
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
            enableCRTEffect = enable;//我写的测试一下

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

    public void ResetToInitialState()
    {
        
    }
}
