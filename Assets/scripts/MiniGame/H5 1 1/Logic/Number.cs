using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Number : MonoBehaviour
{
    public Sprite[] numberSprites; // 存储数字 0-9 的Sprite数组

    private SpriteRenderer spriteRenderer;
    private int currentNumber;
    public int Position;

    private Vector3 startMousePosition;
    private Vector3 startSpritePosition;
    private bool isDragging = false;

    private float digitHeight; // 单个数字的高度
    private float currentOffsetY = 0f; // 当前的垂直位移

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        currentNumber = 0;
        spriteRenderer.sprite = numberSprites[currentNumber];

        digitHeight = spriteRenderer.bounds.size.y;
    }

    void OnMouseDown()
    {
        isDragging = true;
        startMousePosition = Input.mousePosition;
        startSpritePosition = transform.position;
    }

    void OnMouseDrag()
    {
        if (isDragging)
        {
            Vector3 currentMousePosition = Input.mousePosition;
            Vector3 worldStartMousePosition = Camera.main.ScreenToWorldPoint(new Vector3(startMousePosition.x, startMousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z));
            Vector3 worldCurrentMousePosition = Camera.main.ScreenToWorldPoint(new Vector3(currentMousePosition.x, currentMousePosition.y, Camera.main.WorldToScreenPoint(transform.position).z));

            float deltaY = worldCurrentMousePosition.y - worldStartMousePosition.y;

            currentOffsetY = deltaY;

            // 计算应该显示的数字索引
            int offsetIndex = Mathf.RoundToInt(-currentOffsetY / digitHeight);
            int newNumber = (currentNumber + offsetIndex + 10) % 10;

            // 移动、更新SPrite显示
            spriteRenderer.sprite = numberSprites[newNumber];

            float displayedOffsetY = currentOffsetY + offsetIndex * digitHeight;
            transform.position = startSpritePosition + new Vector3(0, displayedOffsetY, 0);
        }
    }

    void OnMouseUp()
    {
        isDragging = false;

        // 计算最终的数字索引并更新
        int offsetIndex = Mathf.RoundToInt(-currentOffsetY / digitHeight);
        currentNumber = (currentNumber + offsetIndex + 10) % 10;
        spriteRenderer.sprite = numberSprites[currentNumber];

        // 重置位置和偏移
        transform.position = startSpritePosition;
        currentOffsetY = 0f;

        // 调用事件处理器
        EventHandler.CallCheckPassWord(Position - 1, currentNumber);
    }
}
