using Plane;

namespace UnityEngine.UI
{
    using UnityEngine;

    public class CoinPickup : PickupBase
    {
        [SerializeField] private int coins = 100;

        protected override void OnPickup(GameObject player)
        {
            var wallet = player.GetComponent<PlaneWallet>();
            Debug.Log("Coins Added!");
            int money = PlayerPrefs.GetInt("money");
            money += coins;
            PlayerPrefs.SetInt("money",money);
            if (wallet != null)
                wallet.AddCoins(coins);
            Destroy(gameObject);
        }
    }
}