using System;
using System.Collections.Generic;

public class StructureStock
{
    public event Action<StructureDefinition, int> StructureAdded;
    public event Action<StructureDefinition, int> StructureRemoved;
    public event Action<StructureDefinition, int> StructureReturned;
    public event Action<StructureDefinition, int> StructureTaken;

    public IReadOnlyDictionary<StructureDefinition, int> Amounts => amounts;
    private readonly Dictionary<StructureDefinition, int> amounts;

    public StructureStock(Dictionary<StructureDefinition, int> amounts)
    {
        this.amounts = amounts;
    }

    public bool TryAddStructure(StructureDefinition structure)
    {
        if (!amounts.TryAdd(structure, 1)) return false;
        
        StructureAdded?.Invoke(structure, 1);
        return true;
    }

    public bool RemoveStructure(StructureDefinition structure)
    {
        if (!amounts.Remove(structure)) return false;
        
        StructureRemoved?.Invoke(structure, 0);
        return true;
    }

    public bool HasStock(StructureDefinition structure)
    {
        if (!amounts.TryGetValue(structure, out int amount)) return false;
        return amount > 0;
    }
    
    public bool TryTake(StructureDefinition structure)
    {
        if (!amounts.TryGetValue(structure, out int amount)) return false;
        if (amount == 0) return false;
        
        amounts[structure] = --amount; // The structure doesn't get removed from the inventory so it stays visible in UI.
        StructureTaken?.Invoke(structure, amount);
        return true;
    }

    public bool Return(StructureDefinition structure)
    {
        if (amounts.TryAdd(structure, 1))
        {
            StructureAdded?.Invoke(structure, 1);
            return true;
        }

        int amount = ++amounts[structure];
        StructureReturned?.Invoke(structure, amount);
        return true;
    }
}
