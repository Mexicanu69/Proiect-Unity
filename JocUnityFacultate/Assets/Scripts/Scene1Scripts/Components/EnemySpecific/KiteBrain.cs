using UnityEngine;
using UnityEngine.AI;

public class KiteBrain : EnemyBrain
{
    [SerializeField, Min(0)] private float retreatDistance = 6f;
    [SerializeField, Min(0)] private float preferredDistance = 9f;
    [SerializeField, Min(0.5f)] private float retreatStep = 5f;
    [SerializeField] private bool attackWhileRetreating = true;
    [SerializeField, Min(0.1f)] private float navMeshSampleRadius = 4f;

    private static readonly float[] escapeAngles = { 0f, 45f, -45f, 90f, -90f };

    private bool retreating;
    private bool cornered;

    protected override bool CanAttackWhileMoving => attackWhileRetreating || cornered;

    protected override void OnEnable()
    {
        base.OnEnable();
        retreating = false;
        cornered = false;
    }

    protected override bool ShouldMove(bool inRange)
    {
        float distance = DistanceToTarget();
        bool wasRetreating = retreating;

        if (distance < retreatDistance)
            retreating = true;
        else if (distance >= Mathf.Min(preferredDistance, attackRange))
            retreating = false;

        if (retreating != wasRetreating)
        {
            cornered = false;
            RequestRepath();
        }

        return retreating || !inRange;
    }

    protected override Vector3 GetDestination()
    {
        if (!retreating)
            return target.position;

        Vector3 away = transform.position - target.position;
        away.y = 0f;

        if (away.sqrMagnitude < 0.0001f)
            away = -transform.forward;

        away.Normalize();

        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit ground, navMeshSampleRadius, NavMesh.AllAreas))
        {
            cornered = false;
            return transform.position + away * retreatStep;
        }

        foreach (float angle in escapeAngles)
        {
            Vector3 candidate = ground.position + Quaternion.AngleAxis(angle, Vector3.up) * away * retreatStep;

            if (!NavMesh.Raycast(ground.position, candidate, out _, NavMesh.AllAreas))
            {
                cornered = false;
                return candidate;
            }
        }

        cornered = true;
        return ground.position;
    }

    void OnValidate()
    {
        if (preferredDistance < retreatDistance)
            preferredDistance = retreatDistance;
    }
}
