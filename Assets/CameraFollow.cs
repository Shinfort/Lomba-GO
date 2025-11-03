using UnityEngine;

/// <summary>
/// Camera controller yang mengikuti kapal player
/// Smooth follow dengan zoom control
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;
    
    [Header("Camera Settings")]
    [SerializeField] private Vector3 offset = new Vector3(0, 15, -20);
    [SerializeField] private float smoothSpeed = 5f;
    [SerializeField] private float rotationDamping = 3f;
    
    [Header("Zoom")]
    [SerializeField] private float minZoom = 10f;
    [SerializeField] private float maxZoom = 30f;
    [SerializeField] private float zoomSpeed = 5f;
    
    private float currentZoom;
    
    void Start()
    {
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
            }
        }
        
        currentZoom = offset.magnitude;
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        // Handle zoom dengan mouse scroll
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        currentZoom -= scrollInput * zoomSpeed;
        currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
        
        // Calculate desired position
        Vector3 normalizedOffset = offset.normalized;
        Vector3 desiredPosition = target.position + normalizedOffset * currentZoom;
        
        // Smooth follow
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, 
                                               smoothSpeed * Time.deltaTime);
        transform.position = smoothedPosition;
        
        // Look at target dengan smooth rotation
        Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, 
                                             rotationDamping * Time.deltaTime);
    }
}