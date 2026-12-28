using System;
using System.Collections.Generic;
using UnityEngine;

public class StructureSpawner : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    [SerializeField] private PlacementPreview preview;
    
    [Header("Landing")]
    [SerializeField] private float landSquashKick = 3.0f;
    
    private readonly Dictionary<Vector2Int, GameObject> structures = new();

    private void OnEnable()
    {
        session.Placement.Placed += Spawn;
    }

    private void OnDisable()
    {
        session.Placement.Placed -= Spawn;
    }

    private void Spawn(Tile tile)
    {
        if (tile.IsEmpty) return;
        Despawn(tile.Position);
        
        Vector3 position = TileSpace.TileToWorld(tile.Position);
        Quaternion rotation = TileSpace.ToRotation(tile.Structure.Facing);

        GameObject structureObject;
        if (preview != null && preview.TryRelease(tile.Structure.Definition, out StructureMotion motion))
        {
            motion.MoveTo(position);
            motion.RotateTo(rotation.eulerAngles.y);
            motion.Pop(-landSquashKick);
            structureObject = motion.gameObject;
        }
        else
        {
            structureObject = Instantiate(tile.Structure.Definition.Prefab, position, rotation, transform);
        }
        
        structures.Add(tile.Position, structureObject);
    }

    private void Despawn(Vector2Int tilePosition)
    {
        if (!structures.Remove(tilePosition, out GameObject oldStructure)) return;
        Destroy(oldStructure);
    }
}
