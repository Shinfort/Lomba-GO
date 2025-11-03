using UnityEngine;

/// <summary>
/// Controller untuk kapal dagang pemain - inspired by Battleship Surface Thunder
/// Kontrol: Arrow Keys untuk movement, WASD untuk shooting
/// </summary>
public class ShipController : MonoBehaviour
{
    [Header("Ship Movement")]
    [SerializeField] private float moveSpeed = 10f;
    [SerializeField] private float rotationSpeed = 50f;
    [SerializeField] private float acceleration = 5f;
    [SerializeField] private float deceleration = 3f;
    
    [Header("Ship Stats")]
    [SerializeField] private float maxHealth = 100f;
    private float currentHealth;
    
    [Header("Water Physics")]
    [SerializeField] private float bobHeight = 0.5f;
    [SerializeField] private float bobSpeed = 1f;
    [SerializeField] private float tiltAngle = 5f;
    
    private Rigidbody rb;
    private float currentSpeed = 0f;
    private Vector3 startPosition;
    private float bobTimer = 0f;
    
    // Input variables
    private float moveInput;
    private float turnInput;
    
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            rb = gameObject.AddComponent<Rigidbody>();
        }
        
        // Configure rigidbody untuk kapal
        rb.mass = 100f;
        rb.drag = 2f;
        rb.angularDrag = 5f;
        rb.useGravity = false;
        rb.constraints = RigidbodyConstraints.FreezePositionY | 
                         RigidbodyConstraints.FreezeRotationX | 
                         RigidbodyConstraints.FreezeRotationZ;
        
        currentHealth = maxHealth;
        startPosition = transform.position;
    }
    
    void Update()
    {
        // Input handling (Arrow keys)
        moveInput = Input.GetAxis("Vertical");
        turnInput = Input.GetAxis("Horizontal");
        
        // Bob effect untuk membuat kapal bergoyang di air
        BobEffect();
    }
    
    void FixedUpdate()
    {
        MoveShip();
        RotateShip();
    }
    
    void MoveShip()
    {
        // Accelerate atau decelerate based on input
        if (moveInput != 0)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, moveSpeed * moveInput, 
                                     acceleration * Time.fixedDeltaTime);
        }
        else
        {
            currentSpeed = Mathf.Lerp(currentSpeed, 0f, 
                                     deceleration * Time.fixedDeltaTime);
        }
        
        // Apply movement
        Vector3 movement = transform.forward * currentSpeed;
        rb.velocity = new Vector3(movement.x, rb.velocity.y, movement.z);
    }
    
    void RotateShip()
    {
        if (turnInput != 0 && Mathf.Abs(currentSpeed) > 0.1f)
        {
            float rotation = turnInput * rotationSpeed * Time.fixedDeltaTime;
            
            // Slow rotation speed saat kapal bergerak lambat (lebih realistis)
            rotation *= Mathf.Abs(currentSpeed) / moveSpeed;
            
            Quaternion turnRotation = Quaternion.Euler(0f, rotation, 0f);
            rb.MoveRotation(rb.rotation * turnRotation);
            
            // Tambahkan tilt saat berbelok
            float tilt = -turnInput * tiltAngle * (currentSpeed / moveSpeed);
            transform.localRotation = Quaternion.Euler(0, transform.localEulerAngles.y, tilt);
        }
        else
        {
            // Kembalikan tilt ke normal
            Vector3 currentRotation = transform.localEulerAngles;
            currentRotation.z = Mathf.Lerp(currentRotation.z, 0f, Time.fixedDeltaTime * 5f);
            transform.localEulerAngles = currentRotation;
        }
    }
    
    void BobEffect()
    {
        // Simulasi bobbing di air
        bobTimer += Time.deltaTime * bobSpeed;
        float newY = startPosition.y + Mathf.Sin(bobTimer) * bobHeight;
        
        Vector3 pos = transform.position;
        pos.y = newY;
        transform.position = pos;
    }
    
    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        Debug.Log($"Ship took {damage} damage! Health: {currentHealth}/{maxHealth}");
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }
    
    void Die()
    {
        Debug.Log("Ship Destroyed!");
        // TODO: Add death animation, particle effects
        Destroy(gameObject, 2f);
    }
    
    public float GetCurrentHealth()
    {
        return currentHealth;
    }
    
    public float GetMaxHealth()
    {
        return maxHealth;
    }
}