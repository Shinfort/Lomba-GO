using UnityEngine;

/// <summary>
/// Script untuk mechanic berlabuh di pelabuhan
/// Attach ke objek pelabuhan dengan trigger collider
/// </summary>
public class PortDocking : MonoBehaviour
{
    [Header("Port Settings")]
    [SerializeField] private string portName = "Batavia";
    [SerializeField] private bool isDestination = true;
    
    [Header("Visual Feedback")]
    [SerializeField] private GameObject dockingIndicator;
    [SerializeField] private Color highlightColor = Color.green;
    
    private bool playerInRange = false;
    private Renderer portRenderer;
    private Color originalColor;
    
    void Start()
    {
        portRenderer = GetComponent<Renderer>();
        if (portRenderer != null)
        {
            originalColor = portRenderer.material.color;
        }
        
        if (dockingIndicator != null)
        {
            dockingIndicator.SetActive(false);
        }
    }
    
    void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            DockShip();
        }
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
            
            if (dockingIndicator != null)
            {
                dockingIndicator.SetActive(true);
            }
            
            if (portRenderer != null)
            {
                portRenderer.material.color = highlightColor;
            }
            
            Debug.Log($"Mendekati {portName}. Tekan E untuk berlabuh.");
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
            
            if (dockingIndicator != null)
            {
                dockingIndicator.SetActive(false);
            }
            
            if (portRenderer != null)
            {
                portRenderer.material.color = originalColor;
            }
        }
    }
    
    void DockShip()
    {
        Debug.Log($"=== Berlabuh di {portName}! ===");
        
        if (isDestination && GameManager.Instance != null)
        {
            GameManager.Instance.CompleteObjective();
        }
        
        // TODO: Trigger dialogue, trading menu, quest interface
        ShowDockingMessage();
    }
    
    void ShowDockingMessage()
    {
        Debug.Log($"Selamat Datang di Pelabuhan {portName}");
        Debug.Log("1. Berdagang");
        Debug.Log("2. Menerima Quest");
        Debug.Log("3. Repair Kapal");
        Debug.Log("Tekan E lagi untuk meninggalkan pelabuhan");
    }
}