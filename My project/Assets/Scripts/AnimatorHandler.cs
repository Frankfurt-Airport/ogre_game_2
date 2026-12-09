// Written by Henry Schmidt
// Code sourced from https://www.youtube.com/watch?v=LOC5GJ5rFFw

using UnityEngine;


namespace OgreGame
{
    public class AnimatorHandler : MonoBehaviour
    {

        public Animator anim;
        public InputHandler inputHandler;
        public NewMovement newMovement;
        PlayerStats playerStats;
        int vertical;
        int horizontal;
        public bool canRotate;
        public void Initialize()
        {
            anim = GetComponent<Animator>();
            inputHandler = GetComponent<InputHandler>();
            newMovement = GetComponent<NewMovement>();
            playerStats = GetComponent<PlayerStats>();
            vertical = Animator.StringToHash("Vertical");
            horizontal = Animator.StringToHash("Horizontal");

        }

        public void UpdateAnimatorValues(float verticalMovement, float horizontalMovement, bool isSprinting)
        {
            #region Vertical
            // takes in movement values and updates the animator blend tree with those values
            float v = 0;
            if (verticalMovement > 0 && verticalMovement < 0.55f)
            {
                v = 0.5f;
            }
            else if (verticalMovement > 0.55f)
            {
                v = 1;
            }
            else if (verticalMovement < 0 && verticalMovement > -0.55f) {
                v = -0.5f;
            }
            else if (verticalMovement < -0.55f)
            {
                v = -1;
            }
            else
            {
                v = 0;
            }
            #endregion

            #region horizontal
            // takes in movement values and updates the animator blend tree with those values
            float h = 0;
            if(horizontalMovement > 0 && horizontalMovement < 0.55f)
            {
                h = 0.5f;
            }
            else if(horizontalMovement > 0.55f)
            {
                h = 1;
            }
            else if(horizontalMovement < 0 && horizontalMovement > -0.55f)
            {
                h = -0.5f;
            }
            else if(horizontalMovement < -0.55f)
            {
                h = -1;
            }
            else
            {
                h = 0;
            }
            #endregion

            if (isSprinting)
            {
                v = 2;
                h = horizontalMovement;
            }

            anim.SetFloat(horizontal, h, 0.1f, Time.deltaTime);
            anim.SetFloat(vertical, v, 0.1f, Time.deltaTime);
            

        }

        public void PlayTargetAnimation(string targetAnim, bool IsInteracting)
        {
            // queues the specified animation
            // IsInteracting = true makes it so the player cannot do other things (attacking, moving, etc.) while the animation is playing
            anim.applyRootMotion = IsInteracting;
            anim.SetBool("IsInteracting", IsInteracting);
            anim.CrossFade(targetAnim, 0.2f);
        }

        public void CanRotate()
        {
            // used to re-enable rotation after some methods disable it
            canRotate = true;
        }

        public void StopRotation()
        {
            // used to disable rotation when the player is not supposed to be able to (after death for example)
            canRotate = false;
        }

        private void OnAnimatorMove()
        {
            // 
            if(inputHandler.IsInteracting == false)
            {
                return;
            }

            float delta = Time.deltaTime;
            newMovement.rigidbody.linearDamping = 0;
            Vector3 deltaPosition = anim.deltaPosition;
            deltaPosition.y = 0;
            Vector3 velocity = deltaPosition / delta;
            newMovement.rigidbody.linearVelocity = velocity;
        }


        /*
         * these enable or disable certain animator bools
         * isInvulnerable ones are used during dodge rolls to grant immunity frames
         * 
         */
        public void EnableIsInvulnerable()
        {
            anim.SetBool("isInvulnerable", true);
        }
        public void DisableIsInvulnerable()
        {
            anim.SetBool("isInvulnerable", false);
        }

        public void EnableIsAttacking()
        {
            anim.SetBool("IsAttacking", true);
        }
        public void DisableIsAttacking()
        {
            anim.SetBool("IsAttacking", false);
        }
    }
}
