using System.Collections.Generic;
using System.Collections.ObjectModel;
using JetBrains.Annotations;
using UnityEngine;

public class ProductionBlueprint : ReadOnlyDictionary<Vector2Int, ProductionNode>
{
    public bool IsSolved { get; }
    
    public ProductionBlueprint(IDictionary<Vector2Int, ProductionNode> nodes, bool isSolved) : base(nodes)
    {
        IsSolved = isSolved;
    }
}
