
using UnityEngine;
using Unity.Netcode;

public class HealthSystem : NetworkBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;

    [Header("Special Meter")]
    [SerializeField] private float meterPerDamage = 0.5f;

    [Header("Blocking")]
    [SerializeField]
    [Range(0f, 1f)]
    private float blockDamageReduction = 0.6f;

    private NetworkVariable<float> currentHealth =
        new NetworkVariable<float>(
            100f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private SpecialMeter specialMeter;
    private CombatStateMachine combatState;

    public float CurrentHealth => currentHealth.Value;
    public float MaxHealth => maxHealth;

    public override void OnNetworkSpawn()
    {
        specialMeter = GetComponent<SpecialMeter>();
        combatState = GetComponent<CombatStateMachine>();

        if (IsServer)
        {
            currentHealth.Value = maxHealth;
        }

        currentHealth.OnValueChanged += OnHealthChanged;
    }

    public override void OnNetworkDespawn()
    {
        currentHealth.OnValueChanged -= OnHealthChanged;
    }

    public void ApplyDamage(float damage)
    {
        if (!IsServer || !IsSpawned)
            return;

        if (damage <= 0f || currentHealth.Value <= 0f)
            return;

        float actualDamage = damage;

        if (combatState != null && combatState.IsBlocking)
        {
            actualDamage *= (1f - blockDamageReduction);

            Debug.Log(
                "Player " + OwnerClientId +
                " blocked the attack!"
            );
        }

        actualDamage = Mathf.Min(
            actualDamage,
            currentHealth.Value
        );

        currentHealth.Value -= actualDamage;

        if (specialMeter != null)
        {
            specialMeter.AddMeter(
                actualDamage * meterPerDamage
            );
        }

        Debug.Log(
            "Player " + OwnerClientId +
            " took " + actualDamage +
            " damage. Remaining health: " +
            currentHealth.Value
        );
    }

    private void OnHealthChanged(float previous, float current)
    {
        Debug.Log(
            "Player " + OwnerClientId +
            " health changed: " +
            previous + " -> " + current
        );
    }
}
