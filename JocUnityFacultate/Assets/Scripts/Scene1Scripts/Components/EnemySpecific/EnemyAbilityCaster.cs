using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class EnemyAbilitySlot
{
    public AbilityData ability;
    [Min(0)] public float windUp = 1f;
    public GameObject telegraphPrefab;
    [Min(0)] public float telegraphRadius = 5f;
    [Min(0)] public float minRange = 0f;
    [Min(0)] public float maxRange = 10f;

    [NonSerialized] public float readyTime;
    [NonSerialized] public GameObject telegraphInstance;
}

public class EnemyAbilityCaster : MonoBehaviour
{
    [SerializeField] private List<EnemyAbilitySlot> slots = new List<EnemyAbilitySlot>();
    [SerializeField, Min(0)] private float firstCastDelay = 2f;
    [SerializeField, Min(0)] private float globalCooldown = 2f;
    [SerializeField, Min(0)] private float telegraphGroundOffset = 0.05f;
    [SerializeField, Min(0)] private float groundSearchDistance = 20f;

    private readonly List<GameObject> targets = new List<GameObject>();

    private EnemyBrain brain;
    private Mover mover;
    private Health health;
    private Rigidbody body;

    private float nextCastTime;
    private Coroutine castRoutine;
    private EnemyAbilitySlot activeSlot;

    public bool IsCasting => castRoutine != null;

    void Awake()
    {
        brain = GetComponent<EnemyBrain>();
        mover = GetComponent<Mover>();
        health = GetComponent<Health>();
        body = GetComponent<Rigidbody>();

        if (brain == null)
            Debug.LogError($"{name} are EnemyAbilityCaster fara EnemyBrain si nu va folosi abilitati", this);
    }

    void OnEnable()
    {
        nextCastTime = Time.time + firstCastDelay;

        foreach (EnemyAbilitySlot slot in slots)
            slot.readyTime = 0f;
    }

    void OnDisable()
    {
        EndCast();
    }

    void OnDestroy()
    {
        foreach (EnemyAbilitySlot slot in slots)
        {
            if (slot.telegraphInstance != null)
                Destroy(slot.telegraphInstance);
        }
    }

    void Update()
    {
        if (brain == null || IsCasting || Time.time < nextCastTime)
            return;

        if (health != null && health.IsDead)
            return;

        Transform target = brain.Target;

        if (target == null)
            return;

        Vector3 offset = target.position - transform.position;
        offset.y = 0f;
        float distance = offset.magnitude;

        foreach (EnemyAbilitySlot slot in slots)
        {
            if (slot.ability == null || Time.time < slot.readyTime)
                continue;

            if (distance < slot.minRange || distance > slot.maxRange)
                continue;

            castRoutine = StartCoroutine(Cast(slot, offset));
            return;
        }
    }

    private IEnumerator Cast(EnemyAbilitySlot slot, Vector3 toTarget)
    {
        activeSlot = slot;
        brain.enabled = false;

        if (mover != null)
            mover.Stop();

        FaceDirection(toTarget);
        ShowTelegraph(slot);

        if (slot.windUp > 0f)
            yield return new WaitForSeconds(slot.windUp);

        HideTelegraph(slot);
        Execute(slot.ability);

        slot.readyTime = Time.time + slot.ability.cooldown;
        nextCastTime = Time.time + globalCooldown;

        castRoutine = null;
        EndCast();
    }

    private void EndCast()
    {
        if (castRoutine != null)
        {
            StopCoroutine(castRoutine);
            castRoutine = null;
        }

        if (activeSlot != null)
        {
            HideTelegraph(activeSlot);
            activeSlot = null;
        }

        if (brain != null)
            brain.enabled = true;
    }

    private void Execute(AbilityData ability)
    {
        targets.Clear();
        ability.targeting?.GetTargets(gameObject, targets);

        foreach (GameObject target in targets)
        {
            foreach (IEffect effect in ability.effects)
                effect?.Apply(gameObject, target);
        }
    }

    private void FaceDirection(Vector3 direction)
    {
        if (direction.sqrMagnitude < 0.0001f)
            return;

        Quaternion look = Quaternion.LookRotation(direction);

        if (body != null)
            body.rotation = look;

        transform.rotation = look;
    }

    private void ShowTelegraph(EnemyAbilitySlot slot)
    {
        if (slot.telegraphPrefab == null)
            return;

        if (slot.telegraphInstance == null)
            slot.telegraphInstance = Instantiate(slot.telegraphPrefab);

        Transform telegraph = slot.telegraphInstance.transform;
        Vector3 groundPoint = GetGroundPoint();

        if (slot.ability.targeting is ITelegraphShape shape)
        {
            shape.FitTelegraph(transform, telegraph, groundPoint);
        }
        else
        {
            float diameter = slot.telegraphRadius * 2f;
            telegraph.SetPositionAndRotation(groundPoint, Quaternion.identity);
            telegraph.localScale = new Vector3(diameter, telegraph.localScale.y, diameter);
        }

        slot.telegraphInstance.SetActive(true);
    }

    private void HideTelegraph(EnemyAbilitySlot slot)
    {
        if (slot.telegraphInstance != null)
            slot.telegraphInstance.SetActive(false);
    }

    private Vector3 GetGroundPoint()
    {
        Vector3 point = transform.position;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit ground, groundSearchDistance, NavMesh.AllAreas))
            point = ground.position;

        point.y += telegraphGroundOffset;
        return point;
    }
}
