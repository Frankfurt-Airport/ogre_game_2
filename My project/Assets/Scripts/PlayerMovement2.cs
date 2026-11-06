using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.InputSystem;
using System.Runtime.Serialization;
using System.Runtime.CompilerServices;
using System;

public class PlayerMovement2 : MonoBehaviour
{
    private Vector3 PlayerMovementInput;
    private Vector2 PlayerMouseInput;
    private float xRot;
    private Animator animator;
    private float yCord;
    private int dodgeTimer = 0;
    private float targetPosition;
    private float defaultPosition;
    public float cameraSphereRadius = 0.2f;
    public float cameraCollisionOffset = 0.2f;
    public float minimumCollisionOffset = 0.2f;
    [SerializeField] private Transform PlayerCamera;
    [SerializeField] private Rigidbody PlayerBody;
    [SerializeField] private GameObject JumpTarget;
    [SerializeField] private float Speed = 4.0f;
    [SerializeField] private float Sensitivity;
    [SerializeField] private float Jumpforce;
    [SerializeField] private float Dodgeforce = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMovementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        PlayerMouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        MovePlayer();
        MovePlayerCamera();

        bool isMoving = Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D);
        bool isSprinting = Input.GetKey(KeyCode.LeftShift);
        bool isDodging = Input.GetKey(KeyCode.Space);


        if (animator != null)
        {
            animator.SetBool("IsWalking", isMoving);
            animator.SetBool("IsSprinting", isSprinting);
            animator.SetBool("IsDodging", isDodging);
        }

    }

    private void MovePlayer()
    {
        Speed = 4.0f;
        bool isSprinting = Input.GetKey(KeyCode.LeftShift);
        if (isSprinting)
        {
            Speed = Speed * 1.5f;
        }

        Vector3 MoveVector = transform.TransformDirection(PlayerMovementInput) * Speed;

        PlayerBody.linearVelocity = new Vector3(MoveVector.x, PlayerBody.linearVelocity.y, MoveVector.z);

        dodgeTimer += 1;
        bool isDodging = Input.GetKey(KeyCode.Space);
        if (isDodging && dodgeTimer > 50)
        {
            Debug.Log(dodgeTimer);
            PlayerBody.AddForce(MoveVector * Dodgeforce, ForceMode.Impulse);
            dodgeTimer = 0;
        }

        // unused jump script
        /*
        if (Input.GetKeyDown(KeyCode.Space) && yCord == 0)
        {
            PlayerBody.AddForce(Vector3.up * Jumpforce, ForceMode.Impulse);
        }
        */

    }

    private void MovePlayerCamera()
    {
        xRot -= PlayerMouseInput.y * Sensitivity;
        xRot = Mathf.Clamp(xRot, -70f, 70f);
        transform.Rotate(0f, PlayerMouseInput.x * Sensitivity, 0f);
        PlayerCamera.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);

    }

    /*
    private void HandleCameraCollisions(float delta)
    {
        targetPosition = defaultPosition;
        RaycastHit hit;
        Vector3 direction = cameraTransform
    }
    */
}
