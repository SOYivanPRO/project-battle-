using UnityEngine;

public class EnergyProjectile : MonoBehaviour
{
    public float damage = 25f;

    private void OnCollisionEnter(Collision collision)
    {
        Health health = collision.collider.GetComponentInParent<Health>();
        if (health != null) health.TakeDamage(damage);
        Destroy(gameObject);
    }
}