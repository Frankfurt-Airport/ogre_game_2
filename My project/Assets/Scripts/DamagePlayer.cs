using UnityEngine;

namespace OgreGame
{
    public class DamagePlayer : MonoBehaviour
    {
        [SerializeField]
        private int damage = 5;
        private void OnTriggerEnter(Collider other)
        {
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if(playerStats != null)
            {
                playerStats.TakeDamage(damage);
            }
        }
    }
}

