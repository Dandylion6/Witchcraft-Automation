using System.Collections.Generic;
using UnityEngine;

public class LevelSession : MonoBehaviour
{
    [SerializeField] private FloorBuilder floorBuilder;
    
    public Floor Floor { get; private set; }
    
    private List<IStructure> structures = new();

    private void Start()
    {
        Floor = floorBuilder.Build();
    }
}
