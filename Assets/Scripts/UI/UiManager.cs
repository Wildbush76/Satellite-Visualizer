using Assets.Scripts.Satellite;
using Assets.Scripts.Satellite.Config;
using UnityEngine;

namespace Assets.Scripts.UI
{
    public class UiManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject categoryPrefab;
        [SerializeField]
        private Transform categories;
        void Start()
        {
            foreach (SatelliteCategoryConfig category in SatelliteCategoryConfig.ALL_CATEGORIES)
            {
                var obj = Instantiate(categoryPrefab, categories);
                var uiCategory = obj.GetComponent<UiSatelliteCategory>();
                uiCategory.Initialize(category);
            }
        }
    }
}