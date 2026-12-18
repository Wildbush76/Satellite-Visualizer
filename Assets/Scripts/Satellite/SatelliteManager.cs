using System.Collections.Generic;
using Assets.Scripts.Satellite.Config;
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
        private readonly List<SatelliteConstellation> constellationList = new();

        private int constellationUpdatePointer = 0;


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


        private void CreateGroup(SatelliteCategoryConfig category, SatelliteConstellationConfig constellationConfig)
        {
            var obj = Instantiate(satelliteConstellationPrefab, transform);
            SatelliteConstellation constellation = obj.GetComponent<SatelliteConstellation>();
            constellationList.Add(constellation);//Add for the update loop

            GameObject prefab = GetPrefabFromConfig(category);
            constellation.Initialize(constellationConfig, prefab);

            if (!constellations.TryAdd(constellationConfig.CelestrakId, constellation))
            {
                Debug.LogWarning(string.Format("A satellite group with the type %s already exists!", constellationConfig.ToString()), obj);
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

            int remainingUpdates = MAX_UPDATES_PER_FRAME;
            if (constellationList.Count <= 0)
                return;

            while (remainingUpdates > 0)
            {
                remainingUpdates = constellationList[constellationUpdatePointer].UpdateSatellites(remainingUpdates);
                if (remainingUpdates > 0)
                {
                    constellationUpdatePointer = (constellationUpdatePointer + 1) % constellationList.Count;
                }
            }
        }
    }
}