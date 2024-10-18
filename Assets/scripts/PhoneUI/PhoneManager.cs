using System.Collections.Generic;
using UnityEngine;

namespace UI.PhoneUI
{
    public class PhoneManager : MonoBehaviour
    {
        [Header("生成Phone的容器")]
        public Transform panelContainer;
        [Header("所有面板的数据列表")]
        public List<PanelData> panelDataList;

        public Dictionary<string, GameObject> uiPanels = new Dictionary<string, GameObject>();
        private GameObject currentPanel;
        private GameObject phonePanelInstance;
        private PhonePanel phonePanel;

        [SerializeField]
        private SerializableStack panelHistory = new SerializableStack();

        public void OpenPhone()
        {
            // 如果PhonePanel已经存在，直接激活
            if (phonePanelInstance != null)
            {
                phonePanelInstance.SetActive(true);
            }
            else
            {
                // 打开PhonePanel
                GameObject phonePanelPrefab = panelDataList.Find(data => data.panelName == "PhonePanel")?.panelPrefab;
                if (phonePanelPrefab != null)
                {
                    phonePanelInstance = Instantiate(phonePanelPrefab, panelContainer);
                    phonePanel = phonePanelInstance.GetComponent<PhonePanel>();
                    if (phonePanel != null)
                    {
                        phonePanel.panelContainer = phonePanelInstance.transform.Find("PanelContainer");
                        panelContainer = phonePanel.panelContainer; // 更新panelContainer为PhonePanel内部的容器
                        phonePanel.Initialize(this); // 初始化PhonePanel
                    }
                }
            }

            // 注册所有未注册的面板
            foreach (PanelData panelData in panelDataList)
            {
                if (!uiPanels.ContainsKey(panelData.panelName))
                {
                    RegisterPanel(panelData);
                }
            }

            // 初始化并显示主界面
            ShowPanel("MainMenu", false);
        }

        public void ClosePhone()
        {
            if (phonePanelInstance != null)
            {
                phonePanelInstance.SetActive(false);
            }
        }

        public void ShowPanel(string panelName, bool addToHistory = true)
        {
            if (currentPanel != null)
            {
                currentPanel.SetActive(false);
            }

            if (!uiPanels.ContainsKey(panelName))
            {
                Debug.LogWarning("Panel not found: " + panelName);
                return;
            }

            GameObject nextPanel = uiPanels[panelName];
            PanelData panelData = panelDataList.Find(data => data.panelName == panelName);

            if (panelData != null)
            {
                switch (panelData.panelType)
                {
                    case PanelType.Application:
                        if (phonePanel != null && phonePanel.BottomButtons != null)
                        {
                            phonePanel.BottomButtons.SetActive(false);
                        }
                        nextPanel.SetActive(true); // 直接激活面板
                        if (phonePanel != null && phonePanel.BottomButtons != null)
                        {
                            phonePanel.BottomButtons.SetActive(true);
                        }
                        break;
                    case PanelType.SubApplication:
                        nextPanel.SetActive(true);
                        break;
                    default:
                        nextPanel.SetActive(true);
                        break;
                }
            }
            else
            {
                nextPanel.SetActive(true);
            }

            currentPanel = nextPanel;

            if (addToHistory && panelName != "MainMenu")
            {
                panelHistory.Push(panelName); // 使用 SerializableStack
            }
        }

        public void GoBack()
        {
            if (panelHistory.Count > 1)
            {
                panelHistory.Pop(); // 移除当前面板
                string previousPanel = panelHistory.Peek(); // 获取上一个面板但不移除
                ShowPanel(previousPanel, false);
            }
            else
            {
                panelHistory = new SerializableStack(); // 重置堆栈
                ShowPanel("MainMenu", false);
            }
        }

        public void GoToMainMenu()
        {
            panelHistory = new SerializableStack(); // 清空堆栈
            ShowPanel("MainMenu", false);
        }

        public void RegisterPanel(PanelData panelData)
        {
            if (panelData != null && panelData.panelPrefab != null)
            {
                GameObject panelInstance = Instantiate(panelData.panelPrefab, panelContainer);
                panelInstance.SetActive(false);
                uiPanels[panelData.panelName] = panelInstance;

                // 初始化面板
                UIPanelBase panelBase = panelInstance.GetComponent<UIPanelBase>();
                if (panelBase != null)
                {
                    panelBase.Initialize(this);
                }
            }
            else
            {
                Debug.LogWarning("Invalid PanelData for: " + (panelData != null ? panelData.panelName : "Unknown"));
            }
        }
    }
}