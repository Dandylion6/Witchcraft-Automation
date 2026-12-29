using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New_Level", menuName = "Objects/Level")]
public class LevelDefinition : ScriptableObject
{
    [Header("Level")]
    [SerializeField] private List<StartingStock> levelStock;
    [SerializeField] private ItemFlow[] requirements;

    public Dictionary<StructureDefinition, int> CreateStock()
    {
        Dictionary<StructureDefinition, int> structures = new();
        foreach (StartingStock stock in levelStock)
        {
            structures.TryAdd(stock.Structure, stock.Amount);
        }
        
        return structures;
    }

    public bool IsRequirementMet(IReadOnlyDictionary<ItemDefinition, int> delivered)
    {
        if (delivered.Count != requirements.Length) return false;

        foreach (ItemFlow requirement in requirements)
        {
            if (!delivered.TryGetValue(requirement.Item, out int rate)) return false;
            if (rate < requirement.Rate) return false;
        }
        return true;
    }
}

[System.Serializable]
public class StartingStock
{
    [SerializeField] private StructureDefinition structure;
    [SerializeField] [Min(0)] private int amount;
    
    public StructureDefinition Structure => structure;
    public int Amount => amount;
}