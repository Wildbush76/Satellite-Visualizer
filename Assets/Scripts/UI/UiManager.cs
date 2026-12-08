
using Assets.Scripts.Satellite;
using Meta.XR.ImmersiveDebugger.UserInterface.Generic;
using UnityEditor.Overlays;
using UnityEngine;
using UnityEngine.UIElements;


namespace Assets.Scripts.UI
{
    [RequireComponent(typeof(UIDocument))]
    public partial class UiManager : MonoBehaviour
    {

        [SerializeField]
        private SatelliteManager satelliteManager;
        private int UIVersion = -1;
        private UIDocument document;
        void Start()
        {
            document = GetComponent<UIDocument>();
            Setup(document.rootVisualElement);
        }

        private void Setup(VisualElement root)
        {
            var tree = root.Q<MultiColumnTreeView>("tree");
            SetupSatelliteVisualControls(tree);
        }


    }
}