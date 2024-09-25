using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class hook : MonoBehaviour
{
    private Image hookimage;
    public float enterAlpha;
    public float exitAlpha;
    public bool isseleted;

    private void Start()
    {
        hookimage = GetComponent<Image>();
        isseleted = true;
    }

    public void OnPointerEnter()
    {
        Color color = hookimage.color;
        color.a = enterAlpha; // 设置新的 alpha 值
        hookimage.color = color; // 更新颜色Color color = targetImage.color;
    }

    public void OnPointerExit()
    {
        if (isseleted)
        {
            Color color = hookimage.color;
            color.a = exitAlpha; // 设置新的 alpha 值
            hookimage.color = color; // 更新颜色Color color = targetImage.color;
        }
    }
}
