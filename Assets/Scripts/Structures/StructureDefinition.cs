using UnityEngine;

[CreateAssetMenu(fileName = "New_Structure", menuName = "Objects/Structures/Structure")]
public class StructureDefinition : ScriptableObject
{
    [Header("Display Info")]
    [SerializeField] private string displayName = "New Structure";
    [SerializeField] [TextArea] private string description = "A new structure.";
    
    public string DisplayName => displayName;
    public string Description => description;
}
