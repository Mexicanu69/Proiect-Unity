using System.Collections.Generic;
using UnityEngine;

public class WorldChunk : MonoBehaviour
{
    [SerializeField] private bool randomRotation = true;
    [SerializeField] private List<GameObject> variants = new List<GameObject>();
    [SerializeField, Range(0f, 1f)] private float variantChance = 0.5f;
    [SerializeField, Min(1)] private float gizmoSize = 40f;

    public Vector2Int Coord { get; private set; }
    public bool RandomRotation => randomRotation;

    public void Place(Vector2Int coord, Vector3 position, int rotationStep, System.Random rng)
    {
        Coord = coord;

        float yaw = randomRotation ? rotationStep * 90f : 0f;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yaw, 0f));

        foreach (GameObject variant in variants)
        {
            if (variant != null)
                variant.SetActive(rng.NextDouble() < variantChance);
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 1f, 1f, 0.35f);
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(Vector3.zero, new Vector3(gizmoSize, 0.1f, gizmoSize));
    }
}
