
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

    private NetworkVariable<bool> isDead =
        new NetworkVariable<bool>(
            false,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private SpecialMeter specialMeter;
    private CombatStateMachine combatState;
    private Animator characterAnimator;

    public float CurrentHealth => currentHealth.Value;
    public float MaxHealth => maxHealth;
    public bool IsDead => isDead.Value;

    public override void OnNetworkSpawn()
    {
        specialMeter = GetComponent<SpecialMeter>();
        combatState = GetComponent<CombatStateMachine>();
        characterAnimator = GetComponentInChildren<Animator>(true);

        if (IsServer)
        {
            currentHealth.Value = maxHealth;
            isDead.Value = false;
        }

        currentHealth.OnValueChanged += OnHealthChanged;
    }

    public override void OnNetworkDespawn()
    {
        currentHealth.OnValueChanged -= OnHealthChanged;
    }

    public void ApplyDamage(float damage)
    {
        if (!IsServer || !IsSpawned || IsDead)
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

        if (currentHealth.Value <= 0f)
        {
            Die();
        }
        else
        {
            PlayHitReactionAnimationRpc();
        }
    }

    private void Die()
    {
        if (isDead.Value)
            return;

        isDead.Value = true;

        if (combatState != null)
        {
            combatState.SetBlocking(false);
        }

        Debug.Log(
            "Player " + OwnerClientId + " has died!"
        );

        PlayDyingAnimationRpc();
    }

    [Rpc(SendTo.Everyone)]
    private void PlayHitReactionAnimationRpc()
    {
        if (characterAnimator == null)
            return;

        characterAnimator.SetTrigger("HitReactionTrigger");
    }

    [Rpc(SendTo.Everyone)]
    private void PlayDyingAnimationRpc()
    {
        if (characterAnimator == null)
            return;

        // Clear movement and action states.
        characterAnimator.SetBool("IsMoving", false);
        characterAnimator.SetBool("IsMovingBackward", false);
        characterAnimator.SetBool("IsJumping", false);
        characterAnimator.SetBool("IsGrounded", true);
        characterAnimator.SetBool("IsBlocking", false);
        characterAnimator.SetBool("IsSpecialAttacking", false);

        // Clear other pending triggers.
        characterAnimator.ResetTrigger("HitReactionTrigger");
        characterAnimator.ResetTrigger("LightAttackTrigger");
        characterAnimator.ResetTrigger("HeavyAttackTrigger");

        // Start the death animation.
        characterAnimator.SetTrigger("DyingTrigger");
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
