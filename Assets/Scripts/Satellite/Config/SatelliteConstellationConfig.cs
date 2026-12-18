using System.IO;
using Assets.Scripts.Celestrak;
using Unity.Profiling;
using UnityEngine;

namespace Assets.Scripts.Satellite.Config
{
    public enum Constellation
    {
        GPS,
        GLONASS,
        GALILEO,
        BEIDOU,
        SBAS,
        STARLINK
    }
    public sealed record SatelliteConstellationConfig
    {
        public Constellation Constellation { get; }
        public string Name { get => this.Constellation.ToString(); }
        public string CelestrakId { get; }
        public Color Color { get; }
        public string OmmFile { get => Path.Combine(Application.persistentDataPath, CelestrakId + ".xml"); }
        public string CelestrakQuery { get => Downloader.GetCelestrakUrl("GROUP", CelestrakId, "xml"); }
        public SatelliteConstellationConfig(Constellation constellation, string celestrakId, Color color)
        {
            this.Constellation = constellation;
            CelestrakId = celestrakId;
            Color = color;
        }
    }
}