using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public Transform cam;
    public float speed = 5f;
    public float lookSpeed = 0.1f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;
    public float dashSpeed = 20f;
    public float dashTime = 0.15f;
    public float dashCooldown = 1f;
    CharacterController cc;
    float yVel;
    float pitch;
    float dashTimer;
    float nextDash;
    Vector3 dashDir;

    void Start()
    {
        cc = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (DialogBox.IsOpen) return;
        // Look
        Vector2 look = Mouse.current.delta.ReadValue() * lookSpeed;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);
        cam.localRotation = Quaternion.Euler(pitch, 0, 0);

        // WASD
        var kb = Keyboard.current;
        Vector2 input = Vector2.zero;
        if (kb.wKey.isPressed) input.y += 1;
        if (kb.sKey.isPressed) input.y -= 1;
        if (kb.dKey.isPressed) input.x += 1;
        if (kb.aKey.isPressed) input.x -= 1;

        Vector3 move = transform.right * input.x + transform.forward * input.y;

        // Gravity + jump
        if (cc.isGrounded && yVel < 0) yVel = -2f;
        if (cc.isGrounded && kb.spaceKey.wasPressedThisFrame)
            yVel = Mathf.Sqrt(jumpHeight * -2f * gravity);
        yVel += gravity * Time.deltaTime;

        // Dash (Left Shift)
        if (kb.leftShiftKey.wasPressedThisFrame && Time.time >= nextDash)
        {
            dashDir = move.sqrMagnitude > 0.01f ? move.normalized : transform.forward;
            dashTimer = dashTime;
            nextDash = Time.time + dashCooldown;
        }

        Vector3 horizontal = move * speed;
        if (dashTimer > 0)
        {
            horizontal = dashDir * dashSpeed;
            dashTimer -= Time.deltaTime;
        }

        cc.Move((horizontal + Vector3.up * yVel) * Time.deltaTime);
    }
}