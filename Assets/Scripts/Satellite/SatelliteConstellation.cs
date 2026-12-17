using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using Assets.Scripts.Celestrak;
using Assets.Scripts.Satellite.Config;
using UnityEngine;

namespace Assets.Scripts.Satellite
{
    public class SatelliteConstellation : MonoBehaviour
    {
        private readonly List<Satellite> satellites = new();

        [SerializeField]
        private GameObject satellitePrefab;
        private World world;
        private SatelliteConstellationConfig config;
        private int updatePointer = 0;

        private static readonly TimeSpan OMM_STALE_TIME = TimeSpan.FromDays(10);

        public bool Active
        {
            get => gameObject.activeSelf; set
            {
                gameObject.SetActive(value);
            }
        }

        private List<Omm> LoadOmmFile(string file)
        {
            XmlDocument ommDoc = new();
            ommDoc.Load(file);
            return Omm.Parse(ommDoc);
        }

        private static bool CheckOmmValid(string file)
        {
            if (File.Exists(file))
            {
                DateTime lastWrite = File.GetLastWriteTimeUtc(file);
                TimeSpan timeSinceWrite = DateTime.UtcNow - lastWrite;
                if (timeSinceWrite >= OMM_STALE_TIME)
                {
                    Debug.LogWarning("File Stale!");
                    return false;
                }
                return true;
            }
            else
            {
                Debug.Log("file doesn't exist");
                return false;
            }
        }

        public void Initialize(SatelliteConstellationConfig group)
        {
            config = group;
            if (CheckOmmValid(group.OmmFile))
            {
                LoadOmmFile(group.OmmFile).ForEach(CreateSatellite);
            }
            else
            {
                Debug.Log($"Omm file missing or stale for {group.Name}.  Downloading file");
                _ = DownloadThenLoad();
            }
        }

        private async Awaitable<bool> TryDownload()
        {
            bool success = await Downloader.Download(config.CelestrakQuery, config.OmmFile);
            if (success)
            {
                Debug.Log("Download successful");
                return true;
            }
            else
            {
                Debug.LogError("Failed to download file");
                return false;
            }
        }

        private async Awaitable DownloadThenLoad()
        {
            Debug.Log("Downloading file from celestrak");
            if (await TryDownload())
            {
                var ommList = LoadOmmFile(config.OmmFile);
                ommList.ForEach(CreateSatellite);
            }
        }

        private void CreateSatellite(Omm omm)
        {
            var newSatelliteObj = Instantiate(satellitePrefab, transform);
            var newSatellite = newSatelliteObj.GetComponent<Satellite>();

            newSatellite.Initialize(omm);
            newSatellite.Color = config.Color;
            satellites.Add(newSatellite);
        }

        private async Awaitable RefreshOmm()
        {
            if (await TryDownload())
            {
                var ommList = LoadOmmFile(config.OmmFile);
                DestroySatellites();
                ommList.ForEach(CreateSatellite);
            }
        }

        private void DestroySatellites()
        {
            satellites.ForEach(s => Destroy(s.gameObject));
            satellites.Clear();
        }

        void Start()
        {
            world = World.Instance;
        }
        public int UpdateSatellites(int maxUpdates)
        {
            if (!Active)
                return maxUpdates;

            while (maxUpdates > 0)
            {
                if (updatePointer >= satellites.Count)
                {
                    updatePointer = 0;
                    return maxUpdates;
                }

                satellites[updatePointer].UpdatePosition(world.WorldTimeJulian, world.ViewerPositionECI);
                maxUpdates--;
                updatePointer++;
            }
            return 0;
        }

        private void UpdateSatellitePosition(Satellite satellite)
        {
            satellite.UpdatePosition(world.WorldTimeJulian, world.ViewerPositionECI);
        }
    }
}