using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace UI.PhoneUI
{
    public class PhonePanel : UIPanelBase
    {
        public Transform panelContainer;

        public Button BackButton;
        public Button HomeButton;

        public GameObject BottomButtons;

        public override void Initialize(PhoneManager manager)
        {
            base.Initialize(manager);

            BackButton.onClick.AddListener(() => phoneManager.GoBack());

            HomeButton.onClick.AddListener(() => phoneManager.GoToMainMenu());
        }

        // Start is called before the first frame update
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }

}
