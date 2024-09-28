using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HighlightText : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Text buttonText;
    private Color originalColor;

    void Start()
    {
        buttonText = GetComponentInChildren<Text>();
        originalColor = buttonText.color;
        //GetComponent<Button>().onClick.AddListener(OnButtonClick);
    }

    public void OnButtonClick()
    {
        // 点击时高亮
        buttonText.color = Color.yellow;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // 鼠标进入时高亮
        buttonText.color = Color.white; // 或者你希望的其他颜色
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        // 鼠标离开时恢复原颜色
        buttonText.color = originalColor;
    }
}