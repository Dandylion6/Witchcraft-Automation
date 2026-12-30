using UnityEngine;

public class StructureMotion : MonoBehaviour
{
    private const float DespawnDuration = 0.14f;
    private const float DespawnSwell = 1.6f;
    
    private const float PositionTolerance = 0.001f;
    private const float SpeedTolerance = 0.01f;
    private const float AngleTolerance = 0.05f;
    private const float AngularSpeedTolerance = 0.5f;
    private const float ScaleTolerance = 0.001f;
    private const float ScaleSpeedTolerance = 0.01f;
    
    private static readonly Vector3 PopShape = new(-0.5f, 0.5f, -0.5f);

    private StructureMotionDefinition definition;
    private Vector3 baseScale;
    
    private Vector3 position, targetPosition, moveVelocity;
    private float yaw, targetYaw, yawVelocity;
    private Vector3 squash, squashVelocity;
    
    private bool awaitingDespawn;
    private float despawnTime = 0.0f;
    private Vector3 despawnStartScale;
    
    private static bool IsNearZero(Vector3 value, float tolerance)
    {
        return value.sqrMagnitude < tolerance * tolerance;
    }

    public void Initialize(StructureMotionDefinition newDefinition, float startYaw, float startPop)
    {
        definition = newDefinition;
        baseScale = transform.localScale;
        yaw = startYaw;
        targetYaw = startYaw;
        squash = PopShape * startPop;
    }

    public void SnapTo(Vector3 worldPosition)
    {
        position = worldPosition;
        targetPosition = worldPosition;
        moveVelocity = Vector3.zero;
        enabled = true;
        Apply();
    }

    public void MoveTo(Vector3 worldPosition)
    {
        targetPosition = worldPosition;
        enabled = true;
    }

    public bool RotateTo(float newYaw)
    {
        if (Mathf.Approximately(newYaw, targetYaw)) return false;
        
        targetYaw = newYaw;
        enabled = true;
        return true;
    }

    public void Pop(float strength)
    {
        squashVelocity += PopShape * strength;
        enabled = true;
    }

    public void Despawn()
    {
        if (awaitingDespawn) return;

        if (!gameObject.activeInHierarchy)
        {
            Destroy(gameObject);
            return;
        }
        
        awaitingDespawn = true;
        despawnStartScale = transform.localScale;
        enabled = true;
    }
    
    private bool IsSettled()
    {
        if (!IsNearZero(targetPosition - position, PositionTolerance)) return false;
        if (!IsNearZero(moveVelocity, SpeedTolerance)) return false;
        if (Mathf.Abs(Mathf.DeltaAngle(targetYaw, yaw)) >= AngleTolerance) return false;
        if (Mathf.Abs(yawVelocity) >= AngularSpeedTolerance) return false;
        return IsNearZero(squash, ScaleTolerance) && IsNearZero(squashVelocity, ScaleSpeedTolerance);
    }

    private void UpdateDespawn()
    {
        despawnTime += Time.deltaTime;
        float time = Mathf.Clamp01(despawnTime / DespawnDuration);

        float ease = time * time * ((DespawnSwell + 1.0f) * time - DespawnSwell);
        transform.localScale = despawnStartScale * (1.0f - ease);

        if (time >= 1.0f)
        {
            Destroy(gameObject);
        }
    }
    
    private void Update()
    {
        if (awaitingDespawn)
        {
            UpdateDespawn();
            return;
        }
        
        const float maxDeltaTime = 1.0f / 30.0f;
        float deltaTime = Mathf.Min(Time.deltaTime, maxDeltaTime);
        float decay = Mathf.Exp(-definition.Damping * deltaTime);
        float pull = definition.Stiffness * deltaTime;

        moveVelocity = (moveVelocity + (targetPosition - position) * pull) * decay;
        position += moveVelocity * deltaTime;
        
        yawVelocity = (yawVelocity + Mathf.DeltaAngle(yaw, targetYaw) * pull) * decay;
        yaw += yawVelocity * deltaTime;
        
        squashVelocity = (squashVelocity + (MovementStretch() - squash) * pull) * decay;
        squash += squashVelocity * deltaTime;
        
        if (IsSettled()) Settle();
        Apply();
    }
    
    private Vector3 MovementStretch()
    {
        Vector3 localVelocity = Quaternion.Euler(0.0f, -yaw, 0.0f) * moveVelocity;
        
        float x = Mathf.Clamp(Mathf.Abs(localVelocity.x) * definition.MoveStretch, -definition.MaxStretch, definition.MaxStretch);
        float z = Mathf.Clamp(Mathf.Abs(localVelocity.z) * definition.MoveStretch, -definition.MaxStretch, definition.MaxStretch);
        
        return new Vector3(x - z * 0.5f, -(x + z) * 0.5f, z - x * 0.5f);
    }

    private void Settle()
    {
        if (awaitingDespawn)
        {
            Destroy(gameObject);
        }
        
        position = targetPosition;
        yaw = targetYaw;
        moveVelocity = Vector3.zero;
        squash = Vector3.zero;
        squashVelocity = Vector3.zero;
        yawVelocity = 0.0f;
        enabled = false;
    }

    private void Apply()
    {
        float tiltX = Mathf.Clamp(moveVelocity.z * definition.TiltStrength, -definition.MaxTilt, definition.MaxTilt);
        float tiltZ = Mathf.Clamp(-moveVelocity.x * definition.TiltStrength, -definition.MaxTilt, definition.MaxTilt);
        
        Quaternion rotation = Quaternion.Euler(tiltX, 0.0f, tiltZ) * Quaternion.Euler(0.0f, yaw, 0.0f);
        transform.SetPositionAndRotation(position, rotation);

        Vector3 scale = Vector3.one + squash;
        scale = new Vector3
        {
            x = Mathf.Max(definition.MinScale, scale.x), 
            y = Mathf.Max(definition.MinScale, scale.y), 
            z = Mathf.Max(definition.MinScale, scale.z)
        };
        transform.localScale = Vector3.Scale(baseScale, scale);
    }
}
