using System;
using System.Diagnostics.Tracing;
//using UnityEditor.PackageManager;
using UnityEngine;

public class EventHandler
{
    //更新UI
    public static Action<ItemDetails, int> UpdateUIEvent;
    public static void CallUpdateUIEvent(ItemDetails itemDetails, int Index)
    {
        //触发UpdateUIEvent事件
        UpdateUIEvent?.Invoke(itemDetails, Index);
    }



    public static event Action BeforeSceneUnloadEvent;

    public static void CallBeforeSceneUnLoadEvent() { BeforeSceneUnloadEvent?.Invoke(); }

    public static event Action AfterSceneLoadedEvent;

    public static void CallAfterSceneLoadedEvent() { AfterSceneLoadedEvent?.Invoke(); }


    public static event Action<ItemDetails, bool> ItemSelectedEvent;
    public static void CallItemSelectedEvent(ItemDetails itemDetails, bool iselected)
    {
        ItemSelectedEvent?.Invoke(itemDetails, iselected);
    }


    //物品使用时候发生的事件
    public static Action<ItemName> ItemUseEvent;

    public static void CallItemUseEvent(ItemName itemName)
    {
        ItemUseEvent?.Invoke(itemName);
    }



    public static event Action<int> ChangeItemEvent;

    public static void CallChangeItemEvent(int index)
    {
        ChangeItemEvent?.Invoke(index);
    }



    public static event Action<string> ShowDialogueEvent;

    public static void CallShowDialogueEvent(string dialogue)
    {
        ShowDialogueEvent?.Invoke(dialogue);
    }

    public static Action<ItemDetails, int> GetInventoryUI;//
    public static void CallGetInventotyUI(ItemDetails itemDetails, int Index)
    {
        GetInventoryUI?.Invoke(itemDetails, Index);
    }

    public static Action ShowCurrentUI;//
    public static void CallShowCurrentUI()
    {
        ShowCurrentUI?.Invoke();
    }

    public static event Action TimeChange;

    public static void CallTimeChange()
    {
        TimeChange?.Invoke();
    }

    public static event Action<int> NowTime;

    public static void CallNowTime(int number)
    {
        NowTime?.Invoke(number);
    }

    public static event Action<int, int> UpdateMaze;
    public static void CallUpdateMaze(int x,int y)
    {
        UpdateMaze?.Invoke(x, y);
    }

    public static event Action<int,int> CheckPassWord;//用于检测数字是否正确

    public static void CallCheckPassWord(int x,int number)
    {
        CheckPassWord?.Invoke(x,number);
    }

    public static event Action<SceneName> GamePassEvent;//游戏系统，用于通知游戏通过了
    public static void CallGamePassEvent(SceneName gameName)
    {
        GamePassEvent?.Invoke(gameName);
    }

    public static event Action<EventName> PassEvent;//事件系统，用于通知事件发生了
    public static void CallPassEvent(EventName eventName)
    {
        PassEvent?.Invoke(eventName);
    }

    public static event Action<int,dart> MiniGameCheck;
    public static void CallMiniGameCheck(int number,dart dart)
    {
        MiniGameCheck?.Invoke(number,dart);
    }

    public static event Action<int> MusicChange; //用于更改音乐
    public static void CallMusicChange(int index)
    {
        MusicChange?.Invoke(index);
    }

    public static event Action<ItemDetails>IntroduceItemEvent;
    public static void CallIntroduceItem(ItemDetails itemDetails)//
    {
        IntroduceItemEvent?.Invoke(itemDetails);
    }
    //游戏状态的事件
    public static event Action<GameState> GameStateChangeEvent;
    public static void CallGameStateChangeEvent(GameState gameState)
    {
        GameStateChangeEvent?.Invoke(gameState);
    }
    public static event Action<TalkingState> TalkingEvent;
    public static void CallTalkingEvent(TalkingState state)
    {
        TalkingEvent?.Invoke(state);
    }
    public static event Action<Introduction> isIntroductionEvent;
    public static void CallIntroduction(Introduction yes)
    {
            isIntroductionEvent?.Invoke(yes);
    }

    public static event Action<Vector3> hookanimator;
    public static void Callhookanimator(Vector3 myposition)
    {
        hookanimator?.Invoke(myposition);
    }

    public static event Action StartNewGameEvent;
    public static void CallStartNweGameEvent()//用于宣布游戏开始
    {
        StartNewGameEvent?.Invoke();
    }

    public static event Action gamecontinue;
    public static void Callcontuine()
    {
        gamecontinue?.Invoke();
    }

    public static event Action gobacktomainMenu;
    public static void CallBackTomainMenu()
    {
        gobacktomainMenu?.Invoke();
    }

    public static event Action<bool> CRT;//用于crt
    public static void CallCRT(bool CRTenable)
    {
        CRT?.Invoke(CRTenable);
    }
    public static event Action<bool> PL;//用于PL
    public static void CallPL(bool PLenable)
    {
        PL?.Invoke(PLenable);
    }

    public static event Action jiantouxiaoshi;

    public static void Calljiantouxiaoshi()
    {
        jiantouxiaoshi?.Invoke();
    }


    public static event Action GetPhone;
    public static void CallGetPhone()
    {
        GetPhone?.Invoke(); 
    }
    public static event Action OpenPhone;
    public static void CallOpenPhone()
    {
        GetPhone?.Invoke();
    }
    //public static event Action save;
    //public static void Callsave() 
    //{
    //    save?.Invoke();
    //}
    //public static event Action load;
    //public static void Callload() 
    //{
    //    load?.Invoke();
    //}

}