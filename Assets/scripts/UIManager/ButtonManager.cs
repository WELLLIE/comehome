using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{

    public void StartNewGame()
    {
        EventHandler.CallStartNweGameEvent();
    }

    public void ContuineGame()
    {

        EventHandler.Callcontuine();
        SaveLoadManager.Instance.Load();//进行读取操作
    }

    public void ExitGame()
    {
        // 如果在编辑器中，停止播放
           // UnityEditor.EditorApplication.isPlaying = false;
            // 如果在构建的应用中，退出游戏
            Application.Quit();
    }

}
