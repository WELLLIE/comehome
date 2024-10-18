using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PhoneUI
{
    public class HomePanel : UIPanelBase
    {
        public Transform appButtonContainer;

        public List<Button> appButtons;

        public override void Initialize(PhoneManager manager)
        {
            base.Initialize(manager);

            appButtons.Clear();

            Button[] buttons = appButtonContainer.GetComponentsInChildren<Button>(includeInactive: true);

            foreach (var button in buttons)
            {
                if (button != null)
                {
                    appButtons.Add(button);

                    RegisterButton(button, button.name);
                }
                else
                {
                    Debug.LogWarning("找到的子物体中某个Button组件为空。");
                }
            }
        }

    }

}
