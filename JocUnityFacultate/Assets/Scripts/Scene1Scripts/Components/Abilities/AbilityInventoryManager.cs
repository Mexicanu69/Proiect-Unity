using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;


[Serializable]
public class AbilitySlot
{
    public InputActionReference castAction;
    public AbilityData ability;
    [NonSerialized] public float readyTime;
    public bool IsReady => Time.time >= readyTime;
    public float RemainingCooldown => Mathf.Max(0f, readyTime - Time.time);
}
public class AbilityInventoryManager : MonoBehaviour
{
    [SerializeField] List<AbilitySlot> slots = new();
    readonly List<GameObject> targets = new();
    IManaUser mana;

    void Awake()
    {
        
        TryGetComponent(out mana);
    }
    private void Update()
    {
        foreach (var slot in slots)
        {
            if (slot.ability == null || slot.castAction == null) continue;

            if (slot.castAction.action.WasPressedThisFrame())
                TryCast(slot);
        }
    }

    bool TryCast(AbilitySlot slot)
    {
        AbilityData ability = slot.ability;

        if (!slot.IsReady)
        {
            Debug.Log($"{ability.name} e in cooldown: {slot.RemainingCooldown:F1}s");
            return false;
        }

        if (ability.manaCost > 0f)
        {
            if(mana == null || mana.CurrentMana < ability.manaCost)
            {
                Debug.Log($"Nu e destula mana pentru {ability.name}");
                return false;
            }
        }

        if (ability.manaCost > 0f) mana.ConsumeMana(ability.manaCost);
        slot.readyTime = Time.time + ability.cooldown;

        Execute(ability);
        return true;
    }


    void Execute(AbilityData ability)
    {
        targets.Clear();
        ability.targeting?.GetTargets(gameObject, targets);

        foreach (var target in targets)
            foreach (var effect in ability.effects)
                effect.Apply(gameObject, target);
    }
}
