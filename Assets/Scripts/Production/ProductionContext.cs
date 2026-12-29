using System.Collections.Generic;
using System.Linq;

public class ProductionContext
{
    public IReadOnlyList<ItemFlow> Inputs { get; }
    public Sides Connections { get; }
    public Dictionary<Sides, List<ItemFlow>> Outputs { get; }
    public bool HasSpill { get; private set; }

    public ProductionContext(IReadOnlyList<ItemFlow> inputs, Sides connections)
    {
        Outputs = new Dictionary<Sides, List<ItemFlow>>();
        Inputs = inputs;
        Connections = connections;
    }

    public void MarkSpill() => HasSpill = true;
    
    public void AddOutput(Sides side, ItemFlow flow)
    {
        if (!Outputs.TryGetValue(side, out List<ItemFlow> flows))
        {
            flows = new List<ItemFlow>();
            Outputs[side] = flows;
        }
        flows.Add(flow);
    }

    public void AddOutput(Sides side, IEnumerable<ItemFlow> flows)
    {
        foreach (ItemFlow flow in flows)
        {
            AddOutput(side, flow);
        }
    }

    public void SplitEvenly(ItemFlow flow, Sides outputSides)
    {
        List<Sides> targets = outputSides.Each().ToList();
        if (targets.Count == 0)
        {
            if (flow.Rate > 0) MarkSpill();
            return;
        }
        
        for (int i = 0; i < targets.Count; i++)
        {
            int share = flow.Rate / targets.Count;
            if (i < flow.Rate % targets.Count) share++;
            if (share <= 0) continue;
            AddOutput(targets[i], new ItemFlow(flow.Item, share));
        }
    }

    public void SplitEvenly(IEnumerable<ItemFlow> flows, Sides outputSides)
    {
        foreach (ItemFlow flow in flows)
        {
            SplitEvenly(flow, outputSides);
        }
    }
}