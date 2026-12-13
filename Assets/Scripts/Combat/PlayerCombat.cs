
using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Netcode;

public class PlayerCombat : NetworkBehaviour
{
    [Header("Attack Damage")]
    [SerializeField] private float lightDamage = 10f;
    [SerializeField] private float heavyDamage = 25f;
    [SerializeField] private float specialDamage = 40f;

    [Header("Knockback")]
    [SerializeField] private float lightKnockback = 2.5f;
    [SerializeField] private float heavyKnockback = 5f;
    [SerializeField] private float specialKnockback = 8f;

    [Header("Attack Recovery")]
    [SerializeField] private float lightRecovery = 0.35f;
    [SerializeField] private float heavyRecovery = 0.8f;
    [SerializeField] private float specialRecovery = 1.2f;

    [Header("Controls")]
    [SerializeField] private Key lightAttackKey = Key.J;
    [SerializeField] private Key heavyAttackKey = Key.K;
    [SerializeField] private Key specialAttackKey = Key.L;
    [SerializeField] private Key blockKey = Key.S;

    [Header("Special Animation")]
    [SerializeField] private float specialAnimationDuration = 2.4f;

    private CombatStateMachine combatState;
    private HitboxController hitbox;
    private SpecialMeter specialMeter;
    private HealthSystem healthSystem;
    private Animator characterAnimator;

    private bool blockInputActive;

    private void Awake()
    {
        combatState = GetComponent<CombatStateMachine>();
        hitbox = GetComponent<HitboxController>();
        specialMeter = GetComponent<SpecialMeter>();
        healthSystem = GetComponent<HealthSystem>();

        characterAnimator = GetComponentInChildren<Animator>();
    }

    private void Update()
    {
        if (!IsSpawned || !IsOwner || !IsClient)
            return;

        if (healthSystem != null && healthSystem.IsDead)
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current[lightAttackKey].wasPressedThisFrame)
            RequestAttackRpc(0);

        if (Keyboard.current[heavyAttackKey].wasPressedThisFrame)
            RequestAttackRpc(1);

        if (Keyboard.current[specialAttackKey].wasPressedThisFrame)
            RequestAttackRpc(2);

        bool blockPressed = Keyboard.current[blockKey].isPressed;

        if (blockPressed != blockInputActive)
        {
            blockInputActive = blockPressed;
            RequestBlockRpc(blockPressed);
        }
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner
    )]
    private void RequestAttackRpc(int attackType)
    {
        if (healthSystem != null && healthSystem.IsDead)
            return;

        if (combatState == null || hitbox == null)
            return;

        float damage;
        float knockback;
        float recovery;

        switch (attackType)
        {
            case 0:
                damage = lightDamage;
                knockback = lightKnockback;
                recovery = lightRecovery;
                break;

            case 1:
                damage = heavyDamage;
                knockback = heavyKnockback;
                recovery = heavyRecovery;
                break;

            case 2:
                if (specialMeter == null || !specialMeter.IsFull)
                    return;

                damage = specialDamage;
                knockback = specialKnockback;
                recovery = specialRecovery;
                break;

            default:
                return;
        }

        if (!combatState.TryStartAttack(recovery))
            return;

        if (attackType == 0)
        {
            PlayLightAttackAnimationRpc();
        }
        else if (attackType == 1)
        {
            PlayHeavyAttackAnimationRpc();
        }
        else if (attackType == 2)
        {
            if (!specialMeter.ConsumeMeter())
                return;

            PlaySpecialAttackAnimationRpc();
        }

        hitbox.CreateHitbox(damage, knockback);

        Debug.Log(
            "Player " + OwnerClientId +
            " performed attack " + attackType
        );
    }

    [Rpc(SendTo.Everyone)]
    private void PlayLightAttackAnimationRpc()
    {
        if (characterAnimator == null)
            return;

        characterAnimator.SetTrigger("LightAttackTrigger");
    }

    [Rpc(SendTo.Everyone)]
    private void PlayHeavyAttackAnimationRpc()
    {
        if (characterAnimator == null)
            return;

        characterAnimator.SetTrigger("HeavyAttackTrigger");
    }

    [Rpc(SendTo.Everyone)]
    private void PlaySpecialAttackAnimationRpc()
    {
        if (characterAnimator == null)
            return;

        characterAnimator.SetBool("IsSpecialAttacking", true);

        CancelInvoke(nameof(ResetSpecialAttackAnimation));

        Invoke(
            nameof(ResetSpecialAttackAnimation),
            specialAnimationDuration
        );
    }

    private void ResetSpecialAttackAnimation()
    {
        if (characterAnimator != null)
        {
            characterAnimator.SetBool("IsSpecialAttacking", false);
        }
    }

    [Rpc(
        SendTo.Server,
        InvokePermission = RpcInvokePermission.Owner
    )]
    private void RequestBlockRpc(bool shouldBlock)
    {
        if (healthSystem != null && healthSystem.IsDead)
            return;

        if (combatState == null)
            return;

        combatState.SetBlocking(shouldBlock);

        PlayBlockAnimationRpc(shouldBlock);
    }

    [Rpc(SendTo.Everyone)]
    private void PlayBlockAnimationRpc(bool shouldBlock)
    {
        if (characterAnimator == null)
            return;

        characterAnimator.SetBool("IsBlocking", shouldBlock);
    }
}
