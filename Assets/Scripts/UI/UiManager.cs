
using Assets.Scripts.Satellite;
using Meta.XR.ImmersiveDebugger.UserInterface.Generic;
using UnityEngine;
using UnityEngine.UIElements;


namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(PanelRenderer))]
    public partial class UiManager : MonoBehaviour
    {

        [SerializeField]
        private SatelliteManager satelliteManager;
        private int UIVersion = -1;
        private PanelRenderer panel;
        void Start()
        {
            panel = GetComponent<PanelRenderer>();
            panel.RegisterUIReloadCallback(OnUIReload);
        }

        void OnDestroy()
        {
            panel.UnregisterUIReloadCallback(OnUIReload);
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