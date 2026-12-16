using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int health = 30;
    public Win win;   // drag the Win object in on the Evil Wizard only

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health > 0) return;

        GameObject.FindWithTag("Player").GetComponent<PlayerHealth>().OnEnemyKilled();
        if (win != null) win.Defeated();
        Destroy(gameObject);
    }
}
