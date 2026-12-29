using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class LevelSession : MonoBehaviour
{
    [SerializeField] private FloorBuilder floorBuilder;
    [SerializeField] private LevelDefinition levelDefinition;

    public Floor Floor { get; private set; }
    public StructureStock StructureStock { get; private set; }
    public PlacementState Placement { get; private set; }
    
    public ProductionBlueprint Blueprint { get; private set; }
    
    private void Awake()
    {
        Floor = floorBuilder.Build();
        StructureStock = new StructureStock(levelDefinition.CreateStock());
        Placement = new PlacementState(Floor, StructureStock);
        Blueprint = ProductionSolver.Solve(Floor); // For cases where a level has pre-placed structures.
    }

    private void OnEnable()
    {
        Placement.Placed += OnPlacementChanged;
    }

    private void OnDisable()
    {
        Placement.Placed -= OnPlacementChanged;
    }

    private void OnPlacementChanged(Tile tile) => RebuildBlueprint();

    private void RebuildBlueprint()
    {
        Blueprint = ProductionSolver.Solve(Floor);
        if (!levelDefinition.IsRequirementMet(Blueprint.Delivered))
        {
            string received = "";
            foreach ((ItemDefinition item, int rate) in Blueprint.Delivered)
            {
                received += $"{item.DisplayName}({rate}), ";
            }
            Debug.Log($"Currently receiving: {received}");
            return;
        }
        if (Blueprint.SpillCount > 0) return;
        Debug.Log("Level completed!");
    }
}