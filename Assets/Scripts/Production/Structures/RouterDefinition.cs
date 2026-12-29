using UnityEngine;

[CreateAssetMenu(fileName = "New_Router_Structure", menuName = "Objects/Production/Structures/Router")]
public class RouterDefinition : StructureDefinition
{
    public override bool IsRouter => true;

    public override void Evaluate(Structure structure, ProductionContext context)
    {
        context.SplitEvenly(context.Inputs, context.Connections);
    }
}
