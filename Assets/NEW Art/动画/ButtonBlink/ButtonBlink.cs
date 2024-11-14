using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using UnityEngine;
using UnityEngine.UI;

public class ButtonBlink : MonoBehaviour
{
    public Button buttontarget;
    private Color buttoncolor;
    private float flashtime = 0.5f;
    private bool isBlink;

    private void Start()
    {
        buttoncolor = buttontarget.GetComponent<Image>().color;
    }

    private void Update()
    {
        if (!isBlink) 
        {
            StartCoroutine(BlinkButton());
        }
    }
    IEnumerator BlinkButton()
    {
        isBlink = true;
        while (true) 
        {
            buttontarget.GetComponent<Image>().color = Color.clear;
            yield return new WaitForSeconds(flashtime);
            buttontarget.GetComponent<Image>().color = buttoncolor;
            yield return new WaitForSeconds(flashtime);
        }
    }

    public void OnButtonClick()
    { 
        StopAllCoroutines();
        buttontarget.GetComponent<Image>().color = buttoncolor;
    }
}
