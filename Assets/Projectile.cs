using UnityEngine;

public class Projectile : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        // Destroy the projectile upon collision
        Destroy(gameObject);
    }

    // Optional: Destroy after a timeout to clean up stray projectiles
    private void Start()
    {
        Destroy(gameObject, 5f); // Destroy after 5 seconds if no collision
    }
}
