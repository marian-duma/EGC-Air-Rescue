using Plane;

namespace UnityEngine.UI
{
    using UnityEngine;

    public class FuelPickup : PickupBase
    {
        [SerializeField] private float fuelAmount = 25f;

        protected override void OnPickup(GameObject player)
        {
            var fuelSystem = player.GetComponent<FuelSystem>();
            if (fuelSystem != null)
                fuelSystem.AddFuel(fuelAmount);
            Destroy(gameObject);
        }
    }
}