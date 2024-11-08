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
    public class TextMessagePanel : UIPanelBase
    {
        public Transform messageContainer; // 消息容器
        public GameObject messagePrefab;   // 消息预制件

        public string excelFilePath; // Excel 文件路径

        private Dictionary<string, MessageData> messageDataDict = new Dictionary<string, MessageData>();

        private HashSet<string> loadedMessageInfoNumbers = new HashSet<string>();

        void Start()
        {
            LoadMessagesFromExcel(); // 从 Excel 文件加载消息
        }

        // 定义消息信息的数据结构
        private class MessageData
        {
            public string senderName;
            public string sendTime;
            public bool hasIndependentPanel;
            public string independentPanelName;
            public string infoNumber;
            public bool loadImmediately;
        }

        // 从 Excel 文件加载消息
        private void LoadMessagesFromExcel()
        {
            FileInfo fileInfo = new FileInfo(excelFilePath);
            if (!fileInfo.Exists)
            {
                Debug.LogError("Excel 文件未找到: " + excelFilePath);
                return;
            }

            using (ExcelPackage package = new ExcelPackage(fileInfo))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.FirstOrDefault();
                if (worksheet == null)
                {
                    Debug.LogError("Excel 工作表不存在或位置超出范围");
                    return;
                }
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // 跳过第一行（标题）
                {
                    string senderName = worksheet.Cells[row, 1].Text; // 发送人姓名
                    string sendTime = worksheet.Cells[row, 2].Text;   // 发送时间
                    string boolText = worksheet.Cells[row, 3].Text.Trim().ToLower();
                    bool hasIndependentPanel = boolText == "true" || boolText == "1"; // 是否有独立面板
                    string independentPanelName = worksheet.Cells[row, 4].Text; // 独立面板名称
                    string infoNumber = worksheet.Cells[row, 5].Text; // 信息编号
                    string loadImmediatelyText = worksheet.Cells[row, 6].Text.Trim().ToLower(); // 是否直接加载
                    bool loadImmediately = loadImmediatelyText == "true" || loadImmediatelyText == "1";

                    // 创建 MessageData 实例
                    MessageData messageData = new MessageData
                    {
                        senderName = senderName,
                        sendTime = sendTime,
                        hasIndependentPanel = hasIndependentPanel,
                        independentPanelName = independentPanelName,
                        infoNumber = infoNumber,
                        loadImmediately = loadImmediately
                    };

                    // 添加到字典
                    if (!string.IsNullOrEmpty(infoNumber))
                    {
                        messageDataDict[infoNumber] = messageData;
                    }
                    else
                    {
                        Debug.LogWarning($"第 {row} 行的 infoNumber 为空。");
                    }

                    // 如果需要直接加载，创建 prefab
                    if (loadImmediately)
                    {
                        CreateMessagePrefab(messageData);
                        loadedMessageInfoNumbers.Add(infoNumber);
                    }
                }
            }
        }

        // 创建 MessagePrefab 并填充信息
        private void CreateMessagePrefab(MessageData messageData)
        {
            if (loadedMessageInfoNumbers.Contains(messageData.infoNumber))
            {
                Debug.Log($"MessagePrefab with infoNumber {messageData.infoNumber} 已经加载过。");
                return;
            }

            GameObject messageInstance = Instantiate(messagePrefab, messageContainer);

            // 使用 Info 组件填充文本字段
            Info infoComponent = messageInstance.GetComponent<Info>();
            if (infoComponent != null)
            {
                infoComponent.senderNameText.text = messageData.senderName;
                infoComponent.sendTimeText.text = messageData.sendTime;
                infoComponent.SetInfoNumber(messageData.infoNumber); // 赋值信息编号
                infoComponent.SetLoadImmediately(messageData.loadImmediately); // 赋值是否直接加载
            }

            Debug.Log($"Has Independent Panel: {messageData.hasIndependentPanel}, Load Immediately: {messageData.loadImmediately}");

            // 如果有独立面板，添加按钮功能
            if (messageData.hasIndependentPanel)
            {
                Button button = messageInstance.GetComponent<Button>();
                if (button != null)
                {
                    string panelName = messageData.independentPanelName;
                    button.onClick.AddListener(() => phoneManager.ShowPanel(panelName, true));
                }

                // 如果独立面板尚未注册，则注册它
                if (!phoneManager.uiPanels.ContainsKey(messageData.independentPanelName))
                {
                    // 假设独立面板的预制件存放在 Resources/Panels/ 目录下
                    GameObject panelPrefab = Resources.Load<GameObject>($"Panels/{messageData.independentPanelName}");
                    if (panelPrefab != null)
                    {
                        PanelData panelData = ScriptableObject.CreateInstance<PanelData>();
                        panelData.panelName = messageData.independentPanelName;
                        panelData.panelPrefab = panelPrefab; // 从资源中加载预制件
                        panelData.panelType = PanelType.SubApplication; // 根据需求设置面板类型

                        phoneManager.RegisterPanel(panelData);
                    }
                    else
                    {
                        Debug.LogWarning($"独立面板预制件未找到: Panels/{messageData.independentPanelName}");
                    }
                }
            }
        }

        /// <summary>
        /// 根据信息编号加载特定的 MessagePrefab。
        /// </summary>
        /// <param name="infoNumber">信息编号</param>
        public void LoadMessageByInfoNumber(string infoNumber)
        {

            if (loadedMessageInfoNumbers.Contains(infoNumber))
            {
                Debug.Log($"MessagePrefab with infoNumber {infoNumber} 已经加载过。");
                return;
            }

            if (messageDataDict.TryGetValue(infoNumber, out MessageData messageData))
            {
                CreateMessagePrefab(messageData);
                loadedMessageInfoNumbers.Add(infoNumber);
            }
            else
            {
                Debug.LogWarning($"未找到信息编号为 {infoNumber} 的 MessageData。");
            }

            //刷新scrolview的尺寸
            ScrollViewAutoResize autoResize = messageContainer.GetComponent<ScrollViewAutoResize>();
            if (autoResize != null)
            {
                autoResize.UpdateContentSize();
            }
        }
    }
}
