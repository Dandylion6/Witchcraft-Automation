public readonly struct Flow
{
    public ItemDefinition Item { get; }
    public int Rate { get; }

    public Flow(ItemDefinition item, int rate)
    {
        Item = item;
        Rate = rate;
    }
}
