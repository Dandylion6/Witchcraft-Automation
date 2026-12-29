using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct ItemFlow
{
    [SerializeField] private ItemDefinition item;
    [SerializeField, Min(1)] private int rate;
    
    public ItemDefinition Item => item;
    public int Rate => rate;

    public ItemFlow(ItemDefinition item, int rate)
    {
        this.item = item;
        this.rate = rate;
    }

    public static Dictionary<ItemDefinition, int> SumByItem(IEnumerable<ItemFlow> flows)
    {
        Dictionary<ItemDefinition, int> totals = new();
        foreach (ItemFlow flow in flows)
        {
            totals.TryGetValue(flow.Item, out int currentRate);
            totals[flow.Item] = currentRate + flow.Rate;
        }
        return totals;
    }
}