using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "New_Processor_Structure", menuName = "Objects/Production/Structures/Processor")]
public class ProcessorDefinition : StructureDefinition
{
    [Header("Processor")] 
    [SerializeField] private RecipeDefinition[] recipes;

    public override void Evaluate(Structure structure, ProductionContext context)
    {
        Dictionary<ItemDefinition, int> supply = ItemFlow.SumByItem(context.Inputs);
        if (!TryFindRecipe(supply, out RecipeDefinition result)) return;

        Dictionary<ItemDefinition, int> required = ItemFlow.SumByItem(result.Ingredients);

        int have = 1, need = 1; // This is 100% efficiency.
        foreach ((ItemDefinition item, int needed) in required)
        {
            bool isBottleneck = supply[item] * need < have * needed;
            if (!isBottleneck) continue;
            
            have = supply[item];
            need = needed;
        }

        List<ItemFlow> products = new();
        foreach (ItemFlow product in result.Products)
        {
            int rate = product.Rate * have / need;
            products.Add(new ItemFlow(product.Item, rate));
        }

        context.SplitEvenly(products, context.Connections);
    }

    private bool TryFindRecipe(IReadOnlyDictionary<ItemDefinition, int> supply, out RecipeDefinition result)
    {
        result = recipes.FirstOrDefault(recipe =>
            recipe.Ingredients.Length == supply.Count &&
            recipe.Ingredients.All(ingredient => supply.ContainsKey(ingredient.Item)));
        return result != null;
    }
}