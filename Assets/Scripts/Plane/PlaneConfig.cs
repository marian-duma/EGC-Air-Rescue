namespace Plane
{
    using UnityEngine;

    [CreateAssetMenu(menuName = "Planes/PlaneConfig")]
    public class PlaneConfig : ScriptableObject
    {
        public float maxFuel = 100f;
        public float fuelConsumptionPerSecond = 1f;
        public float brakingForce = 10f;
        public int maxPassengers = 15;
        public int baseRewardForPassenger = 10;
    }
}