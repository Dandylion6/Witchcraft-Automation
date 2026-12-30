using System.Collections.Generic;
using UnityEngine;

public class StructureView : MonoBehaviour
{
    public IReadOnlyDictionary<Structure, StructureMotion> Placed => placed;
    private readonly Dictionary<Structure, StructureMotion> placed = new();

    public StructureMotion Create(StructureDefinition definition, float yaw, float squash)
    {
        GameObject instance = Instantiate(definition.Prefab, transform);
        var motion = instance.AddComponent<StructureMotion>();
        motion.Initialize(definition.MotionDefinition, yaw, squash);
        return motion;
    }

    public void Put(Structure structure, StructureMotion motion)
    {
        if (placed.Remove(structure, out StructureMotion existing))
        {
            Destroy(existing.gameObject);
        }
        placed.Add(structure, motion);
    }

    public bool TryTake(Structure structure, out StructureMotion motion) => placed.Remove(structure, out motion);
}
