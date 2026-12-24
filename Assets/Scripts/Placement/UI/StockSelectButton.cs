using System;
using TMPro;
using UnityEngine;

public class StockSelectButton : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    
    public StructureStockView View { get; private set; }
    public StructureDefinition Structure { get; private set; }

    public void Initialize(StructureStockView view, StructureDefinition structure, int amount)
    {
        View = view;
        Structure = structure;
        SetAmount(amount);
    }
    
    public void SetAmount(int amount)
    {
        nameText.text = $"{Structure.DisplayName} ({amount})";
    }

    public void OnButtonPressed() => View.Select(Structure);
}
