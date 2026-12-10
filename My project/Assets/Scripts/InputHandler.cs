// Written by Henry Schmidt
// Code sourced from https://youtu.be/LOC5GJ5rFFw

using UnityEngine;

namespace OgreGame
{
    public class InputHandler : MonoBehaviour
    {
        public float horizontal;
        public float vertical;
        public float moveAmount;
        public float mouseX;
        public float mouseY;

        public bool rollInput;
        public bool rollFlag;
        public bool IsInteracting;
        public float rollInputTimer;

        public bool sprintInput;
        public bool sprintFlag;

        public bool clickTestFlag;
        public bool clickInput;

        public bool healInput;
        public bool healFlag;


        PlayerControls inputActions;
        CameraHandler cameraHandler;

        Vector2 movementInput;
        Vector2 cameraInput;

        private void Start()
        {
            cameraHandler = CameraHandler.singleton;
        }

        private void FixedUpdate()
        {
            // camera follows player every frame
            float delta = Time.fixedDeltaTime;
            if(cameraHandler != null)
            {
                cameraHandler.FollowTarget(delta);
                cameraHandler.HandleCameraRotation(delta, mouseX, mouseY);
            }
        }

        public void OnEnable()
        {
            // reads inputactions
            if (inputActions == null)
            {
                inputActions = new PlayerControls();
                inputActions.PlayerMovement.Movement.performed += inputActions => movementInput = inputActions.ReadValue<Vector2>();
                inputActions.PlayerMovement.Camera.performed += i => cameraInput = i.ReadValue<Vector2>();
            }

            inputActions.Enable();
        }

        private void OnDisable()
        {
            inputActions.Disable();
        }

        public void TickInput(float delta)
        {
            MoveInput(delta);
            HandleRollInput(delta);
            HandleTestClick(delta);
            HandleHealInput(delta);
        }

        private void MoveInput(float delta)
        {
            // reads wasd/mouse inputs
            horizontal = movementInput.x;
            vertical = movementInput.y;
            moveAmount = Mathf.Clamp01(Mathf.Abs(horizontal) + Mathf.Abs(vertical));
            mouseX = cameraInput.x;
            mouseY = cameraInput.y;
        }


        /*
         * these methods check for interaction inputs:
         * space bar, left click, e
         */
        private void HandleRollInput(float delta)
        {
            rollInput = inputActions.PlayerActions.Roll.triggered;

            if (rollInput)
            {
                rollFlag = true;
            }
        }

        private void HandleTestClick(float delta)
        {
            clickInput = inputActions.PlayerActions.SimpleAttack.triggered;
            if (clickInput)
            {
                clickTestFlag = true;
            }
        }

        private void HandleHealInput(float delta)
        {
            healInput = inputActions.PlayerActions.Heal.triggered;

            if (healInput)
            {
                healFlag = true;
            }
            else
            {
                healFlag = false;
            }
        }
    }
}
