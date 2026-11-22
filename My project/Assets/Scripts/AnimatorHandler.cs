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
            anim.applyRootMotion = IsInteracting;
            anim.SetBool("IsInteracting", IsInteracting);
            anim.CrossFade(targetAnim, 0.2f);
        }

        public void CanRotate()
        {
            canRotate = true;
        }

        public void StopRotation()
        {
            canRotate = false;
        }

        private void OnAnimatorMove()
        {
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

        public bool IsAnimationPlaying(string stateName, int layerIndex = 0)
        {
            AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(layerIndex);

            return stateInfo.IsName(stateName) && stateInfo.normalizedTime < 1.0f;
        }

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

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Update is called once per frame
        void Update()
        {

        }
    }
}
