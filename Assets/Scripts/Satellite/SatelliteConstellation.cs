using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Assets.Scripts.Celestrak;
using Unity.Android.Gradle.Manifest;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using Zeptomoby.OrbitTools;

namespace Assets.Scripts.Satellite
{
    public class SatelliteConstellation : MonoBehaviour
    {
        private readonly List<Satellite> satellites = new();

        [SerializeField]
        private GameObject satellitePrefab;
        private World world;
        private SatelliteGroupConfig type;

        private static readonly TimeSpan OMM_STALE_TIME = TimeSpan.FromDays(10);


        private readonly List<Tuple<string, List<AZdata>>> data = new();


        [Serializable]
        private readonly struct AZdata
        {
            public readonly float azimuth;
            public readonly float zenith;
            public readonly string satelliteName;
            public readonly string satelliteNoradId;

            public AZdata(float azimuth, float zenith, string satelliteName, string satelliteNoradId)
            {
                this.azimuth = azimuth;
                this.zenith = zenith;
                this.satelliteName = satelliteName;
                this.satelliteNoradId = satelliteNoradId;
            }

        }

        public bool Active
        {
            get => active; set
            {
                gameObject.SetActive(active);
                active = value;
            }
        }

        private bool active;

        private void LoadOmmFile(string file)
        {
            XmlDocument ommDoc = new();
            ommDoc.Load(file);

            List<Omm> OrbitMeanMessages = Omm.Parse(ommDoc);
            OrbitMeanMessages.ForEach(CreateSatellite);
        }

        private static bool CheckOmmValid(string file)
        {
            if (File.Exists(file))
            {
                DateTime lastWrite = File.GetLastWriteTimeUtc(file);
                TimeSpan timeSinceWrite = DateTime.UtcNow - lastWrite;
                if (timeSinceWrite >= OMM_STALE_TIME)
                    return false;
                return true;
            }
            return false;
        }

        public void Initialize(SatelliteGroupConfig group)
        {
            type = group;
            if (CheckOmmValid(group.OmmFile))
            {
                Debug.Log($"Omm file missing or stale for {group.Name}. Downloading file");
                LoadOmmFile(group.OmmFile);
            }
            else
                _ = DownloadThenLoad();
        }

        private async Awaitable DownloadThenLoad()
        {
            Debug.Log("Downloading file from celestrak");
            bool success = await Downloader.Download(type.CelestrakQuery, type.OmmFile);
            if (success)
            {
                Debug.Log("Download successful");
                LoadOmmFile(type.OmmFile);
            }
            else
                Debug.LogError("Failed to download file");
        }

        private void CreateSatellite(Omm omm)
        {
            var newSatelliteObj = Instantiate(satellitePrefab, transform);
            var newSatellite = newSatelliteObj.GetComponent<Satellite>();

            newSatellite.Initialize(omm);
            newSatellite.Color = type.Color;

            satellites.Add(newSatellite);
        }

        public void Update()
        {
            UpdateSatellites(world.WorldTimeJulian, world.ViewerPositionECI);

        }

        void Start()
        {
            world = World.Instance;
        }
        public void UpdateSatellites(Julian time, EciTime viewerLocation)
        {
            satellites.ForEach((s) => s.UpdatePosition(time, viewerLocation));


            //Do only for gallieo
            if (type != SatelliteGroupConfig.GALILEO)
                return;

            List<AZdata> snapshot = new(satellites.Count);
            foreach (Satellite sat in satellites)
            {
                var az = sat.GetAzimuthZenith(time, viewerLocation);

                AZdata d = new(az.x, az.y, sat.Name, sat.NoradId);
                snapshot.Add(d);
            }

            data.Add(new(time.ToTime().ToString(), snapshot));
        }

        void OnDestroy()
        {
            if (data.Count == 0)
                return;

            StringBuilder builder = new();

            builder.AppendLine("Date,Satellite Name, NoradId, azimuth, zenith");

            foreach (var entry in data)
            {
                foreach (var az in entry.Item2)
                {
                    builder.AppendLine($"{entry.Item1},{az.satelliteName},{az.satelliteNoradId},{az.azimuth},{az.zenith}");
                }
            }

            string savePath = Path.Combine(UnityEngine.Application.persistentDataPath, "data" + ".csv");
            File.WriteAllText(savePath, builder.ToString());
        }

    }
}