using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(PlayerEnergy))]
public class PlayerMovement : MonoBehaviour
{
    private CharacterController controller;
    private PlayerControls playerControls;
    private Vector2 moveInput;
    private PlayerEnergy energy;

    private bool isSprinting;

    [Header("Jump & Crouch Settings")]
    public float jumpHeight = 1.2f;
    public float gravity = -9.81f;
    public float crouchSpeed = 1.5f;
    public float crouchHeight = 1.0f;

    private float standingHeight;
    private bool isCrouching;
    private float verticalVelocity;

    [Header("Movement Settings")]
    public float walkSpeed = 3.0f;
    public float runSpeed = 6.0f;
    public float rotationSpeed = 10.0f;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        energy = GetComponent<PlayerEnergy>();
        playerControls = new PlayerControls();

        standingHeight = controller.height;

        playerControls.Player.Move.performed += ctx => moveInput = ctx.ReadValue<Vector2>();
        playerControls.Player.Move.canceled += ctx => moveInput = Vector2.zero;

        playerControls.Player.Sprint.performed += ctx => isSprinting = true;
        playerControls.Player.Sprint.canceled += ctx => isSprinting = false;

        playerControls.Player.Jump.performed += ctx => Jump();
        playerControls.Player.Crouch.performed += ctx => ToggleCrouch(true);
        playerControls.Player.Crouch.canceled += ctx => ToggleCrouch(false);
    }

    private void OnEnable() => playerControls.Player.Enable();
    private void OnDisable() => playerControls.Player.Disable();

    private void Update()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        Vector3 moveDirection = (transform.right * moveInput.x + transform.forward * moveInput.y).normalized;

        if (moveDirection.magnitude >= 0.1f)
        {
            bool canSprint = isSprinting && energy.currentEnergy > 0 && !isCrouching;

            float currentSpeed = isCrouching ? crouchSpeed : (canSprint ? runSpeed : walkSpeed);

            controller.Move(moveDirection * currentSpeed * Time.deltaTime);
        }

        if (controller.isGrounded && verticalVelocity < 0)
        {
            verticalVelocity = -2f;
        }

        verticalVelocity += gravity * Time.deltaTime;
        controller.Move(new Vector3(0, verticalVelocity, 0) * Time.deltaTime);
    }

    private void Jump()
    {
        if (controller.isGrounded && !isCrouching)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }
    }

    private void ToggleCrouch(bool isCrouched)
    {
        isCrouching = isCrouched;

        if (isCrouching)
        {
            controller.height = crouchHeight;
        }
        else
        {
            controller.height = standingHeight;
        }
    }
}