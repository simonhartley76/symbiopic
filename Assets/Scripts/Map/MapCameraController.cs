using UnityEngine;
using UnityEngine.Tilemaps;

/// <summary>
/// Controls camera movement and zoom for the explore map
/// </summary>
public class MapCameraController : MonoBehaviour
{
    [Header("Camera Settings")]
    [SerializeField] private Camera mapCamera;
    [SerializeField] private float panSpeed = 20f;
    [SerializeField] private float zoomSpeed = 5f;
    [SerializeField] private float minZoom = 4f; // Increased minimum zoom
    [SerializeField] private float maxZoom = 12f; // Reduced maximum zoom
    
    [Header("Boundaries")]
    [SerializeField] private float minX = -20f; // Wider boundaries
    [SerializeField] private float maxX = 20f;
    [SerializeField] private float minY = -15f; // Adjusted for bottom panel
    [SerializeField] private float maxY = 15f;
    
    [Header("Input Settings")]
    [SerializeField] private bool enableMousePan = true;
    [SerializeField] private bool enableKeyboardPan = true;
    [SerializeField] private bool enableScrollZoom = true;
    [SerializeField] private KeyCode panUpKey = KeyCode.W;
    [SerializeField] private KeyCode panDownKey = KeyCode.S;
    [SerializeField] private KeyCode panLeftKey = KeyCode.A;
    [SerializeField] private KeyCode panRightKey = KeyCode.D;
    
    private Vector3 lastMousePosition;
    private bool isPanning = false;
    
    private void Start()
    {
        if (mapCamera == null)
        {
            mapCamera = Camera.main;
        }
    }
    
    private void Update()
    {
        HandleKeyboardInput();
        HandleMouseInput();
        HandleScrollZoom();
        ClampCameraPosition();
    }
    
    private void HandleKeyboardInput()
    {
        if (!enableKeyboardPan) return;
        
        Vector3 movement = Vector3.zero;
        
        if (Input.GetKey(panUpKey))
            movement.y += panSpeed * Time.deltaTime;
        if (Input.GetKey(panDownKey))
            movement.y -= panSpeed * Time.deltaTime;
        if (Input.GetKey(panRightKey))
            movement.x += panSpeed * Time.deltaTime;
        if (Input.GetKey(panLeftKey))
            movement.x -= panSpeed * Time.deltaTime;
            
        if (movement != Vector3.zero)
        {
            mapCamera.transform.Translate(movement, Space.World);
        }
    }
    
    private void HandleMouseInput()
    {
        if (!enableMousePan) return;
        
        // Start panning with middle mouse button or right mouse button
        if (Input.GetMouseButtonDown(1) || Input.GetMouseButtonDown(2))
        {
            isPanning = true;
            lastMousePosition = Input.mousePosition;
        }
        
        // Stop panning
        if (Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
        {
            isPanning = false;
        }
        
        // Handle panning
        if (isPanning)
        {
            Vector3 delta = Input.mousePosition - lastMousePosition;
            Vector3 movement = new Vector3(-delta.x, -delta.y, 0) * panSpeed * Time.deltaTime;
            mapCamera.transform.Translate(movement, Space.World);
            lastMousePosition = Input.mousePosition;
        }
    }
    
    private void HandleScrollZoom()
    {
        if (!enableScrollZoom) return;
        
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll != 0)
        {
            float newSize = mapCamera.orthographicSize - scroll * zoomSpeed;
            mapCamera.orthographicSize = Mathf.Clamp(newSize, minZoom, maxZoom);
        }
    }
    
    private void ClampCameraPosition()
    {
        Vector3 pos = mapCamera.transform.position;
        pos.x = Mathf.Clamp(pos.x, minX, maxX);
        pos.y = Mathf.Clamp(pos.y, minY, maxY);
        mapCamera.transform.position = pos;
    }
    
    /// <summary>
    /// Set camera boundaries based on map size
    /// </summary>
    public void SetBoundaries(float minX, float maxX, float minY, float maxY)
    {
        this.minX = minX;
        this.maxX = maxX;
        this.minY = minY;
        this.maxY = maxY;
    }
    
    /// <summary>
    /// Focus camera on a specific position
    /// </summary>
    public void FocusOnPosition(Vector3 position)
    {
        Vector3 newPos = new Vector3(position.x, position.y, mapCamera.transform.position.z);
        mapCamera.transform.position = newPos;
        ClampCameraPosition();
    }
    
    /// <summary>
    /// Center camera on the map
    /// </summary>
    public void CenterOnMap()
    {
        // Find the tilemap and center on it
        var tilemap = FindFirstObjectByType<Tilemap>();
        if (tilemap != null)
        {
            Bounds tilemapBounds = tilemap.localBounds;
            Vector3 mapCenter = tilemapBounds.center;
            
            // Apply grid offset if grid exists
            var grid = tilemap.GetComponentInParent<Grid>();
            if (grid != null)
            {
                mapCenter += grid.transform.position;
            }
            
            FocusOnPosition(mapCenter);
        }
        else
        {
            // Fallback to origin
            FocusOnPosition(Vector3.zero);
        }
    }
    
    /// <summary>
    /// Set zoom level
    /// </summary>
    public void SetZoom(float zoomLevel)
    {
        mapCamera.orthographicSize = Mathf.Clamp(zoomLevel, minZoom, maxZoom);
    }
} 