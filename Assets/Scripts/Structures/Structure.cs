using UnityEngine;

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
