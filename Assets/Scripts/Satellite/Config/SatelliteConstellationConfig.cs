
using System.Collections.Generic;
using System.IO;
using Assets.Scripts.Celestrak;
using UnityEngine;

namespace Assets.Scripts.Satellite.Config
{

    public sealed record SatelliteConstellationConfig
    {
        public enum SatelliteCategory
        {
            GNSS,
            COMMUNICATION,
            MISC

        }

        public string Name { get; }
        public string CelestrakId { get; }
        public Color Color { get; }
        public string OmmFile { get => Path.Combine(Application.persistentDataPath, CelestrakId + ".xml"); }
        public string CelestrakQuery { get => Downloader.GetCelestrakUrl("GROUP", CelestrakId, "xml"); }


        public SatelliteConstellationConfig(string name, string celestrakId, Color color)
        {
            Name = name;
            CelestrakId = celestrakId;
            Color = color;

        }


    }


}