using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int health = 100;
    public int lives = 3;
    public bool useCustomSpawn = false;
    public Vector3 customSpawn = Vector3.zero;

    [Header("UI")]
    public TMP_Text livesText;       // Canvas > Lives
    public Slider healthBar;         // Canvas > HealthBar
    public GameObject gameOverUI;    // Canvas > GameOver

    CharacterController cc;
    Vector3 spawnPoint;

    void Start()
    {
        Time.timeScale = 1f;
        cc = GetComponent<CharacterController>();
        spawnPoint = useCustomSpawn ? customSpawn : transform.position;
        health = maxHealth;

        if (healthBar != null) healthBar.maxValue = maxHealth;
        if (gameOverUI != null) gameOverUI.SetActive(false);
        UpdateUI();
    }

    public void TakeDamage(int amount)
    {
        health = Mathf.Max(0, health - amount);
        UpdateUI();
        if (health <= 0) LoseLife();
    }

    void LoseLife()
    {
        lives--;

        if (lives <= 0)
        {
            lives = 0;
            UpdateUI();
            if (gameOverUI != null) gameOverUI.SetActive(true);
            Time.timeScale = 0f;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        health = maxHealth;
        Respawn();
        UpdateUI();
    }

    void Respawn()
    {
        if (cc != null) cc.enabled = false;
        transform.position = spawnPoint;
        if (cc != null) cc.enabled = true;
    }

    void UpdateUI()
    {
        if (livesText != null) livesText.text = "Lives: " + lives;
        if (healthBar != null) healthBar.value = health;
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}