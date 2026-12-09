// Written by Henry Schmidt

using UnityEngine;

namespace OgreGame
{
    public class GatorAttackingAnimator : MonoBehaviour
    {

        private Animator animator;

        // enables/disables animator bools
        public void EnableIsAttacking()
        {
            animator.SetBool("IsAttacking", true);
        }

        public void DisableIsAttacking()
        {
            animator.SetBool("IsAttacking", false);
        }


        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            animator = GetComponent<Animator>();
        }

    }
}
