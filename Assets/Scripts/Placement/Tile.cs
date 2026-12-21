using UnityEngine;

// TODO: Add different types of tiles.
public enum TileType
{
    Plain,
}

public class Tile
{
    public Vector2Int Position { get; }
    public TileType Type { get; private set; }
    public IStructure Structure { get; private set; }
    
    public bool IsEmpty => Structure == null;

    public Tile(Vector2Int position, TileType type = TileType.Plain)
    {
        Position = position;
        Type = type;
    }

    public void ChangeType(TileType type) => Type = type;

    public bool TryPlaceStructure(IStructure structure)
    {
        if (!IsEmpty) return false;
        Structure = structure;
        return true;
    }

    public IStructure RemoveStructure()
    {
        IStructure oldStructure = Structure;
        Structure = null;
        return oldStructure;
    }
}