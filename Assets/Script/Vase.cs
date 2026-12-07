using UnityEngine;

public class Vase : MonoBehaviour
{
    public GameObject key;   // the key inside, disabled at start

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