using UnityEngine;
using UnityEngine.UI;

public class ScrollViewAutoResize : MonoBehaviour
{
    public RectTransform contentRect;
    private float spacing = 10f;        // 间距

    private void Start()
    {
        UpdateContentSize();
    }

    // 添加子对象后更新 ScrollView 的内容区域大小
    public void UpdateContentSize()
    {
        // 获取所有子对象的总高度
        float totalHeight = 0f;

        // 遍历 Content 下的所有子对象
        foreach (RectTransform child in contentRect)
        {
            // 累加子对象的高度，并加上间距
            totalHeight += child.sizeDelta.y + spacing;
        }

        // 更新 Content 的高度，使其等于所有子对象的高度总和
        contentRect.sizeDelta = new Vector2(contentRect.sizeDelta.x, totalHeight);
    }
}
