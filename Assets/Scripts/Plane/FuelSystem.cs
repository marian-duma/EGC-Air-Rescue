namespace Plane
{
    using UnityEngine;
    using System;

    public class FuelSystem : MonoBehaviour
    {

        [SerializeField] private PlaneConfig _config;
        [SerializeField] private AccelerationController _acceleration;

        public float CurrentFuel { get; private set; }
        public float MaxFuel => _config.maxFuel;

        private bool _fuelEmpty;

        private void Start()
        {
            CurrentFuel = MaxFuel;
        }

        public float GetNormalisedFuel()
        {
            return CurrentFuel / MaxFuel;
        }
        
        private void Update()
        {
            ConsumeFuel();
        }

        private void ConsumeFuel()
        {
            if (_fuelEmpty) return;

            CurrentFuel -= _config.fuelConsumptionPerSecond * Time.deltaTime;

            if (CurrentFuel <= 0)
            {
                CurrentFuel = 0;
                _fuelEmpty = true;
                _acceleration.NoMoreFuel();
            }
        }

        public void AddFuel(float amount)
        {
            CurrentFuel = Mathf.Min(CurrentFuel + amount, MaxFuel);
            _acceleration.FuelAppears();
            _fuelEmpty = false;
        }
    }
}