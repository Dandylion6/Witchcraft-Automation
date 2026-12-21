using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    
    [Header("Zoom")]
    [SerializeField] private float minimumFOV = 30.0f;
    [SerializeField] private float maximumFOV = 60.0f;
    [SerializeField] [Range(0.0f, 1.0f)] private float zoomIncrements = 0.1f;
    [SerializeField] private float zoomTime = 0.2f;

    private float targetZoom;
    private float currentZoom;
    private float zoomVelocity;
    
    public void OnZoomInput(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        
        float input = context.ReadValue<float>();
        if (!Mathf.Approximately(input, 0.0f))
        {
            targetZoom = Mathf.Clamp01(targetZoom + Mathf.Sign(input) * zoomIncrements);
        }
    }

    private void Update()
    {
        currentZoom = Mathf.SmoothDamp(currentZoom, targetZoom, ref zoomVelocity, zoomTime);
        
        float wide = Mathf.Tan(maximumFOV * 0.5f * Mathf.Deg2Rad);
        float tele = Mathf.Tan(minimumFOV * 0.5f * Mathf.Deg2Rad);
        float halfTan = wide * Mathf.Pow(tele / wide, currentZoom);
        targetCamera.fieldOfView = 2.0f *  Mathf.Atan(halfTan) * Mathf.Rad2Deg;
    }
}
