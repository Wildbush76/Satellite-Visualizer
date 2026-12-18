using System.Collections.Generic;
using Assets.Scripts.Satellite.Config;
using UnityEditor.Rendering;
using UnityEngine;

namespace Assets.Scripts.Satellite
{

    public class SatelliteManager : MonoBehaviour
    {



        [Header("General")]
        [SerializeField]
        private GameObject satelliteConstellationPrefab;

        [SerializeField]
        private int MAX_UPDATES_PER_FRAME = 100;

        [SerializeField]
        private Transform followTransform;

        [Header("Satellite Prefabs")]

        [SerializeField]
        private GameObject defaultSatellitePrefab;
        [SerializeField]
        private GameObject gpsSatellitePrefab;

        public readonly Dictionary<string, SatelliteConstellation> constellations = new();

        private void Awake()
        {
            LoadGroups();
        }

        private GameObject GetPrefabFromConfig(SatelliteCategoryConfig config)
        {
            return config.Category switch
            {
                Category.GNSS => gpsSatellitePrefab,
                _ => defaultSatellitePrefab,
            };
        }


        private void CreateGroup(SatelliteCategoryConfig category, SatelliteConstellationConfig constellation)
        {
            var obj = Instantiate(satelliteConstellationPrefab, transform);
            SatelliteConstellation group = obj.GetComponent<SatelliteConstellation>();


            GameObject prefab = GetPrefabFromConfig(category);
            group.Initialize(constellation, prefab);

            if (!constellations.TryAdd(constellation.CelestrakId, group))
            {
                Debug.LogWarning(string.Format("A satellite group with the type %s already exists!", constellation.ToString()), obj);
            }
        }

        private void LoadGroups()
        {
            foreach (var category in SatelliteCategoryConfig.ALL_CATEGORIES)
                foreach (var constellation in category.Members)
                    CreateGroup(category, constellation);
        }

        public void Update()
        {
            transform.position = followTransform.position;

            int updates = MAX_UPDATES_PER_FRAME;
            foreach (var constellation in constellations.Values)
            {
                updates = constellation.UpdateSatellites(updates);
                if (updates == 0)
                    return;
            }
        }

    }
}