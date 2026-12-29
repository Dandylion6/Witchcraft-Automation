using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class ProductionSolver
{
    public static ProductionBlueprint Solve(Floor floor)
    {
        Dictionary<Vector2Int, ProductionNode> nodes = CreateNodes(floor);
        foreach (ProductionNode node in nodes.Values)
        {
            ConnectOutputs(node, nodes);
        }
        
        bool isSolved = EvaluateInOrder(nodes.Values);
        if (!isSolved) return new ProductionBlueprint(nodes, null);
        
        IEnumerable<ItemFlow> arrivals = nodes.Values
            .Where(node => node.Structure.Definition is DeliveryDefinition)
            .SelectMany(node => node.Inputs)
            .Where(flow => flow.Rate > 0);

        return new ProductionBlueprint(nodes, ItemFlow.SumByItem(arrivals));
    }

    private static Dictionary<Vector2Int, ProductionNode> CreateNodes(Floor floor)
    {
        return floor.Tiles.Values.Where(tile => !tile.IsEmpty)
            .ToDictionary(tile => tile.Position, tile => new ProductionNode(tile));
    }

    private static void ConnectOutputs(ProductionNode from, Dictionary<Vector2Int, ProductionNode> nodes)
    {
        Structure structure = from.Structure;
        foreach (Sides side in structure.Definition.OutputSides.Each())
        {
            Sides worldSide = side.Rotate(structure.Facing);
            Vector2Int targetTile = structure.Definition.GetTargetTile(structure, from.Tile.Position, worldSide);
            
            if (!nodes.TryGetValue(targetTile, out ProductionNode to)) continue;
            
            if (!CanSupply(from.Structure, to.Structure)) continue;
            if (!AcceptsInput(to.Structure, worldSide)) continue;
            
            from.Links.Add(new ProductionLink(side, to));
            to.UnsolvedInputs++;
        }
    }

    private static bool EvaluateInOrder(IReadOnlyCollection<ProductionNode> nodes)
    {
        Queue<ProductionNode> toVisit = new();
        foreach (ProductionNode node in nodes)
        {
            bool isSource = node.UnsolvedInputs == 0;
            if (isSource)
            {
                toVisit.Enqueue(node);
            }
        }

        int solvedNodes = 0;
        while (toVisit.TryDequeue(out ProductionNode node))
        {
            Evaluate(node);
            solvedNodes++;

            foreach (ProductionLink link in node.Links)
            {
                if (node.Outputs.TryGetValue(link.Side, out List<ItemFlow> flows))
                {
                    foreach (ItemFlow flow in flows)
                    {
                        link.Connection.Inputs.Add(flow);
                    }
                }

                link.Connection.UnsolvedInputs--;
                if (link.Connection.UnsolvedInputs == 0)
                {
                    toVisit.Enqueue(link.Connection);
                }
            }
        }
        
        return solvedNodes == nodes.Count;
    }

    private static void Evaluate(ProductionNode node)
    {
        Sides connections = node.Links.Aggregate(Sides.None, (current, link) => current | link.Side);
        ProductionContext context = new(node.Inputs, connections);
        
        node.Structure.Definition.Evaluate(node.Structure, context);
        
        node.SetOutputs(context.Outputs);
        node.HasSpill = context.HasSpill;
    }

    private static bool CanSupply(Structure from, Structure to) => from.Definition.IsRouter || to.Definition.IsRouter;

    private static bool AcceptsInput(Structure target, Sides outputSide)
    {
        Sides entrySide = outputSide.Rotate(Direction.South);
        Sides targetInputSides = target.Definition.InputSides.Rotate(target.Facing);
        return targetInputSides.Has(entrySide);
    }
}