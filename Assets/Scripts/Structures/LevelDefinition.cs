using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Level", menuName = "Objects/Level")]
public class LevelDefinition : ScriptableObject
{
    [Header("Level")]
    [SerializeField] private List<StartingStock> levelStock;

    public Dictionary<StructureDefinition, int> CreateStock()
    {
        Dictionary<StructureDefinition, int> structures = new();
        foreach (StartingStock stock in levelStock)
        {
            structures.TryAdd(stock.Structure, stock.Amount);
        }
        
        return structures;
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