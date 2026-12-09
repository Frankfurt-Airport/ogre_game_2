// Written by Henry Schmidt

using UnityEngine;

namespace OgreGame
{
    public class DamagePlayer : MonoBehaviour
    {
        // this script is attached to enemy weapons

        [SerializeField]
        private int damage;
        private Animator anim;
        private Collider clider;

        void Start()
        {
            anim = GetComponentInParent<Animator>();
            clider = GetComponent<Collider>();
        }

        void Update()
        {
            // attack animation has an IsAttacking enable flag
            // this enables the collider whenever that bool is on
            if (anim.GetBool("IsAttacking"))
            {
                clider.enabled = true;
            }
            else
            {
                clider.enabled = false;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            // once the collider is enabled, it must enter the player's collider to deal damage
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if(playerStats != null && anim.GetBool("IsAttacking"))
            {
                playerStats.TakeDamage(damage);
            }
        }
    }
}

