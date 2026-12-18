using System;
using Assets.Scripts.Satellite.Config;
using TMPro;
using UnityEngine;

namespace Assets.Scripts.Satellite
{
    public class LabeledSatellite : Satellite
    {
        [SerializeField]
        private TextMeshPro label;

        public override void Initialize(SatelliteConfig config)
        {
            base.Initialize(config);
            label.text = config.omm.NoradIdStr;
        }

    }
}