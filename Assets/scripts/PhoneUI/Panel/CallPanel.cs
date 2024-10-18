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
    public class CallPanel : UIPanelBase
    {
        public Transform callContainer;
        public GameObject callPrefab;

        public string excelFilePath;

        void Start()
        {
            LoadCallsFromExcel(); // 从 Excel 文件加载通话
        }

        // 从 Excel 文件加载通话
        private void LoadCallsFromExcel()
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
                    string callerName = worksheet.Cells[row, 1].Text; // 姓名
                    string callTime = worksheet.Cells[row, 2].Text;   // 时间
                    string boolText = worksheet.Cells[row, 3].Text.Trim().ToLower();
                    bool hasIndependentPanel = boolText == "true" || boolText == "1"; // 是否有独立面板
                    string independentPanelName = worksheet.Cells[row, 4].Text; // 独立面板名称

                    GameObject callInstance = Instantiate(callPrefab, callContainer);

                    // 使用 Info 组件填充文本字段
                    Info infoComponent = callInstance.GetComponent<Info>();
                    if (infoComponent != null)
                    {
                        infoComponent.senderNameText.text = callerName;
                        infoComponent.sendTimeText.text = callTime;
                    }

                    Debug.Log(hasIndependentPanel);

                    // 如果有独立面板，添加按钮功能
                    if (hasIndependentPanel)
                    {
                        Button button = callInstance.GetComponent<Button>();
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
                                panelPrefab = callInstance
                            };
                            phoneManager.RegisterPanel(panelData);
                        }
                    }
                }
            }
        }
    }
}