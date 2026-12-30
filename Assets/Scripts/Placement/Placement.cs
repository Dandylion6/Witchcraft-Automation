using System;
using UnityEngine;

public enum Direction
{
    North,
    East,
    South,
    West
}

public class Placement
{
    public event Action Changed;
    public event Action<Structure> PickedUp;
    public event Action<Tile> Placed;
    
    public IPlacementMode Mode { get; private set; }
    public Vector2Int? Position { get;  private set; }
    public Direction Facing { get;  private set; }

    public bool IsPlacing => Mode != null;

    private Floor Floor { get; }
    private StructureStock Stock { get; }
    
    public Placement(Floor floor, StructureStock stock)
    {
        Floor = floor;
        Stock = stock;
    }

    public bool IsBuilding(StructureDefinition definition) => IsPlacing && Mode is BuildMode && Mode.Definition == definition;
    
    public void Select(StructureDefinition selected)
    {
        if (selected == null) return;
        if (!Stock.HasStock(selected)) return;
        
        Cancel();
        Mode = new BuildMode(Stock, selected);
        Changed?.Invoke();
    }

    public bool TryPickUp()
    {
        if (Mode != null) return false;
        if (Position == null) return false;
        if (!Floor.TryGetTile(Position.Value, out Tile tile)) return false;
        if (tile.IsEmpty) return false;
        
        Structure structure = tile.Structure;
        Facing = structure.Facing;
        Mode = new EditMode(Stock, tile);
        
        PickedUp?.Invoke(structure);
        Changed?.Invoke();
        return true;
    }

    public void Cancel()
    {
        if (Mode == null) return;

        Tile restored = Mode.Cancel();
        Mode = null;

        if (restored != null)
        {
            Placed?.Invoke(restored);
        }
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

    public bool TryReturn()
    {
        if (Mode == null && !TryPickUp()) return false;
        if (Mode != null && !Mode.TryReturn()) return false;
        
        Mode = null;
        Changed?.Invoke();
        return true;
    }
    
    public bool TryPlace()
    {
        if (Mode == null) return false;
        if (Position == null) return false;
        if (!Floor.TryGetTile(Position.Value, out Tile tile))  return false;
        if (!Mode.TryPlace(tile, Facing)) return false;

        if (!Mode.CanContinue)
        {
            Mode = null;
        }
        
        Placed?.Invoke(tile);
        Changed?.Invoke();
        return true;
    }
}