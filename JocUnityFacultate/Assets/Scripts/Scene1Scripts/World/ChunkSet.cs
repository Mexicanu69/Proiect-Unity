using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ChunkEntry
{
    public WorldChunk prefab;
    [Min(0)] public float weight = 1f;
    [Min(0)] public int minDistanceFromStart;

    public bool IsAvailable(int distance)
    {
        return prefab != null && weight > 0f && distance >= minDistanceFromStart;
    }
}

[CreateAssetMenu(fileName = "ChunkSet", menuName = "World/ChunkSet")]
public class ChunkSet : ScriptableObject
{
    [Min(1)] public float chunkSize = 40f;
    public WorldChunk startChunk;
    public List<ChunkEntry> chunks = new List<ChunkEntry>();

    public WorldChunk Pick(Vector2Int coord, System.Random rng, HashSet<WorldChunk> preferredExclusions = null, HashSet<WorldChunk> requiredExclusions = null)
    {
        if (coord == Vector2Int.zero && startChunk != null)
            return startChunk;

        int distance = Mathf.Max(Mathf.Abs(coord.x), Mathf.Abs(coord.y));
        double roll = rng.NextDouble();

        WorldChunk picked = PickFrom(distance, roll, preferredExclusions);

        if (picked == null)
            picked = PickFrom(distance, roll, requiredExclusions);

        if (picked == null)
            picked = PickFrom(distance, roll, null);

        return picked != null ? picked : startChunk;
    }

    private WorldChunk PickFrom(int distance, double roll, HashSet<WorldChunk> excluded)
    {
        float totalWeight = 0f;
        WorldChunk lastAllowed = null;

        foreach (ChunkEntry entry in chunks)
        {
            if (!IsAllowed(entry, distance, excluded))
                continue;

            totalWeight += entry.weight;
            lastAllowed = entry.prefab;
        }

        if (totalWeight <= 0f)
            return null;

        double remaining = roll * totalWeight;

        foreach (ChunkEntry entry in chunks)
        {
            if (!IsAllowed(entry, distance, excluded))
                continue;

            remaining -= entry.weight;

            if (remaining <= 0d)
                return entry.prefab;
        }

        return lastAllowed;
    }

    private static bool IsAllowed(ChunkEntry entry, int distance, HashSet<WorldChunk> excluded)
    {
        return entry.IsAvailable(distance) && (excluded == null || !excluded.Contains(entry.prefab));
    }
}
