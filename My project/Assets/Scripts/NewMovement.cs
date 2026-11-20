using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

namespace OgreGame
{
    public class NewMovement : MonoBehaviour
    {
        Transform cameraObject;
        InputHandler inputHandler;
        Vector3 moveDirection;
        PlayerStats playerStats;

        [HideInInspector]
        public Transform myTransform;
        [HideInInspector]
        public AnimatorHandler animatorHandler;

        public new Rigidbody rigidbody;
        public GameObject normalCamera;

        [SerializeField]
        private float movementSpeed = 5;
        private float baseMovementSpeed;
        [SerializeField]
        float rotationSpeed = 10;

        public bool isSprinting;

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            inputHandler = GetComponent<InputHandler>();
            animatorHandler = GetComponent<AnimatorHandler>();
            cameraObject = Camera.main.transform;
            myTransform = transform;
            animatorHandler.Initialize();
            playerStats = GetComponent<PlayerStats>();

            baseMovementSpeed = movementSpeed;
        }

        #region Movement
        Vector3 normalVector;
        Vector3 targetPosition;
        private void HandleRotation(float delta)
        {
            Vector3 targetDir = Vector3.zero;
            float moveOverride = inputHandler.moveAmount;
            targetDir = cameraObject.forward * inputHandler.vertical;
            targetDir += cameraObject.right * inputHandler.horizontal;

            targetDir.Normalize();
            targetDir.y = 0;

            if(targetDir == Vector3.zero)
            {
                targetDir = myTransform.forward;
            }
            float rs = rotationSpeed;

            Quaternion tr = Quaternion.LookRotation(targetDir);
            Quaternion targetRotation = Quaternion.Slerp(myTransform.rotation, tr, rs * delta);

            myTransform.rotation = targetRotation;
        }

        public void HandleMovement(float delta)
        {
            moveDirection = cameraObject.forward * inputHandler.vertical;
            moveDirection += cameraObject.right * inputHandler.horizontal;
            moveDirection.Normalize();
            moveDirection.y = 0;

            float speed = movementSpeed;
            moveDirection *= speed;

            Vector3 projectedVelocity = Vector3.ProjectOnPlane(moveDirection, normalVector);
            projectedVelocity.y -= 2;
            rigidbody.linearVelocity = projectedVelocity;

            animatorHandler.UpdateAnimatorValues(inputHandler.moveAmount, 0, isSprinting);

            if (animatorHandler.canRotate)
            {
                HandleRotation(delta);
            }
        }

        public void HandleRollingAndSprinting(float delta)
        {
            if (animatorHandler.anim.GetBool("IsInteracting")){
                return;
            }
            if (inputHandler.rollFlag && playerStats.currentStamina > 0)
            {
                playerStats.TakeStaminaDamage(10);
                moveDirection = cameraObject.forward * inputHandler.vertical;
                moveDirection += cameraObject.right * inputHandler.horizontal;

                if(inputHandler.moveAmount > 0)
                {
                    animatorHandler.PlayTargetAnimation("Standing Dive Forward",true);
                    moveDirection.y = 0;

                    Quaternion rollRotation = Quaternion.LookRotation(moveDirection);
                    myTransform.rotation = rollRotation;
                }
                else
                {
                    return;
                }
            }
        }

        /*
        public void HandleSprinting(float delta)
        {
            if (animatorHandler.anim.GetBool("IsInteracting"))
            {
                return;
            }
            if(inputHandler.sprintFlag && playerStats.currentStamina > 0)
            {
                StartCoroutine(Sprint());
                inputHandler.sprintFlag = false;
            }
            else
            {
                StopAllCoroutines();
                movementSpeed = baseMovementSpeed;
            }
        }
        */

        public void HandleSprinting(float delta)
        {
            if (animatorHandler.anim.GetBool("IsInteracting"))
            {
                return;
            }
            if(isSprinting && playerStats.currentStamina > 0)
            {

            }
        }

        public void ClickAttackTest(float delta)
        {
            if (animatorHandler.anim.GetBool("IsInteracting"))
            {
                return;
            }
            if (inputHandler.clickTestFlag && playerStats.currentStamina > 0)
            {
                playerStats.TakeStaminaDamage(15);
                animatorHandler.PlayTargetAnimation("Sword And Shield Slash",true);
                moveDirection.y = 0;
            }
        }
        #endregion

        public void Update()
        {
            float delta = Time.deltaTime;
            inputHandler.TickInput(delta);

            HandleMovement(delta);
            HandleRollingAndSprinting(delta);
            ClickAttackTest(delta);
            // HandleSprinting(delta);

            isSprinting = Input.GetKey(KeyCode.Space);
        }

        /*
        IEnumerator Sprint()
        {
            movementSpeed = 3 * baseMovementSpeed;
            yield return new WaitForSeconds(1/60);
            playerStats.TakeStaminaDamage(playerStats.maxStamina/(7*60));
        }
        */
    }
}
