using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[DisallowMultipleComponent]
public sealed class MetroPlayerController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField, Min(0f)] private float walkSpeed = 3.5f;
    [SerializeField, Min(0f)] private float jumpHeight = 0.9f;
    [SerializeField, Min(0f)] private float mouseSensitivity = 0.12f;
    [SerializeField, Range(0f, 89f)] private float lookLimit = 85f;

    private const float Gravity = 24f;
    private const float JumpBufferTime = 0.15f;
    private const float GroundGraceTime = 0.1f;

    private CharacterController controller;
    private float pitch;
    private float verticalSpeed;
    private float jumpRequestedUntil = float.NegativeInfinity;
    private float groundedUntil = float.NegativeInfinity;
    private bool ownsCursor;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (playerCamera == null)
            playerCamera = GetComponentInChildren<Camera>();
    }

    private void OnEnable()
    {
        CaptureCursor();
    }

    private void OnDisable()
    {
        ReleaseCursor();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        if (!hasFocus)
            ReleaseCursor();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            ReleaseCursor();
        else if (Cursor.lockState != CursorLockMode.Locked
                 && mouse != null && mouse.leftButton.wasPressedThisFrame)
            CaptureCursor();

        bool captured = ownsCursor && Cursor.lockState == CursorLockMode.Locked;
        if (captured && mouse != null)
            Look(mouse.delta.ReadValue());

        Vector2 input = captured && keyboard != null ? ReadMovement(keyboard) : Vector2.zero;
        Vector3 movement = (transform.right * input.x + transform.forward * input.y) * walkSpeed;

        float now = Time.time;
        if (!captured)
            jumpRequestedUntil = float.NegativeInfinity;
        else if (keyboard != null && keyboard.spaceKey.wasPressedThisFrame)
            jumpRequestedUntil = now + JumpBufferTime;

        bool grounded = controller.isGrounded && verticalSpeed <= 0f;
        if (grounded)
            groundedUntil = now + GroundGraceTime;

        if (jumpHeight > 0f && now <= jumpRequestedUntil && now <= groundedUntil)
        {
            verticalSpeed = Mathf.Sqrt(2f * Gravity * jumpHeight);
            jumpRequestedUntil = float.NegativeInfinity;
            groundedUntil = float.NegativeInfinity;
        }
        else
        {
            // Keep contact with descending steps and apply gravity while airborne.
            verticalSpeed = grounded ? -3f : Mathf.Max(verticalSpeed - Gravity * Time.deltaTime, -25f);
        }

        movement.y = verticalSpeed;
        CollisionFlags collisions = controller.Move(movement * Time.deltaTime);
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }

    private static Vector2 ReadMovement(Keyboard keys)
    {
        float horizontal = (keys.dKey.isPressed ? 1f : 0f) - (keys.aKey.isPressed ? 1f : 0f);
        float forward = (keys.wKey.isPressed ? 1f : 0f) - (keys.sKey.isPressed ? 1f : 0f);
        return Vector2.ClampMagnitude(new Vector2(horizontal, forward), 1f);
    }

    private void Look(Vector2 mouseDelta)
    {
        transform.Rotate(0f, mouseDelta.x * mouseSensitivity, 0f);
        pitch = Mathf.Clamp(pitch - mouseDelta.y * mouseSensitivity, -lookLimit, lookLimit);
        if (playerCamera != null)
            playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    private void CaptureCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        ownsCursor = true;
    }

    private void ReleaseCursor()
    {
        if (!ownsCursor)
            return;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        ownsCursor = false;
    }
}
