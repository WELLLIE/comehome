using System.Collections.Generic;
using UnityEngine;

namespace UI.PhoneUI
{
    public enum PanelType
    {
        PhoneUI,
        Main,
        Application,
        SubApplication
    }

    [CreateAssetMenu(fileName = "NewPanelData", menuName = "UI/PanelData")]
    public class PanelData : ScriptableObject
    {
        public string panelName;       // 面板的名称
        public GameObject panelPrefab; // 面板的预制件
        public PanelType panelType;    // 面板的种类
    }
}
