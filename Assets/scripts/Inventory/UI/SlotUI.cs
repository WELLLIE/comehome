using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class SlotUI : MonoBehaviour, IPointerClickHandler//, IPointerEnterHandler, IPointerExitHandler
{
    

    public Image ItemImage;

//    public itemTooltip tooltip;

    public ItemDetails currentItem;//

    public ItemDetails phone;//

    public Image packImage;
    public Sprite spritecommon;
    public Sprite spritelight;


    private bool isTalking;//

    private bool GamePlay;

    private bool isSelected;
    /*private void Start()
    {
        isTalking = false;
        GamePlay = true;
    }*/

    private void OnEnable()
    {
        isTalking = false;
        GamePlay = true;
        //注册
        EventHandler.TalkingEvent += OnCallTalkingEvent;
        EventHandler.GameStateChangeEvent += OnGameStateChangeEvent;
        EventHandler.ItemUseEvent += OnItemUseEvent;
    }

    private void OnItemUseEvent(ItemName name)
    {
        packImage.sprite = spritecommon;
    }

    private void OnDisable()
    {
        EventHandler.TalkingEvent -= OnCallTalkingEvent;
        EventHandler.GameStateChangeEvent -= OnGameStateChangeEvent;
    }

    private void OnGameStateChangeEvent(GameState state)
    {
        GamePlay = GameState.GamePlay == state;
    }

    private void OnCallTalkingEvent(TalkingState state)//
    {
        isTalking = TalkingState.isTalking == state;
    }
    public void SetItem(ItemDetails itemDetails)
    {
        //Debug.Log("1");
        currentItem = itemDetails;
        this.gameObject.SetActive(true);
        ItemImage.sprite = itemDetails.itemSprits;
        ItemImage.SetNativeSize();
    }

    public void SetEmpty()
    {
        isSelected = false;
        this.gameObject.SetActive(false);
    }

    public void OnChangeItem()//
    {
        if (isSelected)
        {
            isSelected = false;
            EventHandler.CallItemSelectedEvent(currentItem, isSelected);
        }
    } 
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        } 
    }
    private void OnRightClick()
    {
        if (!isTalking && GamePlay)
        {
            EventHandler.CallIntroduceItem(currentItem);
            EventHandler.CallIntroduction(Introduction.yes);//用来防止打开介绍时侯游戏对象被点击
        }
    }
    private void OnLeftClick()
    {
        if (!isTalking && GamePlay)
        {
            isSelected = !isSelected;
            EventHandler.CallItemSelectedEvent(currentItem, isSelected);
            UpdatePack();
            
        }    
    }

    public void OnClickedOther()
    {
        isSelected = false;
        UpdatePack();
    }

    public void UpdatePack()
    {
        if (isSelected)
        {
            packImage.sprite = spritelight;
        }
        else
        {
            packImage.sprite = spritecommon;
        }
    }
}