using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using DG.Tweening;
using UnityEngine;

public class nine : DialogueManager
{
    [Header("关闭的背景")]
    public GameObject BackGround;
    [Header("黑屏到字幕出现的时间")]
    public float Time1 = 1.0f;
    [Header("字幕出现到回到主页面的时间")]
    public float Time2 = 1.0f;
    [Header("你希望作用的文本")]
    private Text textElement; // 你的文本元素
    public Text text;
    [Header("文字出现的延迟时间")]
    public float falsetime = 3f;
    public float letterDelay = 0.1f;
    [Header("")]
    public SceneName sceneNamefrom;
    public SceneName sceneNameto;
    public override void OnEndAction()
    {
        BackGround.SetActive(false);
        Invoke("End", Time1);
    }

    private void End()
    {
        textElement = text;
        StartCoroutine(PlayText("\"谢谢参与\""));
        Invoke("End2", Time2);
    }
    private void End2()
    {
        TransitionManager.Instance.Transition(sceneNamefrom, sceneNameto);
        EventHandler.CallPL(false);
    }
    private IEnumerator PlayText(string fullText)
    {
        textElement.text = ""; // 清空文本
        foreach (char letter in fullText.ToCharArray())
        {
            textElement.text += letter; // 添加一个字母
            yield return new WaitForSeconds(letterDelay); // 等待一段时间
        }
        yield return new WaitForSeconds(falsetime);

    }

}
