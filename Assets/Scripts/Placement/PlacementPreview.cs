using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlacementPreview : MonoBehaviour
{
    [SerializeField] private LevelSession session;

    [Header("Preview")] 
    [SerializeField] private float hoverHeight = 0.25f;
    [SerializeField] private float rotateSquashKick = 12.0f;
    [SerializeField] private float spawnSquash = -0.8f;
    
    private StructureMotion preview;
    private StructureDefinition previewDefinition;

    public bool TryRelease(StructureDefinition definition, out StructureMotion released)
    {
        released = null;
        if (preview == null) return false;
        if (previewDefinition != definition) return false;
        
        released = preview;
        preview = null;
        previewDefinition = null;
        return true;
    }
    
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
        if (preview.RotateTo(newYaw)) preview.Pop(rotateSquashKick);

        if (placement.Position is not { } tilePosition)
        {
            preview.gameObject.SetActive(false);
            return;
        }

        bool alreadyOccupied = session.Floor.TryGetTile(tilePosition, out Tile tile) && !tile.IsEmpty;
        float height = alreadyOccupied ? tile.Structure.Definition.Height : 0.0f;
        Vector3 target = TileSpace.TileToWorld(tilePosition, height + hoverHeight);

        if (preview.gameObject.activeSelf)
        {
            preview.MoveTo(target);
            return;
        }
        
        preview.gameObject.SetActive(true);
        preview.SnapTo(target);
    }

    private void Spawn(StructureDefinition definition)
    {
        previewDefinition = definition;
        GameObject instance = Instantiate(definition.Prefab, transform);
        
        preview = instance.AddComponent<StructureMotion>();
        float startYaw = TileSpace.ToRotation(session.Placement.Facing).eulerAngles.y;
        preview.Initialize(definition.MotionDefinition, startYaw, spawnSquash);
        
        instance.SetActive(false);
        OnPlacementChanged();
    }

    private void Despawn()
    {
        if (preview != null) Destroy(preview.gameObject);
        preview = null;
        previewDefinition = null;
    }
    
    private void OnDrawGizmos()
    {
        if (!Application.isPlaying) return;
        if (!session.Placement.IsPlacing) return;
        if (preview == null) return;

        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(preview.transform.position + preview.transform.forward, 0.2f);
    }
}
