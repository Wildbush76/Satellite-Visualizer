using System;
using UnityEngine;
using Zeptomoby.OrbitTools;

namespace Assets.Scripts
{
    public class World : MonoBehaviour
    {
        public static World Instance { get; private set; }

        public DateTime WorldTime
        {
            get => worldTime;
            private set
            {
                worldTime = value;
                worldTimeJulian = new Julian(value);
            }
        }
        public Julian WorldTimeJulian { get => worldTimeJulian; }
        private DateTime worldTime;
        private Julian worldTimeJulian;
        public Site Site { get; private set; } = new Site(0, 0, 0);
        public EciTime ViewerPositionECI
        {
            get => Site.PositionEci(WorldTimeJulian);
        }

        private void Awake()
        {
            if (Instance != null && Instance != null)
            {
                Debug.LogWarning("More than instance of World found. Destroying extra");
                Destroy(gameObject);
                return;
            }

            Instance = this;
            worldTime = DateTime.UtcNow;
            DontDestroyOnLoad(gameObject);
        }


        private void Update()
        {
            WorldTime = WorldTime.AddHours(Time.deltaTime / 5);
        }

        private void InitGPS()
        {

#if MOBILE
            if (!Permission.HasUserAuthorizedPermission(Permission.FineLocation))
            {
                PermissionCallbacks callback = new();
                callback.PermissionGranted += PermissionGrantedCallback;

                Permission.RequestUserPermission(Permission.FineLocation);
            }

#endif
        }

        private void PermissionGrantedCallback(string permission)
        {

        }

    }
}