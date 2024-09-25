using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class IntroduceManager : MonoBehaviour
{
    private bool GamePlay;
    public ItemDataList_SO itemData;
    public GameObject introduceUI;
    public SpriteRenderer spriteRenderer;
    public Text itemText;

    private void Start()
    {
        GamePlay = true;
    }
    private void OnEnable()
    {
        EventHandler.IntroduceItemEvent += OnIntroduceItem;
        EventHandler.GameStateChangeEvent += OnGameStateChangeEvent;
    }

    private void OnDisable()
    {
        EventHandler.IntroduceItemEvent -= OnIntroduceItem;
        EventHandler.GameStateChangeEvent -= OnGameStateChangeEvent;
    }

    private void OnGameStateChangeEvent(GameState state)
    {
        GamePlay = GameState.GamePlay == state;
    }

    private void OnIntroduceItem(ItemDetails thisitemDetail)
    {
        //sceneToFrom = SceneManager.GetActiveScene().name;
        //TransitionManager.Instance.Transition(sceneToFrom, sceneToGo);
        introduceUI.SetActive(true);

        if (thisitemDetail != null)
        {
            spriteRenderer.sprite = thisitemDetail.itemSprits;
            itemText.text = thisitemDetail.itemText;
        }
    }

    public void ExitIntroduction()
    {
        //TransitionManager.Instance.Transition(sceneToGo, sceneToFrom);
        if (GamePlay)
        {
            introduceUI.SetActive(false);
            EventHandler.CallIntroduction(Introduction.no);//用来防止打开介绍时侯游戏对象被点击
        }
    }
}
