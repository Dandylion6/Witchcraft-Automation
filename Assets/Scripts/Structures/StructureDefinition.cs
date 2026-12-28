using UnityEngine;

[CreateAssetMenu(fileName = "New_Structure", menuName = "Objects/Structures/Structure")]
public class StructureDefinition : ScriptableObject
{
    [Header("Display Info")]
    [SerializeField] private string displayName = "New Structure";
    [SerializeField] [TextArea] private string description = "A new structure.";
    [SerializeField] private GameObject prefab;
    [SerializeField] [Min(0.0f)] private float height = 1.0f;
    [SerializeField] private StructureMotionDefinition motionDefinition;
    
    public string DisplayName => displayName;
    public string Description => description;
    public GameObject Prefab => prefab;
    public float Height => height;
    public StructureMotionDefinition MotionDefinition => motionDefinition;

    public Structure Create(Direction facing) => new(this, facing);
}
