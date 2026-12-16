using UnityEngine;
using UnityEngine.InputSystem;

public class ClickDetector : MonoBehaviour
{
    public GameObject fireballPrefab;
    public float fixedZ = 5f, fireballCastTime = 0.8f;

    Camera cam;
    float castAt = -1f;   // time the fireball spawns (-1 = not casting)

    void Awake() { cam = Camera.main; }

    void Update()
    {
        if (DialogBox.IsOpen) return;

        if (castAt < 0 && Mouse.current.leftButton.wasPressedThisFrame) castAt = Time.time + fireballCastTime;
        if (castAt < 0 || Time.time < castAt) return;

        castAt = -1f;
        Vector3 mouse = Mouse.current.position.ReadValue();
        mouse.z = fixedZ;   // fixed distance in front of the camera
        Instantiate(fireballPrefab, cam.ScreenToWorldPoint(mouse), cam.transform.rotation);
    }

    void OnDisable() { castAt = -1f; }
}
