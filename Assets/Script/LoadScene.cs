using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class LoadScene : MonoBehaviour
{
    public string sceneName, requiredItem = "Key";
    public GameObject dialogBox;
    public TMP_Text dialogText;

    void Awake() { dialogBox.SetActive(false); }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (other.GetComponent<Inventory>().RemoveItem(requiredItem))   // true only if you had the key
            SceneManager.LoadScene(sceneName);
        else
        {
            dialogText.text = "Pet: You need a key to enter the next floor. I think there is a key inside a vase?";
            dialogBox.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other) { dialogBox.SetActive(false); }
}
