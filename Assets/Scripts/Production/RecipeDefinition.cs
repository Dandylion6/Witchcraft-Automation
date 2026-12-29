using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New_Recipe", menuName = "Objects/Production/Recipe")]
public class RecipeDefinition : ScriptableObject
{
    [Header("Recipe")]
    [SerializeField][TextArea] private string description = "A new recipe.";
    [SerializeField] private ItemFlow[] ingredients;
    [SerializeField] private ItemFlow[] products;
    
    public ItemFlow[] Ingredients => ingredients;
    public ItemFlow[] Products => products;
    
    
#if UNITY_EDITOR
    private void OnValidate()
    {
        CheckDuplicate(ingredients, "Ingredients");
        CheckDuplicate(products, "Products");
    }

    private void CheckDuplicate(ItemFlow[] flows, string label)
    {
        if (flows == null) return;
        
        HashSet<ItemDefinition> seen = new();
        for (int i = 0; i < flows.Length; i++)
        {
            ItemDefinition item = flows[i].Item;
            if (item == null)
            {
                Debug.LogWarning($"[{name}] {label}[{i}] has a null Item.", this);
                continue;
            }

            if (!seen.Add(item))
            {
                Debug.LogWarning($"[{name}] Duplicate item '{item.name}' in {label}.", this);
            }
        }
    }
#endif
}