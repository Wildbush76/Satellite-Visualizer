using Assets.Scripts.Satellite.Config;
using UnityEngine;
using Zeptomoby.OrbitTools;
namespace Assets.Scripts.Satellite
{
    [RequireComponent(typeof(SpriteRenderer))]
    public class Satellite : MonoBehaviour
    {
        [SerializeField]
        private float ORBIT_RANGE = 10;//unity units - This is how far they will actually be

        private Transform focus;//the point all the satellites look at
        protected SpriteRenderer sprite;
        private Orbit orbit;
        private Color color = Color.gray;

        public virtual void Initialize(SatelliteConfig config)
        {
            orbit = new(config.omm);
            color = config.color;
        }

        private void Start()
        {
            focus = transform.parent;
            sprite = GetComponent<SpriteRenderer>();
            sprite.color = color;
        }

        public void UpdatePosition(Julian time, EciTime viewerLocation)
        {
            double mpe = orbit.Epoch.Diff(time).TotalMinutes;

            var positionECI = orbit.PositionEci(mpe);
            Vector eci = positionECI.Position;
            Vector viewer = viewerLocation.Position;

            Vector3 toSatellite = new((float)(eci.X - viewer.X), (float)(eci.Y - viewer.Y), (float)(eci.Z - viewer.Z));
            toSatellite = toSatellite.normalized * ORBIT_RANGE;

            transform.localPosition = toSatellite;

            var toFocus = transform.localPosition - focus.position;
            transform.rotation = Quaternion.LookRotation(toFocus, Vector3.up);
        }
    }
}