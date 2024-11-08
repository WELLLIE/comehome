using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PhoneUI
{
    public class UIPanelBase : MonoBehaviour
    {
        [SerializeField]
        protected PhoneManager phoneManager;

        public virtual void Initialize(PhoneManager manager)
        {
            phoneManager = manager;
        }

        protected void RegisterButton(Button button, string panelName)
        {
            if (button != null)
            {
                button.onClick.AddListener(() => phoneManager.ShowPanel(panelName));
            }
        }
    }
}