using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class SidesExtensions
{
    public static readonly Sides[] All = { Sides.Front, Sides.Right, Sides.Back, Sides.Left };

    public static bool Has(this Sides sides, Sides side) => (sides & side) != 0;

    public static IEnumerable<Sides> Each(this Sides sides)
    {
        return All.Where(side => sides.Has(side));
    }

    public static int Count(this Sides sides) => All.Count(side => sides.Has(side));

    public static Sides Rotate(this Sides sides, Direction facing)
    {
        int bits = (int)sides;
        int steps = (int)facing;
        return (Sides)(((bits << steps) | (bits >> (4 - steps))) & 0b1111);
    }

    public static Vector2Int ToOffset(this Sides sides) => sides switch
    {
        Sides.Front => Vector2Int.up,
        Sides.Right => Vector2Int.right,
        Sides.Back => Vector2Int.down,
        Sides.Left => Vector2Int.left,
        _ => Vector2Int.zero
    };
}