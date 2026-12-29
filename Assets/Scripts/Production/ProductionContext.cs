using System.Collections.Generic;

public class ProductionContext
{
    public IReadOnlyList<ProductionFlow> Inputs { get; }
    public Sides Connections { get; }
    public Dictionary<Sides, ProductionFlow> Outputs { get; }

    public ProductionContext(IReadOnlyList<ProductionFlow> inputs, Sides connections)
    {
        Outputs = new Dictionary<Sides, ProductionFlow>();
        Inputs = inputs;
        Connections = connections;
    }
}