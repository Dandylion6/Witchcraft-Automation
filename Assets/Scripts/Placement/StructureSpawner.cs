using System;
using System.Collections.Generic;
using UnityEngine;

public class StructureSpawner : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    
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
        if (structures.ContainsKey(tile.Position))
        {
            Despawn(tile.Position);
        }
        
        Vector3 position = TileSpace.TileToWorld(tile.Position);
        Quaternion rotation = TileSpace.ToRotation(tile.Structure.Facing);
        
        GameObject structureObject = Instantiate(tile.Structure.Definition.Prefab, position, rotation, transform);
        structures.Add(tile.Position, structureObject);
    }

    private void Despawn(Vector2Int tilePosition)
    {
        if (!structures.Remove(tilePosition, out GameObject oldStructure)) return;
        Destroy(oldStructure);
    }
}
