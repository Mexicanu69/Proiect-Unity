using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[DefaultExecutionOrder(-150)]
public class LocalNavMeshBuilder : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private ChunkStreamer streamer;
    [SerializeField] private Vector3 buildSize = new Vector3(120f, 40f, 120f);
    [SerializeField, Min(0.5f)] private float rebuildDistance = 10f;
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private List<string> agentTypeNames = new List<string>();

    private class AgentNavMesh
    {
        public NavMeshBuildSettings settings;
        public NavMeshData data;
        public NavMeshDataInstance instance;
    }

    private readonly List<AgentNavMesh> navMeshes = new List<AgentNavMesh>();
    private readonly List<NavMeshBuildSource> sources = new List<NavMeshBuildSource>();
    private readonly List<NavMeshBuildMarkup> markups = new List<NavMeshBuildMarkup>();
    private readonly List<AsyncOperation> running = new List<AsyncOperation>();

    private Vector3 lastBuildPosition;
    private Bounds lastBounds;
    private bool dirty = true;

    void OnEnable()
    {
        if (streamer != null)
            streamer.ChunksChanged += MarkDirty;

        CreateNavMeshes();
        dirty = true;
    }

    void OnDisable()
    {
        if (streamer != null)
            streamer.ChunksChanged -= MarkDirty;

        foreach (AgentNavMesh navMesh in navMeshes)
            navMesh.instance.Remove();

        navMeshes.Clear();
        running.Clear();
    }

    void Start()
    {
        Build(false);
    }

    void Update()
    {
        if (target == null || navMeshes.Count == 0)
            return;

        running.RemoveAll(operation => operation.isDone);

        if (running.Count > 0)
            return;

        Vector3 moved = target.position - lastBuildPosition;
        moved.y = 0f;

        if (!dirty && moved.sqrMagnitude < rebuildDistance * rebuildDistance)
            return;

        Build(true);
    }

    private void MarkDirty()
    {
        dirty = true;
    }

    private void CreateNavMeshes()
    {
        navMeshes.Clear();

        int count = NavMesh.GetSettingsCount();

        for (int i = 0; i < count; i++)
        {
            NavMeshBuildSettings settings = NavMesh.GetSettingsByIndex(i);
            string agentName = NavMesh.GetSettingsNameFromID(settings.agentTypeID);

            if (agentTypeNames.Count > 0 && !agentTypeNames.Contains(agentName))
                continue;

            NavMeshData data = new NavMeshData(settings.agentTypeID) { name = $"Local NavMesh {agentName}" };

            navMeshes.Add(new AgentNavMesh
            {
                settings = settings,
                data = data,
                instance = NavMesh.AddNavMeshData(data)
            });
        }

        if (navMeshes.Count == 0)
            Debug.LogError($"{name} nu a gasit niciun agent type pentru care sa construiasca NavMesh", this);
    }

    private void Build(bool async)
    {
        if (target == null || navMeshes.Count == 0)
            return;

        lastBuildPosition = target.position;
        lastBounds = new Bounds(Snap(target.position), buildSize);
        dirty = false;

        Physics.SyncTransforms();
        NavMeshBuilder.CollectSources(lastBounds, layerMask, NavMeshCollectGeometry.PhysicsColliders, 0, markups, sources);

        foreach (AgentNavMesh navMesh in navMeshes)
        {
            if (async)
                running.Add(NavMeshBuilder.UpdateNavMeshDataAsync(navMesh.data, navMesh.settings, sources, lastBounds));
            else
                NavMeshBuilder.UpdateNavMeshData(navMesh.data, navMesh.settings, sources, lastBounds);
        }
    }

    private Vector3 Snap(Vector3 position)
    {
        return new Vector3(
            Mathf.Round(position.x / rebuildDistance) * rebuildDistance,
            position.y,
            Mathf.Round(position.z / rebuildDistance) * rebuildDistance);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;

        if (Application.isPlaying)
            Gizmos.DrawWireCube(lastBounds.center, lastBounds.size);
        else if (target != null)
            Gizmos.DrawWireCube(Snap(target.position), buildSize);
    }
}
