using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Number : MonoBehaviour
{
    public Sprite zero;
    public Sprite one;
    public Sprite two;
    public Sprite three;
    public Sprite four;
    public Sprite five;
    public Sprite six;
    public Sprite seven;
    public Sprite eight;
    public Sprite nine;

    public SpriteRenderer SpriteRenderer;
    public int currentNumber;
    public int Position;
    private void Awake()
    {
        currentNumber = 0;
        SpriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void ChangePassWordUI(int x)
    {
        Sprite sprite = x switch
        {
            0 => zero,
            1 => one,
            2 => two,
            3 => three,
            4 => four,
            5 => five,
            6 => six,
            7 => seven,
            8 => eight,
            9 => nine,
        };

        SpriteRenderer.sprite = sprite;
    }
    public void EmptyClick()
    {
        if (currentNumber < 9)
            currentNumber++;
        else
            currentNumber = 0;
        ChangePassWordUI(currentNumber);
        EventHandler.CallCheckPassWord(Position-1, currentNumber);
    }

}
