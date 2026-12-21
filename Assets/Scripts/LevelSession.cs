using UnityEngine;

public class LevelSession : MonoBehaviour
{
    [SerializeField] private FloorBuilder floorBuilder;
    
    public Floor Floor { get; private set; }

    private void Start()
    {
        Floor = floorBuilder.Build();
    }
}
