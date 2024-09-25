using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimatorObject : MonoBehaviour
{
    public Vector3 scaleMin = new Vector3(1, 1, 1);  // 最小缩放
    public Vector3 scaleMax = new Vector3(2, 2, 2);  // 最大缩放
    public float scaleSpeed = 2.0f;  // 缩放速度

    public Color colorMin = Color.white;  // 最小颜色
    public Color colorMax = Color.red;    // 最大颜色
    public float colorSpeed = 1.0f;  // 颜色变化速度

    private Vector3 targetScale;
    private Color targetColor;
    private Renderer rend;

    void Start()
    {
        targetScale = scaleMax;
        targetColor = colorMax;
        rend = GetComponent<Renderer>();
    }

    void Update()
    {
        // 缩放动画
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, scaleSpeed * Time.deltaTime);

        if (Vector3.Distance(transform.localScale, targetScale) < 0.01f)
        {
            targetScale = (targetScale == scaleMax) ? scaleMin : scaleMax;
        }

        // 颜色动画
        if (rend != null)
        {
            Color currentColor = rend.material.color;
            rend.material.color = Color.Lerp(currentColor, targetColor, colorSpeed * Time.deltaTime);

            if (Mathf.Abs(rend.material.color.r - targetColor.r) < 0.01f &&
                Mathf.Abs(rend.material.color.g - targetColor.g) < 0.01f &&
                Mathf.Abs(rend.material.color.b - targetColor.b) < 0.01f)
            {
                targetColor = (targetColor == colorMax) ? colorMin : colorMax;
            }
        }
    }
}
