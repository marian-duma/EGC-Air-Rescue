using Gameplay_Scene;

namespace Obstacles
{
    using UnityEngine;

    public class Obstacle : MonoBehaviour, IDeadly
    {
        public void Kill(GameObject target)
        {
            var gm = FindObjectOfType<GameManager>();
            gm.GameOver();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (!collision.gameObject.CompareTag("Player")) return;
            Kill(collision.gameObject);
        }
    }
}