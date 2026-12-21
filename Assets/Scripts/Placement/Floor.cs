using System.Collections.Generic;
using UnityEngine;

public class Floor
{
    public IReadOnlyDictionary<Vector2Int, Tile> Tiles => tiles;
    
    private readonly Dictionary<Vector2Int, Tile> tiles = new();

    public bool AddTile(Tile tile) => tiles.TryAdd(tile.Position, tile);
    public bool TryGetTile(Vector2Int position, out Tile tile) => tiles.TryGetValue(position, out tile);
    public bool RemoveTile(Vector2Int position) => tiles.Remove(position);
}
