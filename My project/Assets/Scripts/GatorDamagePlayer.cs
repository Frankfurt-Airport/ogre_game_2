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
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if (playerStats != null && anim.GetBool("IsAttacking"))
            {
                playerStats.TakeDamage(damage);
            }
        }
    }
}
