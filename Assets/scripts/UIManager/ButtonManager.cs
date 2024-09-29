using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonManager : MonoBehaviour
{
    public void StartNewGame()
    {
        EventHandler.CallStartNweGameEvent(0);
    }

    public void ContuineGame()
    {
        EventHandler.Callcontuine();
    }

    public void ExitGame()
    {
#if UNITY_EDITOR
        // 如果在编辑器中，停止播放
        UnityEditor.EditorApplication.isPlaying = false;
#else
            // 如果在构建的应用中，退出游戏
            Application.Quit();
#endif
    }

}
