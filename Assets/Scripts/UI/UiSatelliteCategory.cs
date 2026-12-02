using System.Collections.Generic;
using Assets.Scripts.Satellite;
using Assets.Scripts.Satellite.Config;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
namespace Assets.Scripts.UI
{
    public class UiSatelliteCategory : MonoBehaviour
    {

        [SerializeField]
        private Transform groupsTransform;

        [SerializeField]
        private GameObject groupPrefab;

        [SerializeField]
        private TextMeshProUGUI categoryTitle;


        private readonly List<UiSatelliteConstellation> groups = new();

        public void Initialize(SatelliteCategoryConfig category)
        {
            categoryTitle.text = category.Name;
            foreach (var constellation in category.Members)
            {
                CreateGroup(constellation);
            }
        }

        private void CreateGroup(SatelliteConstellationConfig groupConfig)
        {
            var obj = GameObject.Instantiate(groupPrefab, groupsTransform);
            var group = obj.GetComponent<UiSatelliteConstellation>();
            group.Initialize(groupConfig);
            groups.Add(group);
        }

        public void SetAllGroupActive(bool active)
        {
            groups.ForEach(g => g.SatelliteActive = active);
        }

    }
}