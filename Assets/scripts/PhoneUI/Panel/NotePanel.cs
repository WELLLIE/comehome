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
    public class NotePanel : UIPanelBase
    {
        public Transform Container;
        public GameObject Prefab;

        public string currentEventString;
        public string currentRuleString;

        [Header("当前事件的Panel")]
        public string noteEventPanel;
        [Header("所遇规则的Panel")]
        public string noteRulePanel;

        void Start()
        {
            Init();
        }

        private void Init()
        {
            CreatePrefab(currentEventString, noteEventPanel);
            CreatePrefab(currentRuleString, noteRulePanel);
        }

        private void CreatePrefab(string name, string panel)
        {
            GameObject Instance = Instantiate(Prefab, Container);

            // 组件填充文本字段
            Info infoComponent = Instance.GetComponent<Info>();
            if (infoComponent != null)
            {
                infoComponent.senderNameText.text = name;
            }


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
