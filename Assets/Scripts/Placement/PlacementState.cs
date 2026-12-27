using System;
using UnityEngine;

public enum Direction
{
    North,
    East,
    South,
    West
}

public class PlacementState
{
    public event Action Changed;
    public event Action<Tile> Placed;
    
    public StructureDefinition Selected { get; private set;  }
    public Vector2Int? Position { get;  private set; }
    public Direction Facing { get;  private set; }

    public bool IsPlacing => Selected != null;

    private readonly Floor floor;
    private readonly StructureStock stock;
    
    public PlacementState(Floor floor, StructureStock stock)
    {
        this.floor = floor;
        this.stock = stock;
    }

    public void Select(StructureDefinition selected)
    {
        if (selected == null) return;
        if (!stock.HasStock(selected)) return;
        
        Selected = selected;
        Changed?.Invoke();
    }

    public void Cancel()
    {
        Selected = null;
        Changed?.Invoke();
    }

    public void MoveTo(Vector2Int? position)
    {
        if (Position == position) return;
        
        Position = position;
        Changed?.Invoke();
    }

    public void Rotate(bool clockwise = true)
    {
        int sign = clockwise ? 1 : 3;
        Facing = (Direction)(((int)Facing + sign) % 4);
        Changed?.Invoke();
    }

    public bool TryPlace()
    {
        if (Selected == null) return false;
        if (Position == null) return false;
        if (!floor.TryGetTile(Position.Value, out Tile tile))  return false;
        if (!tile.IsEmpty) return false;
        
        if (!stock.TryTake(Selected)) return false;

        tile.TryPlaceStructure(Selected.Create(Facing));
        if (!stock.HasStock(Selected)) Selected = null;
        
        Placed?.Invoke(tile);
        Changed?.Invoke();
        return true;
    }
}
