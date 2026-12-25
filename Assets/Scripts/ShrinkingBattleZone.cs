using UnityEngine;

public class ShrinkingBattleZone : MonoBehaviour
{
    public Transform zoneVisual;
    public float startingRadius = 80f;
    public float finalRadius = 8f;
    public float shrinkDuration = 300f;
    public float damagePerSecondOutside = 5f;
    private float elapsed;

    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / Mathf.Max(1f, shrinkDuration));
        float radius = Mathf.Lerp(startingRadius, finalRadius, t);
        if (zoneVisual)
            zoneVisual.localScale = new Vector3(radius * 2f, 0.1f, radius * 2f);

        Health[] players = FindObjectsOfType<Health>();
        foreach (Health player in players)
        {
            Vector3 a = player.transform.position; a.y = 0;
            Vector3 b = transform.position; b.y = 0;
            if (Vector3.Distance(a, b) > radius)
                player.TakeDamage(damagePerSecondOutside * Time.deltaTime);
        }
    }
}