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

    private void Awake()
    {
        Floor = floorBuilder.Build();
        StructureStock = new StructureStock(levelDefinition.CreateStock());
        Placement = new PlacementState(Floor, StructureStock);

        Placement.Changed += () =>
        {
            Debug.Log($"Placing {Placement.Selected} at {Placement.Position} facing {Placement.Facing}.");
        };
    }
}