using UnityEngine;

// Enemigo sencillo de práctica: persigue al jugador y causa daño al acercarse.
[RequireComponent(typeof(Health))]
public class TrainingBot : MonoBehaviour
{
    public float moveSpeed = 2.2f;
    public float attackDistance = 1.6f;
    public float damagePerSecond = 12f;
    private Transform target;
    private Health targetHealth;

    private void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            targetHealth = player.GetComponent<Health>();
        }
    }

    private void Update()
    {
        if (target == null || targetHealth == null || targetHealth.CurrentHealth <= 0f) return;
        Vector3 direction = target.position - transform.position;
        direction.y = 0f;
        if (direction.magnitude > attackDistance)
        {
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
            if (direction.sqrMagnitude > 0.01f)
                transform.rotation = Quaternion.Slerp(transform.rotation,
                    Quaternion.LookRotation(direction), 6f * Time.deltaTime);
        }
        else
        {
            targetHealth.TakeDamage(damagePerSecond * Time.deltaTime);
        }
    }
}
