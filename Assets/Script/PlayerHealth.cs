using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int health = 100;
    public int lives = 3;
    public int level = 1;
    public int kills = 0;
    public int killsPerLevel = 3;
    public int hpPerLevel = 10;

    public TMP_Text livesText;
    public Slider healthBar;
    public GameObject gameOverUI;
    public GameObject dialogBox;
    public TMP_Text dialogText;

    // saved between scenes
    static bool hasSave;
    static int sMax, sHealth, sLives, sLevel, sKills;

    CharacterController cc;
    Vector3 spawn;

    void Start()
    {
        Time.timeScale = 1f;
        cc = GetComponent<CharacterController>();
        spawn = transform.position;

        if (hasSave) { maxHealth = sMax; health = sHealth; lives = sLives; level = sLevel; kills = sKills; }
        else health = maxHealth;

        if (gameOverUI != null) gameOverUI.SetActive(false);
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        if (health <= 0) LoseLife();
        UpdateUI();
    }

    void LoseLife()
    {
        lives--;
        if (lives <= 0)
        {
            lives = 0;
            if (gameOverUI != null) gameOverUI.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        health = maxHealth;
        cc.enabled = false;            // needed to teleport a CharacterController
        transform.position = spawn;
        cc.enabled = true;
    }

    public void OnEnemyKilled()
    {
        kills++;
        if (kills >= killsPerLevel)
        {
            kills = 0;
            level++;
            maxHealth += hpPerLevel;
            health = maxHealth;
            ShowMessage("Level up! Level " + level);
        }
        UpdateUI();
    }

    void ShowMessage(string msg)
    {
        if (dialogBox == null) return;
        dialogText.text = msg;
        dialogBox.SetActive(true);
        CancelInvoke(nameof(HideMessage));
        Invoke(nameof(HideMessage), 3f);
    }

    void HideMessage() { dialogBox.SetActive(false); }

    void UpdateUI()
    {
        hasSave = true;
        sMax = maxHealth; sHealth = health; sLives = lives; sLevel = level; sKills = kills;

        if (livesText != null) livesText.text = "Lives: " + lives;
        if (healthBar != null) { healthBar.maxValue = maxHealth; healthBar.value = health; }
    }

    public void Restart()
    {
        hasSave = false;
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}