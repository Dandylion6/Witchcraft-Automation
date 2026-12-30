using System.Collections;
using System.Data;
using UnityEngine;

public class PlacementPreview : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    [SerializeField] private StructureView view;

    [Header("Preview")] 
    [SerializeField] private float hoverHeight = 0.25f;
    [SerializeField] private float rotateSquashKick = 12.0f;
    [SerializeField] private float spawnSquash = -0.8f;
    [SerializeField] private float landSquashKick = 3.0f;
    
    private StructureMotion preview;
    private StructureDefinition previewDefinition;
    
    private void OnEnable()
    {
        session.Placement.Changed += OnChanged;
        session.Placement.Placed += OnPlaced;
        session.Placement.PickedUp += OnPickedUp;
        OnChanged();
    }

    private void OnDisable()
    {
        session.Placement.Changed -= OnChanged;
        session.Placement.Placed -= OnPlaced;
        session.Placement.PickedUp -= OnPickedUp;
        Despawn();
    }

    private void OnPickedUp(Structure structure)
    {
        if (!view.TryTake(structure, out StructureMotion motion))
        {
            Spawn(structure.Definition);
            return;
        }
        
        preview = motion;
        previewDefinition = structure.Definition;
    }

    private void OnPlaced(Tile tile)
    {
        if (tile.IsEmpty) return;
        
        StructureDefinition definition = tile.Structure.Definition;
        Vector3 position = TileSpace.TileToWorld(tile.Position);
        float yaw = TileSpace.ToRotation(tile.Structure.Facing).eulerAngles.y;
        
        StructureMotion motion;
        if (preview != null && previewDefinition == definition)
        {
            motion = preview;
            preview = null;
            previewDefinition = null;
            
            motion.gameObject.SetActive(true);
            motion.MoveTo(position);
            motion.RotateTo(yaw);
            motion.Pop(-landSquashKick);
        }
        else
        {
            motion = view.Create(definition, yaw, spawnSquash);
            motion.SnapTo(position);
        }
        
        view.Put(tile.Structure, motion);
    }
    
    private void OnChanged()
    {
        Placement placement = session.Placement;
        if (placement.Mode?.Definition != previewDefinition)
        {
            Despawn();
            if (placement.IsPlacing)
            {
                Spawn(placement.Mode?.Definition);
            }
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
        
        float startYaw = TileSpace.ToRotation(session.Placement.Facing).eulerAngles.y;
        preview = view.Create(definition, startYaw, spawnSquash);
        
        preview.gameObject.SetActive(false);
        OnChanged();
    }

    private void Despawn()
    {
        if (preview != null) preview.Despawn();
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
