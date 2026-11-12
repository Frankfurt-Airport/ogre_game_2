using UnityEngine;
using Ilumisoft.HealthSystem;

namespace OgreGame
{
    public class TestDamageEnemy : MonoBehaviour
    {
        private float damage = 10;
        private void OnTriggerEnter(Collider other)
        {
            Health health = other.GetComponent<Health>();
            if (health != null)
            {
                health.ApplyDamage(damage);
            }
        }
    }
}
