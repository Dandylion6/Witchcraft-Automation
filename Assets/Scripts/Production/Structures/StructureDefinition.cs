using UnityEngine;

public abstract class StructureDefinition : ScriptableObject
{
    [Header("Display Info")]
    [SerializeField] private string displayName = "New Structure";
    [SerializeField] [TextArea] private string description = "A new structure.";
    [SerializeField] private GameObject prefab;
    [SerializeField] [Min(0.0f)] private float height = 1.0f;
    [SerializeField] private StructureMotionDefinition motionDefinition;
    
    [Header("Properties")]
    [SerializeField] private Sides outputSides = Sides.Front;
    
    public string DisplayName => displayName;
    public string Description => description;
    public GameObject Prefab => prefab;
    public float Height => height;
    public StructureMotionDefinition MotionDefinition => motionDefinition;
    
    public Sides OutputSides => outputSides;
    public Sides InputSides => Sides.All & ~outputSides;
    
    public virtual bool IsRouter => false;
    
    public virtual Structure Create(Direction facing) => new(this, facing);

    public virtual Vector2Int GetTargetTile(Structure structure, Vector2Int origin, Sides worldSide)
    {
        return origin + worldSide.ToOffset();
    }

    public abstract void Evaluate(Structure structure, ProductionContext context);
}
