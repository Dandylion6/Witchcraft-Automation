using UnityEngine;

[CreateAssetMenu(fileName = "New_Item", menuName = "Objects/Production/Item")]
public class ItemDefinition : ScriptableObject
{
    [Header("Info")]
    [SerializeField] private string displayName = "New Item";
    [SerializeField] [TextArea] private string description = "New item description.";
    
    public string DisplayName => displayName;
    public string Description => description;
}
