using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System;
using OfficeOpenXml;
using System.Linq;

namespace UI.PhoneUI
{
    public class TextMessagePanel : UIPanelBase
    {
        public Transform messageContainer; // 消息容器
        public GameObject messagePrefab;   // 消息预制件

        public string excelFilePath; // Excel 文件路径

        // Start 是在脚本启动时调用的
        void Start()
        {
            LoadMessagesFromExcel(); // 从 Excel 文件加载消息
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

                    GameObject messageInstance = Instantiate(messagePrefab, messageContainer);

                    // 使用 Info 组件填充文本字段
                    Info infoComponent = messageInstance.GetComponent<Info>();
                    if (infoComponent != null)
                    {
                        infoComponent.senderNameText.text = senderName;
                        infoComponent.sendTimeText.text = sendTime;
                    }

                    // 如果有独立面板，添加按钮功能
                    if (hasIndependentPanel)
                    {
                        Button button = messageInstance.GetComponent<Button>();
                        if (button != null)
                        {
                            button.onClick.AddListener(() => phoneManager.ShowPanel(independentPanelName));
                        }

                        // 如果独立面板尚未注册，则注册它
                        if (!phoneManager.uiPanels.ContainsKey(independentPanelName))
                        {
                            PanelData panelData = new PanelData
                            {
                                panelName = independentPanelName,
                                panelPrefab = messageInstance
                            };
                            phoneManager.RegisterPanel(panelData);
                        }
                    }
                }
            }
        }
    }
}