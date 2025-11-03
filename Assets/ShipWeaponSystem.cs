using UnityEngine;

/// <summary>
/// Sistem senjata untuk kapal - 4 directional shooting seperti Battleship Surface Thunder
/// W = Forward, S = Backward, A = Left, D = Right
/// </summary>
public class ShipWeaponSystem : MonoBehaviour
{
    [Header("Weapon Settings")]
    [SerializeField] private GameObject cannonballPrefab;
    [SerializeField] private float fireRate = 0.5f;
    [SerializeField] private float cannonballSpeed = 20f;
    [SerializeField] private float cannonballDamage = 25f;
    
    [Header("Cannon Positions")]
    [SerializeField] private Transform frontCannon;
    [SerializeField] private Transform backCannon;
    [SerializeField] private Transform leftCannon;
    [SerializeField] private Transform rightCannon;
    
    [Header("Effects")]
    [SerializeField] private GameObject muzzleFlashPrefab;
    [SerializeField] private AudioClip fireSound;
    
    private float nextFireTime = 0f;
    private AudioSource audioSource;
    
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
        
        // Auto-create cannon positions jika belum di-set
        if (frontCannon == null) CreateCannonPosition("FrontCannon", Vector3.forward * 2f);
        if (backCannon == null) CreateCannonPosition("BackCannon", Vector3.back * 2f);
        if (leftCannon == null) CreateCannonPosition("LeftCannon", Vector3.left * 2f);
        if (rightCannon == null) CreateCannonPosition("RightCannon", Vector3.right * 2f);
    }
    
    void Update()
    {
        HandleWeaponInput();
    }
    
    void HandleWeaponInput()
    {
        if (Time.time < nextFireTime) return;
        
        // W - Fire Forward
        if (Input.GetKey(KeyCode.W))
        {
            FireCannon(frontCannon, Vector3.forward);
        }
        // S - Fire Backward
        else if (Input.GetKey(KeyCode.S))
        {
            FireCannon(backCannon, Vector3.back);
        }
        // A - Fire Left
        else if (Input.GetKey(KeyCode.A))
        {
            FireCannon(leftCannon, Vector3.left);
        }
        // D - Fire Right
        else if (Input.GetKey(KeyCode.D))
        {
            FireCannon(rightCannon, Vector3.right);
        }
    }
    
    void FireCannon(Transform cannonPosition, Vector3 direction)
    {
        if (cannonballPrefab == null)
        {
            Debug.LogWarning("Cannonball prefab not assigned!");
            return;
        }
        
        nextFireTime = Time.time + fireRate;
        
        // Instantiate cannonball
        Vector3 spawnPos = cannonPosition.position;
        GameObject cannonball = Instantiate(cannonballPrefab, spawnPos, Quaternion.identity);
        
        // Set velocity dalam world space direction
        Rigidbody rb = cannonball.GetComponent<Rigidbody>();
        if (rb != null)
        {
            Vector3 worldDirection = transform.TransformDirection(direction);
            rb.velocity = worldDirection * cannonballSpeed;
        }
        
        // Set damage
        Cannonball cannonballScript = cannonball.GetComponent<Cannonball>();
        if (cannonballScript != null)
        {
            cannonballScript.damage = cannonballDamage;
        }
        
        // Muzzle flash effect
        if (muzzleFlashPrefab != null)
        {
            GameObject flash = Instantiate(muzzleFlashPrefab, spawnPos, Quaternion.identity);
            Destroy(flash, 0.5f);
        }
        
        // Play sound
        if (fireSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(fireSound);
        }
        
        Debug.Log($"Fired cannon in direction: {direction}");
    }
    
    void CreateCannonPosition(string name, Vector3 localPosition)
    {
        GameObject cannonObj = new GameObject(name);
        cannonObj.transform.parent = transform;
        cannonObj.transform.localPosition = localPosition;
        
        switch (name)
        {
            case "FrontCannon": frontCannon = cannonObj.transform; break;
            case "BackCannon": backCannon = cannonObj.transform; break;
            case "LeftCannon": leftCannon = cannonObj.transform; break;
            case "RightCannon": rightCannon = cannonObj.transform; break;
        }
    }
}