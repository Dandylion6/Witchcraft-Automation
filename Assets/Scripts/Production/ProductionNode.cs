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
    
    public List<ProductionFlow> Inputs { get; }
    public Dictionary<Sides, ProductionFlow> Outputs { get; private set; }
    public List<ProductionLink> Links { get; }
    
    public int UnsolvedInputs { get; set; }

    public ProductionNode(Tile tile)
    {
        Inputs = new List<ProductionFlow>();
        Outputs = new Dictionary<Sides, ProductionFlow>();
        Links = new List<ProductionLink>();
        Tile = tile;
    }

    public void SetOutputs(IReadOnlyDictionary<Sides, ProductionFlow> outputs)
    {
        Outputs = new Dictionary<Sides, ProductionFlow>(outputs);
    }
}