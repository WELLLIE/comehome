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
    public class CallPanel : UIPanelBase
    {
        public Transform callContainer;
        public GameObject callPrefab;

        public string excelFilePath;

        private Dictionary<string, CallData> callDataDict = new Dictionary<string, CallData>();

        private HashSet<string> loadedCallInfoNumbers = new HashSet<string>();

        void Start()
        {
            LoadCallsFromExcel(); // 从 Excel 文件加载通话
        }

        // 定义通话信息的数据结构
        private class CallData
        {
            public string callerName;
            public string callTime;
            public bool hasIndependentPanel;
            public string independentPanelName;
            public string infoNumber;
            public bool loadImmediately;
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
                    string infoNumber = worksheet.Cells[row, 5].Text; // 信息编号
                    string loadImmediatelyText = worksheet.Cells[row, 6].Text.Trim().ToLower(); // 是否直接加载
                    bool loadImmediately = loadImmediatelyText == "true" || loadImmediatelyText == "1";

                    // 创建 CallData 实例
                    CallData callData = new CallData
                    {
                        callerName = callerName,
                        callTime = callTime,
                        hasIndependentPanel = hasIndependentPanel,
                        independentPanelName = independentPanelName,
                        infoNumber = infoNumber,
                        loadImmediately = loadImmediately
                    };

                    // 添加到字典
                    if (!string.IsNullOrEmpty(infoNumber))
                    {
                        callDataDict[infoNumber] = callData;
                    }
                    else
                    {
                        Debug.LogWarning($"第 {row} 行的 infoNumber 为空。");
                    }

                    // 如果需要直接加载，创建 prefab
                    if (loadImmediately)
                    {
                        CreateCallPrefab(callData);
                        loadedCallInfoNumbers.Add(infoNumber);
                    }
                }
            }
        }

        // 创建 CallPrefab 并填充信息
        private void CreateCallPrefab(CallData callData)
        {
            if (loadedCallInfoNumbers.Contains(callData.infoNumber))
            {
                Debug.Log($"CallPrefab with infoNumber {callData.infoNumber} 已经加载过。");
                return;
            }

            GameObject callInstance = Instantiate(callPrefab, callContainer);

            // 使用 Info 组件填充文本字段
            Info infoComponent = callInstance.GetComponent<Info>();
            if (infoComponent != null)
            {
                infoComponent.senderNameText.text = callData.callerName;
                infoComponent.sendTimeText.text = callData.callTime;
                infoComponent.SetInfoNumber(callData.infoNumber); // 赋值信息编号
                infoComponent.SetLoadImmediately(callData.loadImmediately); // 赋值是否直接加载
            }

            Debug.Log($"Has Independent Panel: {callData.hasIndependentPanel}, Load Immediately: {callData.loadImmediately}");

            // 如果有独立面板，添加按钮功能
            if (callData.hasIndependentPanel)
            {
                Button button = callInstance.GetComponent<Button>();
                if (button != null)
                {
                    string panelName = callData.independentPanelName;
                    button.onClick.AddListener(() => phoneManager.ShowPanel(panelName, true));
                }

                // 如果独立面板尚未注册，则注册它
                if (!phoneManager.uiPanels.ContainsKey(callData.independentPanelName))
                {
                    // 假设独立面板的预制件存放在 Resources/Panels/ 目录下
                    GameObject panelPrefab = Resources.Load<GameObject>($"Panels/{callData.independentPanelName}");
                    if (panelPrefab != null)
                    {
                        PanelData panelData = ScriptableObject.CreateInstance<PanelData>();
                        panelData.panelName = callData.independentPanelName;
                        panelData.panelPrefab = panelPrefab; // 从资源中加载预制件
                        panelData.panelType = PanelType.SubApplication; // 根据需求设置面板类型

                        phoneManager.RegisterPanel(panelData);
                    }
                    else
                    {
                        Debug.LogWarning($"独立面板预制件未找到: Panels/{callData.independentPanelName}");
                    }
                }
            }
        }

        /// <summary>
        /// 根据信息编号加载特定的 CallPrefab。
        /// </summary>
        /// <param name="infoNumber">信息编号</param>
        public void LoadMessageByInfoNumber(string infoNumber)
        {

            if (loadedCallInfoNumbers.Contains(infoNumber))
            {
                Debug.Log($"CallPrefab with infoNumber {infoNumber} 已经加载过。");
                return;
            }

            if (callDataDict.TryGetValue(infoNumber, out CallData callData))
            {
                CreateCallPrefab(callData);
                loadedCallInfoNumbers.Add(infoNumber);
            }
            else
            {
                Debug.LogWarning($"未找到信息编号为 {infoNumber} 的 CallData。");
            }

            //刷新scrolview的尺寸
            ScrollViewAutoResize autoResize = callContainer.GetComponent<ScrollViewAutoResize>();
            if (autoResize != null)
            {
                autoResize.UpdateContentSize();
            }
        }
    }
}
