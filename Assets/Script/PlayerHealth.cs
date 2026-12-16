using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    // static = carried over to the next floor (scene)
    public static int maxHealth = 100, health = 100, lives = 3, level = 1, kills = 0;
    public int killsPerLevel = 3, hpPerLevel = 10;

    public TMP_Text livesText, dialogText;
    public Slider healthBar;
    public GameObject gameOverUI, dialogBox;

    Rigidbody rb;
    Vector3 spawn;
    float hideAt;

    void Awake() { rb = GetComponent<Rigidbody>(); }

    void Start()
    {
        Time.timeScale = 1f;
        spawn = transform.position;
        gameOverUI.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (hideAt > 0 && Time.time >= hideAt) { dialogBox.SetActive(false); hideAt = 0; }
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health <= 0) LoseLife();
        UpdateUI();
    }

    void LoseLife()
    {
        lives--;
        if (lives <= 0)
        {
            gameOverUI.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }
        health = maxHealth;
        rb.linearVelocity = Vector3.zero;   // stop momentum, then respawn
        transform.position = spawn;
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
            dialogText.text = "Level up! Level " + level;
            dialogBox.SetActive(true);
            hideAt = Time.time + 3f;
        }
        UpdateUI();
    }

    void UpdateUI()
    {
        livesText.text = "Lives: " + lives;
        healthBar.maxValue = maxHealth;
        healthBar.value = health;
    }

    public void Restart()
    {
        maxHealth = 100; health = 100; lives = 3; level = 1; kills = 0;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}