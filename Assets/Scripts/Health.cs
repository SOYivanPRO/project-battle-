using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public float maxHealth = 100f;
    public UnityEvent onDeath;
    public float CurrentHealth { get; private set; }
    private bool isDead;

    private void Awake() => CurrentHealth = maxHealth;

    public void TakeDamage(float amount)
    {
        if (isDead || amount <= 0f) return;
        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        if (CurrentHealth <= 0f)
        {
            isDead = true;
            onDeath?.Invoke();
            if (!CompareTag("Player"))
            {
                GameManager manager = FindObjectOfType<GameManager>();
                if (manager != null) manager.RegisterElimination();
                Destroy(gameObject, 0.15f);
            }
            else
            {
                Debug.Log("Has sido eliminado. Reinicia la partida para volver a jugar.");
            }
        }
    }

    public void Heal(float amount)
    {
        if (!isDead && amount > 0f)
            CurrentHealth = Mathf.Min(maxHealth, CurrentHealth + amount);
    }
}
