using System.Collections.Generic;
using UnityEngine;

public class FloorBuilder : MonoBehaviour
{
    [SerializeField] private Vector2Int floorSize;
    [SerializeField] private bool showFloor = true;
    
    public Floor Build()
    {
        Floor floor = new();

        for (int y = 0; y < floorSize.y; ++y)
        {
            for (int x = 0; x < floorSize.x; ++x)
            {
                Vector2Int position = new Vector2Int(x, y) - floorSize / 2;
                floor.AddTile(new Tile(position));
            }
        }
        
        return floor;
    }

    private void OnDrawGizmos()
    {
        if (!showFloor) return;
        
        Gizmos.color = Color.yellow;
        Floor floor = Build();
        foreach (KeyValuePair<Vector2Int, Tile> tile in floor.Tiles)
        {
            Vector3 size = new(0.9f, 0.0f, 0.9f);
            Vector3 center = new(tile.Key.x + 0.5f, 0.0f, tile.Key.y + 0.5f);
            Gizmos.DrawWireCube(center, size);
        }
    }
}