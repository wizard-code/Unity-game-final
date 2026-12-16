using UnityEngine;

// Add a NavMesh Obstacle (Carve ticked) to the vase in the Inspector
public class Vase : MonoBehaviour
{
    public GameObject key;   // the key inside

    void Awake() { if (key != null) key.SetActive(false); }

    public void Break()
    {
        if (key != null)
        {
            key.transform.SetParent(null);   // detach so it survives the vase
            key.SetActive(true);
        }
        Destroy(gameObject);
    }
}
