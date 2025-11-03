using UnityEngine;

/// <summary>
/// AI untuk kapal musuh (VOC ships, pirates)
/// Detect player, chase, dan attack
/// </summary>
public class EnemyShip : MonoBehaviour
{
    [Header("Enemy Stats")]
    [SerializeField] private float maxHealth = 50f;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float attackRange = 10f;
    
    [Header("Weapon")]
    [SerializeField] private GameObject cannonballPrefab;
    [SerializeField] private Transform cannonPosition;
    [SerializeField] private float fireRate = 2f;
    [SerializeField] private float cannonballSpeed = 15f;
    [SerializeField] private float cannonballDamage = 15f;
    
    private float currentHealth;
    private Transform player;
    private Rigidbody rb;
    private float nextFireTime = 0f;
    
    void Start()
    {
        currentHealth = maxHealth;
        rb = GetComponent<Rigidbody>();
        
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
            rb.useGravity = false;
            rb.constraints = RigidbodyConstraints.FreezePositionY | 
                            RigidbodyConstraints.FreezeRotationX | 
                            RigidbodyConstraints.FreezeRotationZ;
        }
        
        // Find player
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
        
        // Auto-create cannon position
        if (cannonPosition == null)
        {
            GameObject cannon = new GameObject("CannonPosition");
            cannon.transform.parent = transform;
            cannon.transform.localPosition = Vector3.forward * 1.5f;
            cannonPosition = cannon.transform;
        }
    }
    
    void Update()
    {
        if (player == null) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, player.position);
        
        if (distanceToPlayer <= detectionRange)
        {
            // Face player
            Vector3 direction = (player.position - transform.position).normalized;
            Quaternion lookRotation = Quaternion.LookRotation(new Vector3(direction.x, 0, direction.z));
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 2f);
            
            if (distanceToPlayer <= attackRange)
            {
                // Attack player
                if (Time.time >= nextFireTime)
                {
                    FireAtPlayer();
                    nextFireTime = Time.time + fireRate;
                }
            }
            else
            {
                // Move towards player
                MoveTowardsPlayer(direction);
            }
        }
    }
    
    void MoveTowardsPlayer(Vector3 direction)
    {
        Vector3 movement = new Vector3(direction.x, 0, direction.z) * moveSpeed;
        rb.velocity = new Vector3(movement.x, rb.velocity.y, movement.z);
    }
    
    void FireAtPlayer()
    {
        if (cannonballPrefab == null || cannonPosition == null || player == null) return;
        
        GameObject cannonball = Instantiate(cannonballPrefab, cannonPosition.position, Quaternion.identity);
        
        Vector3 direction = (player.position - cannonPosition.position).normalized;
        
        Rigidbody cbRb = cannonball.GetComponent<Rigidbody>();
        if (cbRb != null)
        {
            cbRb.velocity = direction * cannonballSpeed;
        }
        
        // Set damage
        Cannonball cb = cannonball.GetComponent<Cannonball>();
        if (cb != null)
        {
            cb.damage = cannonballDamage;
        }
        
        Debug.Log("Enemy fired at player!");
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"Enemy ship took {damage} damage! Health: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log("Enemy ship destroyed!");
        
        // Award score to player
        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(50);
        }
        
        // TODO: Add explosion effect, drop loot
        Destroy(gameObject);
    }
    
    // Visualize detection range di editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}