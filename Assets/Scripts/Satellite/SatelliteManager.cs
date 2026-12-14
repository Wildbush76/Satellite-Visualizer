using System.Collections.Generic;
using Assets.Scripts.Satellite.Config;
using UnityEngine;

namespace Assets.Scripts.Satellite
{

    public class SatelliteManager : MonoBehaviour
    {
        [SerializeField]
        private GameObject satelliteConstellationPrefab;

        [SerializeField]
        private readonly int MAX_UPDATES_PER_FRAME = 500;

        public readonly Dictionary<string, SatelliteConstellation> constellations = new();

        private void Awake()
        {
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

        public void Update()
        {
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