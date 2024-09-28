using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : Singleton<TransitionManager>, ISaveable
{
    public SceneName StartScene;

    public CanvasGroup fadeCanvasGroup;

    public float fadeDuration;

    private bool isFade;

    private void Start()
    {
        ISaveable saveable = this;
        saveable.SaveableRegister();
        StartCoroutine(TransitionToScene(SceneName.Empty, StartScene));
    }

    public void Transition(SceneName from,SceneName to)
    {
        if(!isFade)
        StartCoroutine(TransitionToScene(from, to));
    }

    private IEnumerator TransitionToScene(SceneName sfrom,SceneName sto)
    {
        string from = sfrom.ToString();
        string to = sto.ToString();
        yield return Fade(1);
        if (sfrom != SceneName.Empty)//
        {
            EventHandler.CallBeforeSceneUnLoadEvent();
            yield return SceneManager.UnloadSceneAsync(from);//清除前一个场景
        }

        yield return SceneManager.LoadSceneAsync(to,LoadSceneMode.Additive);//加载另一个场景

        Scene NewScene = SceneManager.GetSceneAt(SceneManager.sceneCount-1);
        SceneManager.SetActiveScene(NewScene);//激活场景

        EventHandler.CallAfterSceneLoadedEvent();
        yield return Fade(0);
    }

    private IEnumerator Fade(float TargetAlpha)
    {

        isFade = true;

        fadeCanvasGroup.blocksRaycasts = true;

        float speed = Mathf.Abs(fadeCanvasGroup.alpha - TargetAlpha)/fadeDuration;

        while(!Mathf.Approximately(fadeCanvasGroup.alpha, TargetAlpha))
        {
            fadeCanvasGroup.alpha = Mathf.MoveTowards(fadeCanvasGroup.alpha,TargetAlpha,speed * Time.deltaTime);
            yield return null; 
        }
        fadeCanvasGroup.blocksRaycasts = false;

        isFade = false;

    }


    public GameSaveData GenerateSaveData()
    {
        GameSaveData saveData = new GameSaveData();
        saveData.StartScene = StartScene;
        return saveData;
    }

    public void RestoreGameData(GameSaveData SaveData)
    {
        StartScene = SaveData.StartScene;
    }
}
