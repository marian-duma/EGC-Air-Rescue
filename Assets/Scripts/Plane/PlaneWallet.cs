namespace Plane
{
    using UnityEngine;

    public class PlaneWallet : MonoBehaviour
    {
        public int Coins { get; private set; }

        public void AddCoins(int amount)
        {
            Coins += amount;
        }
    }
}