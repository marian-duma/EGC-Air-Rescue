using Plane;

namespace Gameplay_Scene
{
    using UnityEngine;

    public class AirportTrigger : MonoBehaviour
    {
        [SerializeField] private bool isDeparture;
        [SerializeField] private AirportDestination destination;
        private TakeoffLandingCoroutineController _landingCoroutineController;
        private bool locked;
        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            if(locked) return;
            var passengers = other.GetComponent<PassengerSystem>();
            var wallet = other.GetComponent<PlaneWallet>();

            if (isDeparture)
            {
                passengers.LoadPassengers();
                return;
            }

            if (destination != null)
            {
                locked = true;
                _landingCoroutineController = GetComponent<TakeoffLandingCoroutineController>();
                _landingCoroutineController.StartLanding();
                Debug.Log("Landing");
                //wallet.AddCoins(reward);
                int reward = passengers.CalculateReward(destination.RewardMultiplier);
                SceneSingleton.GetSingleton().Win(reward);
                passengers.UnloadPassengers();
                
            }
        }
    }
}