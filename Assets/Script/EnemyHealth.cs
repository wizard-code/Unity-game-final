using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 30;
    bool dead;

    public void TakeDamage(int amount)
    {
        if (dead) return;

        health -= amount;
        if (health <= 0)
        {
            dead = true;

            PlayerHealth ph = FindFirstObjectByType<PlayerHealth>();
            if (ph != null) ph.OnEnemyKilled();

            Destroy(gameObject);
        }
    }
}