using System.Collections.Generic;
using System.IO;
using Assets.Scripts.Satellite.Config;
using UnityEngine;

namespace Assets.Scripts.Satellite
{

    public class SatelliteManager : MonoBehaviour
    {
        public static SatelliteManager Instance { get; private set; }


        [SerializeField]
        private GameObject satelliteConstellationPrefab;

        public readonly Dictionary<string, SatelliteConstellation> constellations = new();


        private void Awake()
        {
            if (Instance != null && Instance != null)
            {
                Debug.LogWarning("More than instance of a satelliteManager found. Destroying extra");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            LoadGroups();
        }

        private void CreateGroup(SatelliteConstellationConfig type)
        {
            var obj = GameObject.Instantiate(satelliteConstellationPrefab, transform);
            SatelliteConstellation group = obj.GetComponent<SatelliteConstellation>();
            group.Initialize(type);

            if (!constellations.TryAdd(type.CelestrakId, group))
            {
                Debug.LogWarning(string.Format("A satellite group with the type %s already exists!", type.ToString()), obj);
            }
        }

        private void LoadGroups()
        {
            foreach (var category in SatelliteCategoryConfig.ALL_CATEGORIES)
                foreach (var constellation in category.Members)
                    CreateGroup(constellation);
        }

    }
}