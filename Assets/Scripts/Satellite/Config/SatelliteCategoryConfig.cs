using System.Collections.Generic;
using UnityEngine;

namespace Assets.Scripts.Satellite.Config
{

    public enum Category
    {
        GNSS,
        COMMUNICATION
    }
    public sealed record SatelliteCategoryConfig
    {
        public IReadOnlyList<SatelliteConstellationConfig> Members { get; }
        public string Name { get => this.Category.ToString(); }
        public Category Category { get; }



        private SatelliteCategoryConfig(Category category, IReadOnlyList<SatelliteConstellationConfig> members)
        {
            this.Category = category;
            Members = members;
            ALL_CATEGORIES.Add(this);
        }

        public static readonly List<SatelliteCategoryConfig> ALL_CATEGORIES = new();


        public static readonly SatelliteCategoryConfig GNSS = new(Category.GNSS, new List<SatelliteConstellationConfig>
        {
            new(Constellation.GPS, "gps-ops", Color.blue),
            new(Constellation.GLONASS, "glo-ops", Color.lightBlue),
            new(Constellation.GALILEO, "galileo", Color.darkBlue),
            new(Constellation.BEIDOU, "beidou", Color.blueViolet),
            new(Constellation.SBAS, "sbas", Color.skyBlue)
        });

        public static readonly SatelliteCategoryConfig COMMUNICATION = new(Category.COMMUNICATION, new List<SatelliteConstellationConfig>
        {
            new(Constellation.STARLINK, "starlink", Color.yellow)
        });


    }
}
