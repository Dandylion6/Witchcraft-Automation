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
            Despawn(tile);
        }
        
        Vector3 position = new(tile.Position.x + 0.5f, 0.0f, tile.Position.y + 0.5f);
        Quaternion rotation = Quaternion.Euler(0.0f, (int)tile.Structure.Facing * 90.0f, 0.0f);
        
        GameObject structureObject = Instantiate(tile.Structure.Definition.Prefab, position, rotation, transform);
        structures.Add(tile.Position, structureObject);
    }

    private void Despawn(Tile tile)
    {
        if (tile.IsEmpty) return;
        if (!structures.TryGetValue(tile.Position, out GameObject oldStructure)) return;

        Destroy(oldStructure);
        structures.Remove(tile.Position);
    }
}
