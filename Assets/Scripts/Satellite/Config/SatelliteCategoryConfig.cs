using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Satellite.Config
{

    public sealed record SatelliteCategoryConfig
    {
        public enum SatelliteCategory
        {
            GNSS,
            COMMUNICATION,

        }

        public IReadOnlyList<SatelliteConstellationConfig> Members { get; }
        public string Name { get; }


        private SatelliteCategoryConfig(string name, IReadOnlyList<SatelliteConstellationConfig> members)
        {
            Name = name;
            Members = members;
            ALL_CATEGORIES.Add(this);
        }

        public static readonly List<SatelliteCategoryConfig> ALL_CATEGORIES = new();


        public static readonly SatelliteCategoryConfig GNSS = new("GNSS", new List<SatelliteConstellationConfig>
        {
            new("GPS", "gps-ops", Color.blue),
            new("GLONASS", "glo-ops", Color.lightBlue),
            new("GALILEO", "galileo", Color.darkBlue),
            new("BEIDOU", "beidou", Color.blueViolet),
            new("SBAS", "sbas", Color.skyBlue)
        });

        public static readonly SatelliteCategoryConfig COMMUNICATION = new("Communication", new List<SatelliteConstellationConfig>
        {
            new("Starlink", "starlink", Color.yellow)
        });


    }
}
