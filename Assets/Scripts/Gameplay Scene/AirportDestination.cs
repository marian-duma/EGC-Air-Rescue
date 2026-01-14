namespace Gameplay_Scene
{
    using UnityEngine;

    public class AirportDestination : MonoBehaviour
    {
        [SerializeField] private float rewardMultiplier = 2f;

        public float RewardMultiplier => rewardMultiplier;
    }
}