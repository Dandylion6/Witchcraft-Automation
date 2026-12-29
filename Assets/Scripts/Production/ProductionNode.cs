using System.Collections.Generic;

public readonly struct ProductionLink
{
    public Sides Side { get; }
    public ProductionNode Connection { get; }
    
    public ProductionLink(Sides side, ProductionNode connection)
    {
        Side = side;
        Connection = connection;
    }
}

public class ProductionNode
{
    public Tile Tile { get; }
    public Structure Structure => Tile.Structure;
    
    public List<ItemFlow> Inputs { get; }
    public Dictionary<Sides, List<ItemFlow>> Outputs { get; private set; }
    public List<ProductionLink> Links { get; }
    
    public bool HasSpill { get; set; }
    public int UnsolvedInputs { get; set; }

    public ProductionNode(Tile tile)
    {
        Inputs = new List<ItemFlow>();
        Outputs = new Dictionary<Sides, List<ItemFlow>>();
        Links = new List<ProductionLink>();
        Tile = tile;
    }

    public void SetOutputs(IReadOnlyDictionary<Sides, List<ItemFlow>> outputs)
    {
        Outputs = new Dictionary<Sides, List<ItemFlow>>(outputs);
    }
}