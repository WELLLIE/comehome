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
    public class MessagePanel : UIPanelBase
    {
        public Transform messageContainer; // 消息容器
        public GameObject ownMessagePrefab;
        public GameObject otherMessagePrefab;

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
            public bool isUs;
            public string sendText;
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
                    string isUsText = worksheet.Cells[row, 1].Text.Trim().ToLower();//发信人是否是自己
                    bool isUs = isUsText == "true" || isUsText == "1";
                    string sendText = worksheet.Cells[row, 2].Text;   // 发送文本
                    string infoNumber = worksheet.Cells[row, 3].Text; // 信息编号
                    string loadImmediatelyText = worksheet.Cells[row, 4].Text.Trim().ToLower(); // 是否直接加载
                    bool loadImmediately = loadImmediatelyText == "true" || loadImmediatelyText == "1";

                    // 创建 MessageData 实例
                    MessageData messageData = new MessageData
                    {
                        isUs = isUs,
                        sendText = sendText,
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

            if (messageData.isUs)
            {
                GameObject messageInstance = Instantiate(ownMessagePrefab, messageContainer);

                MessageInfo infoComponent = messageInstance.GetComponent<MessageInfo>();
                if (infoComponent != null)
                {
                    infoComponent.sendText.text = messageData.sendText;
                    infoComponent.SetInfoNumber(messageData.infoNumber); // 赋值信息编号
                    infoComponent.SetLoadImmediately(messageData.loadImmediately); // 赋值是否直接加载
                }
            }
            else
            {
                GameObject messageInstance = Instantiate(otherMessagePrefab, messageContainer);

                MessageInfo infoComponent = messageInstance.GetComponent<MessageInfo>();
                if (infoComponent != null)
                {
                    infoComponent.sendText.text = messageData.sendText;
                    infoComponent.SetInfoNumber(messageData.infoNumber); // 赋值信息编号
                    infoComponent.SetLoadImmediately(messageData.loadImmediately); // 赋值是否直接加载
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
