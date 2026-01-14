namespace Plane
{
    using UnityEngine;

    public class PassengerSystem : MonoBehaviour
    {
        [SerializeField] private PlaneConfig _config;

        public int CurrentPassengers { get; private set; }
        public int Capacity => _config.maxPassengers;

        public bool HasPassengers => CurrentPassengers > 0;
        public bool IsFull => CurrentPassengers >= Capacity;

        public void LoadPassengers()
        {
            CurrentPassengers = Capacity;
        }

        public int UnloadPassengers()
        {
            int count = CurrentPassengers;
            CurrentPassengers = 0;
            return count;
        }

        public int CalculateReward(float destinationMultiplier)
        {
            return Mathf.RoundToInt(
                CurrentPassengers * _config.baseRewardForPassenger * destinationMultiplier
            );
        }
    }
}