using System;

[Flags]
public enum Sides
{
    None = 0,
    Front = 1,
    Right = 2,
    Back = 4,
    Left = 8,
}

public class Structure
{
    public StructureDefinition Definition { get; }
    public Direction Facing { get; }

    public Structure(StructureDefinition definition, Direction facing)
    {
        Definition = definition;
        Facing = facing;
    }
}
