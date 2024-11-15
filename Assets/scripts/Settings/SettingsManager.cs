using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    public GameObject settingsPanel;  // 你的设置面板
    public Button openSettingsButton; // 触发打开设置面板的按钮
    public Button closeSettingsButton; // 触发关闭设置面板的按钮

    private void OnEnable()
    {
        EventHandler.StartNewGameEvent += OnstartNewGame;
        EventHandler.gamecontinue += Ongamecontinue;
    }

    private void OnDisable()
    {
        EventHandler.StartNewGameEvent -= OnstartNewGame;
        EventHandler.gamecontinue -= Ongamecontinue;
    }

    private void Ongamecontinue()
    {
        openSettingsButton.enabled = true;
    }

    private void OnstartNewGame()
    {
        openSettingsButton.enabled = true;
    }

    void Start()
    {
        // 确保面板在开始时隐藏
        settingsPanel.SetActive(false);

        // 给按钮添加点击事件
        openSettingsButton.onClick.AddListener(OpenSettingsPanel);
        closeSettingsButton.onClick.AddListener(CloseSettingsPanel);
    }

    void OpenSettingsPanel()
    {
        settingsPanel.SetActive(true); // 显示设置面板
        EventHandler.CallGameStateChangeEvent(GameState.Pause);
    }

    public void CloseSettingsPanel()
    {
        settingsPanel.SetActive(false); // 隐藏设置面板
        EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
    }

    public void gobacktomainMenu()
    {
        settingsPanel.SetActive(false);
        EventHandler.CallBeforeSceneUnLoadEvent();
        EventHandler.CallBackTomainMenu();
        SaveLoadManager.Instance.Save();
    }
}
