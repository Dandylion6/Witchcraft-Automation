public readonly struct ProductionFlow
{
    public ItemDefinition Item { get; }
    public int Rate { get; }

    public ProductionFlow(ItemDefinition item, int rate)
    {
        Item = item;
        Rate = rate;
    }
}
