using UnityEngine;

public class SourceStructureDefinition : StructureDefinition
{
    [Header("Source")] 
    [SerializeField][Min(0)] private int outputRate = 1;
    [SerializeField] private ItemDefinition outputItem;

    public override void Evaluate(Structure structure, ProductionContext context)
    {
        context.SplitEvenly(new ItemFlow(outputItem, outputRate), context.Connections);
    }
}