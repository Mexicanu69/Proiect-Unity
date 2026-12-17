using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LineTargeting : ITargeting, ITelegraphShape
{
    [Min(0)] public float length = 10f;
    [Min(0)] public float width = 3f;
    [Min(0)] public float height = 20f;
    public LayerMask mask;

    public void GetTargets(GameObject caster, List<GameObject> targets)
    {
        Transform origin = caster.transform;
        Vector3 forward = Flatten(origin.forward);
        Vector3 center = origin.position + forward * (length * 0.5f);
        Vector3 halfExtents = new Vector3(width * 0.5f, height * 0.5f, length * 0.5f);

        Collider[] hits = Physics.OverlapBox(center, halfExtents, Quaternion.LookRotation(forward), mask, QueryTriggerInteraction.Ignore);

        foreach (Collider hit in hits)
        {
            GameObject hitObject = hit.attachedRigidbody != null ? hit.attachedRigidbody.gameObject : hit.gameObject;

            if (hitObject == caster || targets.Contains(hitObject))
                continue;

            targets.Add(hitObject);
        }
    }

    public void FitTelegraph(Transform caster, Transform telegraph, Vector3 groundPoint)
    {
        Vector3 forward = Flatten(caster.forward);
        telegraph.SetPositionAndRotation(groundPoint + forward * (length * 0.5f), Quaternion.LookRotation(forward));
        telegraph.localScale = new Vector3(width, telegraph.localScale.y, length);
    }

    private static Vector3 Flatten(Vector3 direction)
    {
        direction.y = 0f;
        return direction.sqrMagnitude > 0.0001f ? direction.normalized : Vector3.forward;
    }
}
