using UnityEngine;
using UnityEngine.UI;

public class QuitGame : MonoBehaviour
{
    void Start()
    {
        Button btn = GetComponent<Button>();
        btn.onClick.AddListener(Quit);
    }

    public void Quit()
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
