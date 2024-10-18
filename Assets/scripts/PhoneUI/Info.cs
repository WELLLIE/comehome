using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace UI.PhoneUI
{
    public class Info : MonoBehaviour
    {
        public TMP_Text senderNameText;
        public TMP_Text sendTimeText;

        [SerializeField]
        private string infoNumber;

        [SerializeField]
        private bool loadImmediately;

        public string InfoNumber => infoNumber;
        public bool LoadImmediately => loadImmediately;

        // 设置信息编号的方法
        public void SetInfoNumber(string number)
        {
            infoNumber = number;
        }

        // 设置是否直接加载面板的方法
        public void SetLoadImmediately(bool load)
        {
            loadImmediately = load;
        }

    }
}
