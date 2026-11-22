using UnityEngine;

namespace OgreGame
{
    public class DamagePlayer : MonoBehaviour
    {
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
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if(playerStats != null && anim.GetBool("IsAttacking"))
            {
                playerStats.TakeDamage(damage);
            }
        }
        /*
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireCube(transform.position, Vector3.one);
        }
        */
    }
}

