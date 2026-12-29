using UnityEngine;

[CreateAssetMenu(fileName = "New_Source_Structure", menuName = "Objects/Production/Structures/Source")]
public class SourceDefinition : StructureDefinition
{
    [Header("Source")] 
    [SerializeField] private ItemFlow output;

    public override void Evaluate(Structure structure, ProductionContext context)
    {
        context.SplitEvenly(output, context.Connections);
    }
}