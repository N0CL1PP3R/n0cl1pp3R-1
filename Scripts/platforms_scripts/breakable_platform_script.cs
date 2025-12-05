using UnityEngine;

public class FragilePlatform : MonoBehaviour
{
    [Header("Paramètres de la plateforme")]
    [Tooltip("Temps avant que la plateforme disparaisse après contact")]
    public float breakDelay = 0.5f;

    [Tooltip("Temps avant que la plateforme réapparaisse")]
    public float respawnDelay = 1.5f;

    private Collider2D col;
    private SpriteRenderer sr;

    void Start()
    {
        col = GetComponent<Collider2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Lance la destruction après le délai choisi
            Invoke(nameof(BreakPlatform), breakDelay);
        }
    }

    private void BreakPlatform()
    {
        // Désactive la plateforme
        col.enabled = false;
        sr.enabled = false;

        // Lance le respawn après le délai choisi
        Invoke(nameof(Respawn), respawnDelay);
    }

    private void Respawn()
    {
        // Réactive la plateforme
        col.enabled = true;
        sr.enabled = true;
    }
}
