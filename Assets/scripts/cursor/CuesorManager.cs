using System.Collections;
using System.Collections.Generic;
//using UnityEditor.AssetImporters;
//using UnityEditor.U2D.Path.GUIFramework;
using UnityEngine;

//我能不能在这里去判断能不能交互
public class CuesorManager : MonoBehaviour
{
//    public RectTransform hand;
    private Vector3 MouthWorldPosition => Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x,Input.mousePosition.y,0));

    private ItemName currentItem;

    private bool canYouClick;

    private bool holdItem;

    private bool isGamePlay;

    private bool isIntroduction;

    private void OnEnable()
    {
        //注册
        EventHandler.ItemSelectedEvent += OnItemSelectedEvent;
        EventHandler.ItemUseEvent += OnItemUseEvent;
        EventHandler.GameStateChangeEvent += OnGameStateChangeEvent;//
        EventHandler.isIntroductionEvent += OnIntroductionEvent;
    }
    private void OnDisable()
    {
        EventHandler.ItemSelectedEvent -= OnItemSelectedEvent;
        EventHandler.ItemUseEvent -= OnItemUseEvent;
        EventHandler.GameStateChangeEvent -= OnGameStateChangeEvent;//
        EventHandler.isIntroductionEvent -= OnIntroductionEvent;

    }
    private void OnIntroductionEvent(Introduction introduction)
    {
        isIntroduction = Introduction.yes == introduction;
    }

    private void Start()
    {
        isGamePlay = true;
        isIntroduction = false;
    }

    private void Update()
    {
        canYouClick = ObjectMouthPosition(); 
        if (canYouClick && Input.GetMouseButtonDown(0))
        {
            
            ClickAction(ObjectMouthPosition().gameObject);
        }
    }

    private void OnItemUseEvent(ItemName obj)
    {
        currentItem = ItemName.none;
        holdItem = false;
//        hand.gameObject.SetActive(false);
    }

    private void OnItemSelectedEvent(ItemDetails itemDetails, bool isSelected)
    {
        holdItem = isSelected;
        if(isSelected)
        {
            currentItem = itemDetails.itemName;
      
        }
//        hand.gameObject.SetActive(holdItem);
    }
    private void OnGameStateChangeEvent(GameState gameState)//
    {
        isGamePlay = gameState == GameState.GamePlay;
    }

    private void ClickAction(GameObject ClickObject)
    {
        if(isGamePlay && !isIntroduction)
        switch (ClickObject.tag)
        {
            case "Teleport":
                var teleport = ClickObject.GetComponent<Teleport>();
                teleport?.TeleportToScence();
                break;
            case "Item":
                var Item = ClickObject.GetComponent<Item>();
                Item?.ClickItem();
                break;
            case "Interactive":
                    Debug.Log("1");
                var interactive = ClickObject.GetComponent<interactive>();
                if (holdItem)
                    interactive?.CheckItem(currentItem);
                else
                    interactive?.EmptyClicked();
                break;
            case "Character"://两者的脚本都一样
                var character = ClickObject.GetComponent<Character>();
                if (holdItem)
                    character?.CheckItem(currentItem);//
                else
                    character?.EmptyClicked();
                break;
            case "MultipleInteractions"://两者的脚本都一样
                var multipleInteractions = ClickObject.GetComponent<MultipleInteractions>();
                if (holdItem)
                    multipleInteractions?.FirstCheck(currentItem);//
                else
                    multipleInteractions?.FirstCheck(ItemName.none);//
                break;


            case "circuitPrefabs"://
                var circuitPrefab = ClickObject.GetComponent<circuitPrefab>();
                circuitPrefab?.OnPointerClick();
                break;
            case "Number":
                var number = ClickObject.GetComponent<Number>();
                //number?.EmptyClick(); 
                break;
            case "DialogueManager":
                var dialogue = ClickObject.GetComponent<DialogueManager>();
                dialogue?.DisplayNextSentence();
                break;
            //case "道具介绍框":
              //  Debug.Log("你正在看道具");
              //  break;
        }
    }


    //检测点击屏幕的碰撞体
    private Collider2D ObjectMouthPosition()
    {
        return Physics2D.OverlapPoint(MouthWorldPosition);
    }
}