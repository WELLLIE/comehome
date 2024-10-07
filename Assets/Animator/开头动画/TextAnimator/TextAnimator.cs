using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using System.Collections;
public class TextAnimator : MonoBehaviour
{
    public Text textElement; // 你的文本元素
    public Text text;
    public GameObject gameObjecttrues;
    public float letterDelay = 0.1f;
    public float falsetime = 3f;// 每个字母之间的延迟时间
    public void Text()
    {
        gameObjecttrues.SetActive(true);
        textElement = text;
        StartCoroutine(PlayText("\"公司终于破天荒的放假了,上次回家已经是离我遥远的事\""));
    }
    public void Text2()
    {
        gameObjecttrues.SetActive(true);
        StartCoroutine(PlayText("\"公司的生活总是糟心，只有安眠药能在夜晚陪伴我\r\n不过一切都要暂停了，我马上就要回家了\""));
    }
    public void Text3()
    {
        gameObjecttrues.SetActive(true);
        StartCoroutine(PlayText("此时工作对我已经不再重要\r\n我只想要回家看看自己的父母\r\n或许一切都将变好，只要我登上这条回家的船"));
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
        gameObjecttrues.SetActive(false);

    }
}
