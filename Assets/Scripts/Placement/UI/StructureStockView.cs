using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class StructureStockView : MonoBehaviour
{
    [SerializeField] private LevelSession session;
    [SerializeField] private StockSelectButton selectButtonPrefab;

    private readonly Dictionary<StructureDefinition, StockSelectButton> selectButtons = new();

    public void Select(StructureDefinition structure)
    {
        PlacementState placement = session.Placement;
        if (placement.Selected == structure) placement.Cancel();
        else placement.Select(structure);
    }
    
    private void OnEnable()
    {
        StructureStock stock = session.StructureStock;
        stock.StructureAdded += OnStructureAdded;
        stock.StructureRemoved += OnStructureRemoved;
        stock.StructureReturned += OnValueChanged;
        stock.StructureTaken += OnValueChanged;
        
        foreach (KeyValuePair<StructureDefinition, int> pair in stock.Amounts)
        {
            OnStructureAdded(pair.Key, pair.Value);
        }
    }

    private void OnDisable()
    {
        StructureStock stock = session.StructureStock;
        stock.StructureAdded -= OnStructureAdded;
        stock.StructureRemoved -= OnStructureRemoved;
        stock.StructureReturned -= OnValueChanged;
        stock.StructureTaken -= OnValueChanged;

        foreach (StockSelectButton button in selectButtons.Values.Where(button => button != null))
        {
            Destroy(button.gameObject);
        }
        selectButtons.Clear();
    }
    
    private void OnStructureAdded(StructureDefinition structure, int amount)
    {
        if (selectButtons.ContainsKey(structure)) return;
        
        StockSelectButton selectButton = Instantiate(selectButtonPrefab, transform);
        selectButton.Initialize(this, structure, amount);
        selectButtons.Add(structure, selectButton);
    }

    private void OnStructureRemoved(StructureDefinition structure, int amount)
    {
        if (!selectButtons.Remove(structure, out StockSelectButton selectButton)) return;
        Destroy(selectButton.gameObject);
    }

    private void OnValueChanged(StructureDefinition structure, int amount)
    {
        if (!selectButtons.TryGetValue(structure, out StockSelectButton button)) return;
        button.SetAmount(amount);
    }
}
