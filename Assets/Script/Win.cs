using TMPro;
using UnityEngine;

public class Win : MonoBehaviour
{
    public GameObject gameOverBox;
    public TMP_Text messageText;

    public void Defeated()
    {
        messageText.text = "YOU WIN";
        gameOverBox.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;
    }
}