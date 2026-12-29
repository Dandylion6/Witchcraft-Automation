using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public class ProductionBlueprint : ReadOnlyDictionary<Vector2Int, ProductionNode>
{
    public bool IsSolved => Delivered != null;
    public IReadOnlyDictionary<ItemDefinition, int> Delivered { get; }

    public ProductionBlueprint(IDictionary<Vector2Int, ProductionNode> nodes,
        IReadOnlyDictionary<ItemDefinition, int> delivered) : base(nodes)
    {
        Delivered = delivered;
    }
}