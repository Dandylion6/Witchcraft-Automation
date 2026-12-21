using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class MovementController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float panSpeed = 4.0f;
    [SerializeField] private float heightSpeed = 3.0f;
    [SerializeField] private float accelerationTime = 0.1f;
    [SerializeField] private float decelerationTime = 0.5f;

    [Header("Boundary")] 
    [SerializeField] private Vector2 moveZoneSize = Vector2.one * 6.0f;
    [SerializeField] private Vector2 heightRange = new(1.0f, 6.0f);
    
    [Header("Debug")]
    [SerializeField] private bool showBoundaries = true;
    
    public bool IsMoving => input.sqrMagnitude > float.Epsilon;
    
    private CharacterController controller;
    
    private Vector3 input = Vector3.zero;
    private Vector3 currentVelocity = Vector3.zero;
    private Vector3 velocity = Vector3.zero;

    public void OnMovementInput(InputAction.CallbackContext context) => input = context.ReadValue<Vector3>();
    
    private void Start() => controller = GetComponent<CharacterController>();
    private void Update() => UpdateMovement();

    private void UpdateMovement()
    {
        var targetVelocity = new Vector3
        {
            x = input.x * panSpeed,
            y = input.y * heightSpeed,
            z = input.z * panSpeed
        };
        
        float smoothTime = IsMoving ? accelerationTime : decelerationTime;
        currentVelocity = Vector3.SmoothDamp(currentVelocity, targetVelocity, ref velocity, smoothTime);
        
        controller.Move(currentVelocity * Time.deltaTime);
        transform.position = new Vector3
        {
            x = Mathf.Clamp(transform.position.x, -moveZoneSize.x * 0.5f, moveZoneSize.x * 0.5f),
            y = Mathf.Clamp(transform.position.y, heightRange.x, heightRange.y),
            z = Mathf.Clamp(transform.position.z, -moveZoneSize.y * 0.5f, moveZoneSize.y * 0.5f),
        };
    }

    private void OnDrawGizmos()
    {
        if (showBoundaries) DrawBoundaries();
    }

    private void DrawBoundaries()
    {
        Gizmos.color = Color.white;
        float heightCenter = (heightRange.x + heightRange.y) * 0.5f;
        float heightSize = Mathf.Abs(heightRange.y - heightRange.x);
        
        Vector3 center = new(0.0f, heightCenter, 0.0f);
        Vector3 size = new(moveZoneSize.x, heightSize, moveZoneSize.y);
        Gizmos.DrawWireCube(center,size);
    }
}
