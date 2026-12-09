// Written by Henry Schmidt

using UnityEngine;

namespace OgreGame
{
    public class GatorDamagePlayer : MonoBehaviour
    {
        [SerializeField]
        private int damage;
        private Animator anim;
        

        void Start()
        {
            anim = GetComponentInParent<Animator>();
        }

        
        private void OnTriggerEnter(Collider other)
        {
            // damages player if the gator is attacking and they hit the collider
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if (playerStats != null && anim.GetBool("IsAttacking"))
            {
                playerStats.TakeDamage(damage);
            }
        }
    }
}
