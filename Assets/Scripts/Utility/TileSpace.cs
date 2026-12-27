using UnityEngine;

public static class TileSpace
{
    public static Vector3 TileToWorld(Vector2Int tile, float height = 0.0f) => new(tile.x + 0.5f, height, tile.y + 0.5f);
    
    public static Vector2Int WorldToTile(Vector3 world) => new(Mathf.FloorToInt(world.x), Mathf.FloorToInt(world.z));

    public static Quaternion ToRotation(Direction facing) => Quaternion.Euler(0.0f, (int)facing * 90.0f, 0.0f);
}
