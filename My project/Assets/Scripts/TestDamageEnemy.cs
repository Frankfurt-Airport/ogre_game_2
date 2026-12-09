using UnityEngine;
using Ilumisoft.HealthSystem;
using System.Collections;

namespace OgreGame
{
    public class TestDamageEnemy : MonoBehaviour
    {
        // this script is attached to the player's weapon

        [SerializeField]
        public float damage = 30;
        private BoxCollider clider;
        private Animator anim;

        void Start()
        {
            clider = GetComponent<BoxCollider>();
            anim = GetComponentInParent<Animator>();
        }
        
        void Update()
        {
            // enables or disables weapon collider depending on animator bool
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
            // does damage to enemy if the player attacking bool is enabled
            if (anim.GetBool("IsAttacking"))
            {
                Health health = other.GetComponent<Health>();
                if (health != null)
                {

                    health.ApplyDamage(damage);
                }
            }
        }
    }
}
