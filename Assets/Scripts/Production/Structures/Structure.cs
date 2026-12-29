using System;

[Flags]
public enum Sides
{
    None = 0,
    Front = 1,
    Right = 2,
    Back = 4,
    Left = 8,
    All = Front | Right | Back | Left,
}

public class Structure
{
    public StructureDefinition Definition { get; }
    public Direction Facing { get; }
    public bool IsMovable { get; private set; }

    public Structure(StructureDefinition definition, Direction facing)
    {
        Definition = definition;
        Facing = facing;
        IsMovable = true;
    }
    
    public void Freeze() => IsMovable = false;
}
