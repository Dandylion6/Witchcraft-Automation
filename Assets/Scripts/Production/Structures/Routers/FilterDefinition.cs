using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New_Filter_Structure", menuName = "Objects/Production/Structures/Routers/Filter")]
public class FilterDefinition : RouterDefinition
{
    [Header("Filter")] 
    [SerializeField] private ItemDefinition filteredItem;
    
    public override void Evaluate(Structure structure, ProductionContext context)
    {
        List<ItemFlow> matched = new();
        List<ItemFlow> rest = new();

        foreach (ItemFlow flow in context.Inputs)
        {
            if (flow.Item == filteredItem)
            {
                matched.Add(flow);
            }
            else
            {
                rest.Add(flow);
            }
        }
        
        context.AddOutput(Sides.Front, rest);
        context.AddOutput(Sides.Right, matched);
    }
}