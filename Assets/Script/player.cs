using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerController : MonoBehaviour
{
    public Transform cam;
    public float speed = 5f, lookSpeed = 0.1f, jumpHeight = 1.5f;
    public float dashSpeed = 20f, dashTime = 0.15f, dashCooldown = 1f;

    Rigidbody rb;
    Vector3 move;
    float pitch, dashEnd, nextDash;
    bool jump;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.freezeRotation = true;   // we turn with transform.Rotate, physics must not tip us over
    }

    void Start() { Cursor.lockState = CursorLockMode.Locked; }

    // Input in Update
    void Update()
    {
        if (DialogBox.IsOpen) { move = Vector3.zero; return; }

        // Mouse look: yaw on the body, pitch on the camera (LateUpdate)
        Vector2 look = Mouse.current.delta.ReadValue() * lookSpeed;
        transform.Rotate(0, look.x, 0);
        pitch = Mathf.Clamp(pitch - look.y, -80f, 80f);

        // WASD, Space = jump, Left Shift = dash
        var kb = Keyboard.current;
        float x = (kb.dKey.isPressed ? 1 : 0) - (kb.aKey.isPressed ? 1 : 0);
        float z = (kb.wKey.isPressed ? 1 : 0) - (kb.sKey.isPressed ? 1 : 0);
        move = (transform.right * x + transform.forward * z).normalized;

        if (kb.spaceKey.wasPressedThisFrame && IsGrounded()) jump = true;

        if (kb.leftShiftKey.wasPressedThisFrame && Time.time >= nextDash)
        {
            dashEnd = Time.time + dashTime;
            nextDash = Time.time + dashCooldown;
        }
    }

    // Physics in FixedUpdate: set velocity to move, AddForce to jump
    void FixedUpdate()
    {
        bool dashing = Time.time < dashEnd;
        Vector3 dir = (dashing && move == Vector3.zero) ? transform.forward : move;
        Vector3 v = dir * (dashing ? dashSpeed : speed);
        rb.linearVelocity = new Vector3(v.x, rb.linearVelocity.y, v.z);   // keep y so gravity works

        if (jump)
        {
            rb.AddForce(Vector3.up * Mathf.Sqrt(-2f * Physics.gravity.y * jumpHeight), ForceMode.VelocityChange);
            jump = false;
        }
    }

    void LateUpdate() { cam.localRotation = Quaternion.Euler(pitch, 0, 0); }

    bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, 1.1f, ~0, QueryTriggerInteraction.Ignore);
    }
}