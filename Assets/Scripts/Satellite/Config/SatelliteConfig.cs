using UnityEngine;

namespace Assets.Scripts.Satellite.Config
{
    public readonly struct SatelliteConfig
    {
        public readonly Omm omm;
        public readonly Color color;

        public SatelliteConfig(Omm omm, Color color)
        {
            this.omm = omm;
            this.color = color;
        }
    }
}