using System.Collections.Generic;

public class CreationStream
{
    public IReadOnlyList<Flow> Inputs { get; }
    public Sides Neighbors { get; }
    public IDictionary<Sides, Flow> Outputs { get; }

    public CreationStream(IReadOnlyList<Flow> inputs, Sides neighbors)
    {
        Outputs = new Dictionary<Sides, Flow>();
        Inputs = inputs;
        Neighbors = neighbors;
    }
}