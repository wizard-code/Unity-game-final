using UnityEngine;
using UnityEngine.InputSystem;

// Put a NavMesh Obstacle (Carve ticked) on the ice wall prefab in the Inspector
public class IceWall : MonoBehaviour
{
    public GameObject iceWallPrefab;
    public LayerMask groundMask;
    public float range = 30f, lifetime = 5f, spawnHeight = 2f, castTime = 1f;

    Camera cam;
    float castAt = -1f;   // time the wall appears (-1 = not casting)

    void Awake() { cam = Camera.main; }

    void Update()
    {
        if (DialogBox.IsOpen) return;

        if (castAt < 0 && Mouse.current.leftButton.wasPressedThisFrame) castAt = Time.time + castTime;
        if (castAt < 0 || Time.time < castAt) return;

        castAt = -1f;
        Ray ray = cam.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!Physics.Raycast(ray, out RaycastHit hit, range, groundMask)) return;

        GameObject wall = Instantiate(iceWallPrefab, hit.point + Vector3.up * spawnHeight,
                                      Quaternion.Euler(0, cam.transform.eulerAngles.y, 0));
        Destroy(wall, lifetime);
    }

    void OnDisable() { castAt = -1f; }
}
