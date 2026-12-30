using System;

public interface IPlacementMode
{
    StructureDefinition Definition { get; }
    bool CanContinue { get; }
    
    bool TryPlace(Tile target, Direction facing);
    bool TryReturn();
    Tile Cancel();
}

public class BuildMode : IPlacementMode
{
    public StructureDefinition Definition { get; }
    public bool CanContinue => Stock.HasStock(Definition);
    
    private StructureStock Stock { get; }

    public BuildMode(StructureStock stock, StructureDefinition selected)
    {
        Stock = stock;
        Definition = selected;
    }

    public bool TryPlace(Tile target, Direction facing)
    {
        return target.IsEmpty && Stock.TryTake(Definition) && target.TryPlaceStructure(Definition.Create(facing));
    }

    public bool TryReturn() => false;
    public Tile Cancel() => null;
}

public class EditMode : IPlacementMode
{
    public Structure Structure { get; }
    public StructureDefinition Definition => Structure.Definition;
    public bool CanContinue => false;
    
    private Tile Origin { get; }
    private StructureStock Stock { get; }

    public EditMode(StructureStock stock, Tile origin)
    {
        Stock = stock;
        Structure = origin.Structure;
        Origin = origin;
        Origin.RemoveStructure();
    }
    
    public bool TryPlace(Tile target, Direction facing)
    {
        return target.IsEmpty && target.TryPlaceStructure(Structure);
    }

    public bool TryReturn() => Stock.Return(Definition);

    public Tile Cancel()
    {
        Origin.TryPlaceStructure(Structure);
        return Origin;
    }
}