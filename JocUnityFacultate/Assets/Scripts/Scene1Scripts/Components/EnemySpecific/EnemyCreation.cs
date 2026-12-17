using UnityEngine;

[RequireComponent(typeof(EnemyEntity))]
public class EnemyCreation : MonoBehaviour
{
    // daca pun inamicul de mana, ce date & target are
    [Header("Preset")]
    [SerializeField] private EnemyData presetData;
    [SerializeField] private Transform presetTarget;

    public EnemyData Data { get; private set; }
    public float DamageMultiplier { get; private set; } = 1f;

    public static float DamageMultiplierOf(GameObject source)
    {
        return source != null && source.TryGetComponent(out EnemyCreation creation) ? creation.DamageMultiplier : 1f;
    }

    private Health health;
    private Mover mover;
    private EnemyBrain brain;
    private bool isSetUp;
    private EnemyAutoAttack autoAttack;

    void Awake()
    {
        health = GetComponent<Health>();
        mover = GetComponent<Mover>();
        brain = GetComponent<EnemyBrain>();
        autoAttack = GetComponent<EnemyAutoAttack>();
    }

    void Start()
    {
        // inamicii spawnati de director sunt deja setup
        // pt cei pusi manual le dau setup cu preseturile din editor
        if (!isSetUp && presetData != null)
            Setup(presetData, presetTarget);
    }

    public void PlaceAt(Vector3 position)
    {
        if (mover != null)
            mover.Teleport(position);
        else
            transform.position = position;
    }

    public void Setup(EnemyData data, Transform target, float healthMultiplier = 1f, float damageMultiplier = 1f)
    {
        if (data == null)
        {
            Debug.LogError($"Am incercat sa fac un {name} fara EnemyData", this);
            return;
        }

        Data = data;
        DamageMultiplier = damageMultiplier;
        health.SetMaxHealth(data.maxHealth * healthMultiplier);

        if (mover != null)
            mover.SetSpeed(data.moveSpeed);

        if (brain != null)
        {
            brain.SetAttackRange(data.attackRange);
            brain.SetTarget(target);
        }

        if (autoAttack != null)
            autoAttack.Setup(data.attackDamage * damageMultiplier, data.attackCooldown);

        isSetUp = true;
    }
}