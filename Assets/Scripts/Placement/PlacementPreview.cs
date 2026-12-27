using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlacementPreview : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    
    [Header("Spring")]
    [SerializeField] private float stiffness = 300.0f;
    [SerializeField] private float damping = 18.0f;

    [Header("Juice")] 
    [SerializeField] private float hoverHeight = 0.25f;
    [SerializeField] private float tiltStrength = 2.0f;
    [SerializeField] private float maxTilt = 15.0f;
    [SerializeField] private float rotateSquashKick = 3.0f;
    [SerializeField] private float spawnSquash = -0.3f;
    [SerializeField] private float moveStretch = 0.03f;
    [SerializeField] private float maxStretch = 0.3f;
    [SerializeField] [Min(0.01f)] private float minScale = 0.1f;

    private static readonly Vector3 PopShape = new(-0.5f, 0.5f, -0.5f);
    
    private GameObject preview;
    private StructureDefinition previewDefinition;
    private Vector3 baseScale;

    private Vector3 position, targetPosition, moveVelocity;
    private float yaw, targetYaw, yawVelocity;
    private Vector3 squash, squashVelocity;

    private void OnEnable()
    {
        session.Placement.Changed += OnPlacementChanged;
        session.Placement.Placed += OnPlaced;
        OnPlacementChanged();
    }

    private void OnDisable()
    {
        session.Placement.Changed -= OnPlacementChanged;
        session.Placement.Placed -= OnPlaced;
        Despawn();
    }

    private void OnPlaced(Tile tile) => Despawn();
    
    private void OnPlacementChanged()
    {
        PlacementState placement = session.Placement;
        
        if (placement.Selected != previewDefinition)
        {
            Despawn();
            if (placement.IsPlacing) Spawn(placement.Selected);
        }
        
        if (preview == null) return;

        float newYaw = TileSpace.ToRotation(placement.Facing).eulerAngles.y;
        if (!Mathf.Approximately(newYaw, targetYaw))
        {
            targetYaw = newYaw;
            squashVelocity += PopShape * rotateSquashKick;
        }

        if (placement.Position is not { } tilePosition)
        {
            preview.SetActive(false);
            return;
        }

        bool alreadyOccupied = session.Floor.TryGetTile(tilePosition, out Tile tile) && !tile.IsEmpty;
        float height = alreadyOccupied ? tile.Structure.Definition.Height : 0.0f;
        targetPosition = TileSpace.TileToWorld(tilePosition, height + hoverHeight);
        
        if (preview.activeSelf) return;
        
        position = targetPosition;
        moveVelocity = Vector3.zero;
        preview.SetActive(true);
        Apply();
    }

    private void Spawn(StructureDefinition definition)
    {
        previewDefinition = definition;
        preview = Instantiate(definition.Prefab, transform);
        baseScale = preview.transform.localScale;
        preview.SetActive(false);
        
        yaw = TileSpace.ToRotation(session.Placement.Facing).eulerAngles.y;
        yawVelocity = 0.0f;
        squashVelocity = Vector3.zero;
        squash = PopShape * spawnSquash;
    }

    private void Despawn()
    {
        if (preview != null) Destroy(preview);
        preview = null;
        previewDefinition = null;
    }

    private void Update()
    {
        if (preview == null) return;
        if (!preview.activeSelf) return;

        const float maxDeltaTime = 1.0f / 30.0f;
        float deltaTime = Mathf.Min(Time.deltaTime, maxDeltaTime);
        float decay = Mathf.Exp(-damping * deltaTime);
        float pull = stiffness * deltaTime;

        moveVelocity = (moveVelocity + (targetPosition - position) * pull) * decay;
        position += moveVelocity * deltaTime;
        
        yawVelocity = (yawVelocity + Mathf.DeltaAngle(yaw, targetYaw) * pull) * decay;
        yaw += yawVelocity * deltaTime;
        
        squashVelocity = (squashVelocity + (MovementStretch() - squash) * pull) * decay;
        squash += squashVelocity * deltaTime;
        
        Apply();
    }

    private Vector3 MovementStretch()
    {
        Vector3 localVelocity = Quaternion.Euler(0.0f, -yaw, 0.0f) * moveVelocity;
        
        float x = Mathf.Clamp(Mathf.Abs(localVelocity.x) * moveStretch, -maxStretch, maxStretch);
        float z = Mathf.Clamp(Mathf.Abs(localVelocity.z) * moveStretch, -maxStretch, maxStretch);
        
        return new Vector3(x - z * 0.5f, -(x + z) * 0.5f, z - x * 0.5f);
    }

    private void Apply()
    {
        float tiltX = Mathf.Clamp(moveVelocity.z * tiltStrength, -maxTilt, maxTilt);
        float tiltZ = Mathf.Clamp(-moveVelocity.x * tiltStrength, -maxTilt, maxTilt);
        
        Quaternion rotation = Quaternion.Euler(tiltX, 0.0f, tiltZ) * Quaternion.Euler(0.0f, yaw, 0.0f);
        preview.transform.SetPositionAndRotation(position, rotation);

        Vector3 scale = Vector3.one + squash;
        scale = new Vector3(Mathf.Max(minScale, scale.x), Mathf.Max(minScale, scale.y), Mathf.Max(minScale, scale.z));
        preview.transform.localScale = Vector3.Scale(baseScale, scale);
    }
}
