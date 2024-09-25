using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class TimeToolUI : MonoBehaviour
{
    public Text TimeText;

        public void updateTimeText(int i)
        {
            TimeText.text = i switch
            {
                0 => "Ôç²Í",
                1 => "Ó¾³Ø",
                2 => "Îç·¹",
                3 => "ÎçÐÝ",
                4 => "¹ÛÓ°",
                5 => "Íí²Í",
                6 => "÷»×Ó",
                7 => "·Å·ç",
                8 => "Íí°²",
                _ => ""
            };
        }
}
