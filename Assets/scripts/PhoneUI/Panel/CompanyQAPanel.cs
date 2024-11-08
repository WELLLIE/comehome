using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using OfficeOpenXml;
using System.Linq;

namespace UI.PhoneUI
{
    public class CompanyQAPanel : UIPanelBase
    {
        public Transform Container;

        [Header("Boss面板")]
        public string bossPanel;
        public GameObject BossPrefab;
        [Header("群聊面板")]
        public string groupChatPanel;
        public GameObject groupChatPrefab;

        void Start()
        {
            Init();
        }

        private void Init()
        {
            CreatePrefab(bossPanel, BossPrefab);
            CreatePrefab(groupChatPanel, groupChatPrefab);
        }

        private void CreatePrefab(string panel, GameObject Prefab)
        {
            GameObject Instance = Instantiate(Prefab, Container);


            // 添加按钮功能
            Button button = Instance.GetComponent<Button>();
            if (button != null)
            {
                string panelName = panel;
                button.onClick.AddListener(() => phoneManager.ShowPanel(panelName, true));
            }

            // 如果独立面板尚未注册，则注册它
            if (!phoneManager.uiPanels.ContainsKey(panel))
            {
                // 假设独立面板的预制件存放在 Resources/Panels/ 目录下
                GameObject panelPrefab = Resources.Load<GameObject>($"Panels/{panel}");
                if (panelPrefab != null)
                {
                    PanelData panelData = ScriptableObject.CreateInstance<PanelData>();
                    panelData.panelName = panel;
                    panelData.panelPrefab = panelPrefab; // 从资源中加载预制件
                    panelData.panelType = PanelType.SubApplication; // 根据需求设置面板类型

                    phoneManager.RegisterPanel(panelData);
                }
                else
                {
                    Debug.LogWarning($"独立面板预制件未找到: Panels/{panel}");
                }
            }
        }
    }

}