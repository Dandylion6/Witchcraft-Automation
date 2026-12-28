using UnityEngine;

[CreateAssetMenu(fileName = "New Motion", menuName = "Objects/Structure Motion")]
public class StructureMotionDefinition : ScriptableObject
{
    [Header("Spring")]
    [SerializeField] private float stiffness = 300.0f;
    [SerializeField] private float damping = 18.0f;

    [Header("Juice")] 
    [SerializeField] private float tiltStrength = 2.0f;
    [SerializeField] private float maxTilt = 15.0f;
    [SerializeField] private float moveStretch = 0.03f;
    [SerializeField] private float maxStretch = 0.3f;
    [SerializeField] [Min(0.01f)] private float minScale = 0.1f;
    
    public float Stiffness => stiffness;
    public float Damping => damping;
    
    public float TiltStrength => tiltStrength;
    public float MaxTilt => maxTilt;
    public float MoveStretch => moveStretch;
    public float MaxStretch => maxStretch;
    public float MinScale => minScale;
}
