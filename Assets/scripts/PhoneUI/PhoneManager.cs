using System.Collections.Generic;
using UnityEngine;
//using static UnityEditor.Profiling.RawFrameDataView;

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

        // 单例实例
        public static PhoneManager Instance { get; private set; }

        private void OnEnable()
        {
            EventHandler.StartNewGameEvent += OnstarNewGameEvent;
        }
        private void OnDisable()
        {
            EventHandler.StartNewGameEvent -= OnstarNewGameEvent;
        }

        private void OnstarNewGameEvent()
        {
            ClosePhone();
        }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject); // 如果需要在场景切换时保持实例
            }
            else
            {
                Destroy(gameObject);
            }
        }
        public void OpenPhone()
        {
            EventHandler.CallGameStateChangeEvent(GameState.Pause);
            // 如果PhonePanel已经存在，直接激活
            if (phonePanelInstance != null)
            {
                if (phonePanelInstance.activeSelf == false)
                    phonePanelInstance.SetActive(true);
                else
                    ClosePhone();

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
            EventHandler.CallGameStateChangeEvent(GameState.GamePlay);
            if (phonePanelInstance != null)
            {
                phonePanelInstance.SetActive(false);
            }
        }

        // 修改后的 ShowPanel 方法，接受 addToHistory 参数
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

        /// <summary>
        /// 根据信息编号加载特定的MessagePrefab
        /// </summary>
        /// <param name="infoNumber">信息编号</param>
        public void LoadMessageByInfoNumber(string infoNumber)
        {
            // 找到所有激活的 CallPanel 实例并加载信息
            CallPanel[] callPanels = FindObjectsOfType<CallPanel>();
            foreach (CallPanel callPanel in callPanels)
            {
                callPanel.LoadMessageByInfoNumber(infoNumber);
            }

            // 找到所有激活的 TextMessagePanel 实例并加载信息
            TextMessagePanel[] textMessagePanels = FindObjectsOfType<TextMessagePanel>();
            foreach (TextMessagePanel textMessagePanel in textMessagePanels)
            {
                textMessagePanel.LoadMessageByInfoNumber(infoNumber);
            }

            // 找到所有激活的 MessagePanel 实例并加载信息
            MessagePanel[] messagePanels = FindObjectsOfType<MessagePanel>();
            foreach (MessagePanel messagePanel in messagePanels)
            {
                messagePanel.LoadMessageByInfoNumber(infoNumber);
            }

            NoteMessagePanel[] noteMessagePanels = FindObjectsOfType<NoteMessagePanel>();
            foreach (NoteMessagePanel noteMessagePanel in noteMessagePanels)
            {
                noteMessagePanel.LoadMessageByInfoNumber(infoNumber);
            }

            //Call三级面板
            CallMessagePanel[] callMessagePanels = FindObjectsOfType<CallMessagePanel>();
            foreach (CallMessagePanel callMessagePanel in callMessagePanels)
            {
                callMessagePanel.LoadMessageByInfoNumber(infoNumber);
            }

            // 检查是否至少加载了一个面板信息
            if (callPanels.Length == 0 && textMessagePanels.Length == 0 && messagePanels.Length == 0)
            {
                Debug.LogWarning($"No panels found that can load message with infoNumber: {infoNumber}");
            }
        }


        /// <summary>
        /// 泛型方法，根据面板名称和类型获取面板实例
        /// </summary>
        /// <typeparam name="T">面板的类型，继承自 UIPanelBase</typeparam>
        /// <param name="panelName">面板的名称</param>
        /// <returns>面板实例或 null</returns>
        private T GetPanel<T>(string panelName) where T : UIPanelBase
        {
            if (uiPanels.TryGetValue(panelName, out GameObject panelObj))
            {
                return panelObj.GetComponent<T>();
            }
            else
            {
                Debug.LogWarning($"Panel {panelName} not found in uiPanels.");
                return null;
            }
        }
        
    }
}
