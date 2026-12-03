
using Meta.XR.ImmersiveDebugger.UserInterface.Generic;
using UnityEngine;
using UnityEngine.UIElements;


namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public partial class UiManager : MonoBehaviour
    {
        private int UIVersion = -1;
        void Start()
        {
            var panel = GetComponent<PanelRenderer>();
            panel.RegisterUIReloadCallback(OnUIReload);
            //SetupSatelliteVisualControls();
        }

        private void OnUIReload(PanelRenderer panelRenderer, VisualElement root, int version)
        {
            if (version == UIVersion)
                return;
            UIVersion = version;

            var tree = root.Q<MultiColumnTreeView>("tree");
            SetupSatelliteVisualControls(tree);
        }


    }
}