using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

[DefaultExecutionOrder(-200)]
public class ChunkStreamer : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private ChunkSet chunkSet;
    [SerializeField, Min(0)] private int viewRadius = 2;

    [Header("Seed")]
    [SerializeField] private bool randomSeedEachRun = true;
    [SerializeField] private int seed;

    [Header("Ground")]
    [SerializeField] private string groundLayerName = "Ground";
    [SerializeField, Min(0.1f)] private float groundThickness = 1f;

    public event Action ChunksChanged;

    public float ChunkSize => chunkSet != null ? chunkSet.chunkSize : 40f;

    private struct LoadedChunk
    {
        public WorldChunk instance;
        public WorldChunk prefab;
    }

    private readonly Dictionary<Vector2Int, LoadedChunk> loaded = new Dictionary<Vector2Int, LoadedChunk>();
    private readonly Dictionary<WorldChunk, ObjectPool<WorldChunk>> pools = new Dictionary<WorldChunk, ObjectPool<WorldChunk>>();
    private readonly List<Vector2Int> toUnload = new List<Vector2Int>();
    private readonly Dictionary<Vector2Int, WorldChunk> picks = new Dictionary<Vector2Int, WorldChunk>();

    private const int MaxCachedPicks = 4096;
    private const int PrioritySalt = 0x5BD1E995;
    private const int PlacementSalt = 0x27D4EB2F;
    private const int RotationSalt = 0x165667B1;

    private static readonly Vector2Int[] Sides =
    {
        Vector2Int.left, Vector2Int.right, Vector2Int.down, Vector2Int.up
    };

    private static readonly Vector2Int[] Corners =
    {
        new Vector2Int(-1, -1), new Vector2Int(1, -1), new Vector2Int(-1, 1), new Vector2Int(1, 1)
    };

    private BoxCollider groundCollider;
    private Vector2Int centerChunk;
    private bool hasCenter;

    void Awake()
    {
        if (randomSeedEachRun)
            seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);

        CreateGround();
    }

    void Start()
    {
        if (chunkSet == null)
            Debug.LogError($"{name} nu are ChunkSet si nu va genera harta", this);

        Refresh(true);
    }

    void Update()
    {
        Refresh(false);
    }

    public Vector2Int WorldToChunk(Vector3 position)
    {
        return new Vector2Int(Mathf.RoundToInt(position.x / ChunkSize), Mathf.RoundToInt(position.z / ChunkSize));
    }

    public Vector3 ChunkToWorld(Vector2Int coord)
    {
        return new Vector3(coord.x * ChunkSize, 0f, coord.y * ChunkSize);
    }

    private void Refresh(bool force)
    {
        if (target == null || chunkSet == null)
            return;

        Vector2Int current = WorldToChunk(target.position);

        if (!force && hasCenter && current == centerChunk)
            return;

        centerChunk = current;
        hasCenter = true;

        if (picks.Count > MaxCachedPicks)
            picks.Clear();

        UnloadFarChunks(current);

        for (int x = -viewRadius; x <= viewRadius; x++)
        {
            for (int y = -viewRadius; y <= viewRadius; y++)
            {
                Vector2Int coord = current + new Vector2Int(x, y);

                if (!loaded.ContainsKey(coord))
                    Load(coord);
            }
        }

        MoveGround(current);
        ChunksChanged?.Invoke();
    }

    private void UnloadFarChunks(Vector2Int current)
    {
        toUnload.Clear();

        foreach (KeyValuePair<Vector2Int, LoadedChunk> pair in loaded)
        {
            Vector2Int offset = pair.Key - current;

            if (Mathf.Max(Mathf.Abs(offset.x), Mathf.Abs(offset.y)) > viewRadius + 1)
                toUnload.Add(pair.Key);
        }

        foreach (Vector2Int coord in toUnload)
        {
            LoadedChunk chunk = loaded[coord];
            loaded.Remove(coord);
            GetPool(chunk.prefab).Release(chunk.instance);
        }
    }

    private void Load(Vector2Int coord)
    {
        WorldChunk prefab = Choose(coord);

        if (prefab == null)
            return;

        WorldChunk chunk = GetPool(prefab).Get();
        chunk.Place(coord, ChunkToWorld(coord), RotationStep(coord), new System.Random(Hash(coord.x, coord.y, seed ^ PlacementSalt)));
        loaded.Add(coord, new LoadedChunk { instance = chunk, prefab = prefab });
    }

    private WorldChunk Choose(Vector2Int coord)
    {
        if (picks.TryGetValue(coord, out WorldChunk cached))
            return cached;

        HashSet<WorldChunk> sameSide = new HashSet<WorldChunk>();
        HashSet<WorldChunk> sameLook = new HashSet<WorldChunk>();

        foreach (Vector2Int offset in Sides)
        {
            Vector2Int neighbour = coord + offset;

            if (!Outranks(neighbour, coord))
                continue;

            WorldChunk neighbourPick = Choose(neighbour);
            sameSide.Add(neighbourPick);
            sameLook.Add(neighbourPick);
        }

        foreach (Vector2Int offset in Corners)
        {
            Vector2Int neighbour = coord + offset;

            if (!Outranks(neighbour, coord))
                continue;

            WorldChunk neighbourPick = Choose(neighbour);

            if (neighbourPick != null && (!neighbourPick.RandomRotation || RotationStep(neighbour) == RotationStep(coord)))
                sameLook.Add(neighbourPick);
        }

        WorldChunk picked = chunkSet.Pick(coord, new System.Random(Hash(coord.x, coord.y, seed)), sameLook, sameSide);
        picks[coord] = picked;
        return picked;
    }

    private int RotationStep(Vector2Int coord)
    {
        return Hash(coord.x, coord.y, seed ^ RotationSalt) & 3;
    }

    private bool Outranks(Vector2Int a, Vector2Int b)
    {
        int priorityA = Hash(a.x, a.y, seed ^ PrioritySalt);
        int priorityB = Hash(b.x, b.y, seed ^ PrioritySalt);

        if (priorityA != priorityB)
            return priorityA > priorityB;

        return a.x != b.x ? a.x > b.x : a.y > b.y;
    }

    private ObjectPool<WorldChunk> GetPool(WorldChunk prefab)
    {
        if (pools.TryGetValue(prefab, out ObjectPool<WorldChunk> pool))
            return pool;

        int capacity = (2 * viewRadius + 3) * (2 * viewRadius + 3);

        pool = new ObjectPool<WorldChunk>(
            createFunc: () => Instantiate(prefab, transform),
            actionOnGet: chunk => chunk.gameObject.SetActive(true),
            actionOnRelease: chunk => chunk.gameObject.SetActive(false),
            actionOnDestroy: chunk => Destroy(chunk.gameObject),
            collectionCheck: false,
            defaultCapacity: capacity,
            maxSize: capacity * 2);

        pools.Add(prefab, pool);
        return pool;
    }

    private void CreateGround()
    {
        GameObject ground = new GameObject("Ground Collider");
        ground.transform.SetParent(transform, false);

        int layer = LayerMask.NameToLayer(groundLayerName);

        if (layer >= 0)
            ground.layer = layer;
        else
            Debug.LogWarning($"Layerul {groundLayerName} nu exista, podeaua ramane pe Default", this);

        groundCollider = ground.AddComponent<BoxCollider>();
    }

    private void MoveGround(Vector2Int current)
    {
        float width = ChunkSize * (2 * (viewRadius + 1) + 1);
        groundCollider.size = new Vector3(width, groundThickness, width);
        groundCollider.center = new Vector3(0f, -groundThickness * 0.5f, 0f);
        groundCollider.transform.position = ChunkToWorld(current);
    }

    private static int Hash(int x, int y, int seed)
    {
        unchecked
        {
            uint h = (uint)seed ^ ((uint)x * 0x9E3779B1u);
            h = (h ^ (h >> 15)) * 0x85EBCA77u;
            h ^= (uint)y * 0xC2B2AE3Du;
            h = (h ^ (h >> 13)) * 0x27D4EB2Fu;
            return (int)(h ^ (h >> 16));
        }
    }
}
