using UnityEngine;

/// <summary>
/// Script untuk projectile peluru meriam
/// Attach ke prefab cannonball
/// </summary>
public class Cannonball : MonoBehaviour
{
    public float damage = 25f;
    public float lifetime = 5f;
    public GameObject explosionEffect;
    
    private void Start()
    {
        // Auto-destroy setelah lifetime
        Destroy(gameObject, lifetime);
    }
    
    private void OnCollisionEnter(Collision collision)
    {
        // Check jika mengenai musuh
        if (collision.gameObject.CompareTag("Enemy"))
        {
            EnemyShip enemy = collision.gameObject.GetComponent<EnemyShip>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }
        // Check jika mengenai player (dari musuh)
        else if (collision.gameObject.CompareTag("Player"))
        {
            ShipController player = collision.gameObject.GetComponent<ShipController>();
            if (player != null)
            {
                player.TakeDamage(damage);
            }
        }
        
        // Spawn explosion effect
        if (explosionEffect != null)
        {
            Instantiate(explosionEffect, transform.position, Quaternion.identity);
        }
        
        // Destroy cannonball
        Destroy(gameObject);
    }
}