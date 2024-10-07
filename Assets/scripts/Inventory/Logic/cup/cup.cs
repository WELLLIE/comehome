using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class cup : Item
{
    private SpriteRenderer thisspriteRenderer;
    private BoxCollider2D mycollider2D;
    public SpriteRenderer spriteRenderer;
    public Sprite image1; // 第一张图片
    public Sprite image2; // 第二张图片
    public float blinkDuration = 0.5f; // 闪烁的间隔时间
    public int blinkCount = 5; // 闪烁次数

    private void OnEnable()
    {
        EventHandler.jiantouxiaoshi += Calljiantouxiaoshi;
    }

    private void OnDisable()
    {
        EventHandler.jiantouxiaoshi -= Calljiantouxiaoshi;
    }

    private void Calljiantouxiaoshi()
    {
        spriteRenderer.enabled = false;
    }

    private void Start()
    {
        thisspriteRenderer = GetComponent<SpriteRenderer>();
        mycollider2D = GetComponent<BoxCollider2D>();
    }
    public override void ClickItem()
    {
        InventoryManager.Instance.AddItemName(itemName);
        StartCoroutine(Blink());
        thisspriteRenderer.enabled = false;
        mycollider2D.enabled = false;
    }

    private IEnumerator Blink()
    {
        spriteRenderer.enabled = true;
        for (int i = 0; i < blinkCount; i++)
        {
            spriteRenderer.sprite = image1;  // 切换到第一张图片
            yield return new WaitForSeconds(blinkDuration);

            spriteRenderer.sprite = image2;  // 切换到第二张图片
            yield return new WaitForSeconds(blinkDuration);
        }

        // 完成后可选择恢复到原始状态
        spriteRenderer.enabled = false; // 可选
    }
}
