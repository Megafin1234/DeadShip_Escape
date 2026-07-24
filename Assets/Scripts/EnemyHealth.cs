using UnityEngine;

public enum ShieldType
{
    None,
    Neutral,
    Firepower,
    Support,
    Defense
}

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 5;
    public int currentHealth;

    public Transform healthBarFill;

    [Header("Shield / Break")]
    [SerializeField] private ShieldType shieldType = ShieldType.Neutral;
    [SerializeField, Min(0)] private int maxShieldHealth = 50;
    [SerializeField, Min(0f)] private float breakDuration = 3f;
    [SerializeField, Min(1f)] private float breakDamageMultiplier = 1.5f;
    [SerializeField, Min(0f)] private float breakStaggerDuration = 0.5f;

    [SerializeField] private int currentShieldHealth;
    [SerializeField] private bool isBroken;
    [SerializeField] private float breakTimeRemaining;

    private bool hasTriggeredBreak;
    private float breakStaggerTimeRemaining;

    [Header("Quest")]
    [SerializeField] private string enemyQuestId = "enemy_default";

    [Header("Loot Drop")]
    [SerializeField] private LootInteractable enemyLootPrefab;
    [SerializeField] private string lootDisplayName = "전리품";
    [SerializeField] private int lootSlotCount = 4;
    [SerializeField] private int minDropItemCount = 1;
    [SerializeField] private int maxDropItemCount = 3;
    [SerializeField] private Vector3 lootSpawnOffset = Vector3.zero;

    public ShieldType CurrentShieldType => shieldType;
    public int MaxShieldHealth => maxShieldHealth;
    public int CurrentShieldHealth => currentShieldHealth;
    public bool HasShield => maxShieldHealth > 0;
    public bool HasActiveShield => currentShieldHealth > 0;
    public bool IsBroken => isBroken;
    public float BreakTimeRemaining => breakTimeRemaining;
    public bool IsBreakStaggered => breakStaggerTimeRemaining > 0f;

    void Start()
    {
        currentHealth = maxHealth;
        currentShieldHealth = Mathf.Max(0, maxShieldHealth);
        isBroken = false;
        breakTimeRemaining = 0f;
        hasTriggeredBreak = false;
        breakStaggerTimeRemaining = 0f;

        UpdateHealthBar();
    }

    void Update()
    {
        UpdateBreakState(Time.deltaTime);
        UpdateBreakStagger(Time.deltaTime);
    }

    public void TakeDamage(int damage)
    {
        TakeDamage(damage, damage);
    }

    public void TakeDamage(int healthDamage, int shieldDamage)
    {
        healthDamage = Mathf.Max(0, healthDamage);
        shieldDamage = Mathf.Max(0, shieldDamage);

        if (currentShieldHealth > 0)
        {
            int previousShieldHealth = currentShieldHealth;
            currentShieldHealth = Mathf.Max(0, currentShieldHealth - shieldDamage);

            if (previousShieldHealth > 0 &&
                currentShieldHealth == 0 &&
                !hasTriggeredBreak)
            {
                EnterBreak();
            }

            // 1차 구현에서는 Shield를 깨뜨린 공격의 초과 피해를 HP로 넘기지 않는다.
            return;
        }

        int finalHealthDamage = isBroken
            ? Mathf.RoundToInt(healthDamage * breakDamageMultiplier)
            : healthDamage;

        currentHealth -= finalHealthDamage;

        if (currentHealth < 0)
        {
            currentHealth = 0;
        }

        UpdateHealthBar();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void EnterBreak()
    {
        if (hasTriggeredBreak || maxShieldHealth <= 0)
            return;

        hasTriggeredBreak = true;
        isBroken = true;
        breakTimeRemaining = breakDuration;
        breakStaggerTimeRemaining = breakStaggerDuration;

        if (breakTimeRemaining <= 0f)
        {
            ExitBreak();
        }
    }

    private void UpdateBreakState(float deltaTime)
    {
        if (!isBroken)
            return;

        breakTimeRemaining -= deltaTime;

        if (breakTimeRemaining <= 0f)
        {
            ExitBreak();
        }
    }

    private void UpdateBreakStagger(float deltaTime)
    {
        if (breakStaggerTimeRemaining <= 0f)
            return;

        breakStaggerTimeRemaining = Mathf.Max(0f, breakStaggerTimeRemaining - deltaTime);
    }

    private void ExitBreak()
    {
        isBroken = false;
        breakTimeRemaining = 0f;
    }

    void UpdateHealthBar()
    {
        if (healthBarFill != null)
        {
            float healthPercent = (float)currentHealth / maxHealth;
            healthBarFill.localScale = new Vector3(healthPercent, 1f, 1f);
        }
    }

    void Die()
    {
        QuestManager questManager = FindAnyObjectByType<QuestManager>();
        if (questManager != null)
        {
            questManager.PublishEvent(new QuestEvent(QuestEventType.KillEnemy, enemyQuestId, 1));
        }

        SpawnEnemyLoot();

        Destroy(gameObject);
    }

    private void SpawnEnemyLoot()
    {
        if (enemyLootPrefab == null)
            return;

        PlayerSquadBridge bridge = PlayerSquadBridge.Instance;
        if (bridge == null)
        {
            Debug.LogWarning("[EnemyHealth] PlayerSquadBridge.Instance가 없어 전리품을 생성할 수 없습니다.");
            return;
        }

        ItemDatabase itemDatabase = bridge.ItemDatabase;
        if (itemDatabase == null || itemDatabase.ItemDefinitions == null || itemDatabase.ItemDefinitions.Count == 0)
        {
            Debug.LogWarning("[EnemyHealth] ItemDatabase가 없어 전리품을 생성할 수 없습니다.");
            return;
        }

        LootContainerFactory factory = new LootContainerFactory(bridge.ItemRepository);
        LootContainerRuntime runtime = factory.CreateRandomContainer(
            lootDisplayName,
            lootSlotCount,
            itemDatabase.ItemDefinitions,
            minDropItemCount,
            maxDropItemCount
        );

        if (runtime == null || runtime.IsEmpty)
            return;

        Vector3 spawnPos = transform.position + lootSpawnOffset;
        Quaternion spawnRot = Quaternion.identity;

        LootInteractable spawned = Instantiate(enemyLootPrefab, spawnPos, spawnRot);

        spawned.InitializeRuntimeContainer(runtime, lootDisplayName);
        spawned.gameObject.SetActive(true);
    }
}
