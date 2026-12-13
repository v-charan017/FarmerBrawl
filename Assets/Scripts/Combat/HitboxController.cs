
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Unity.Netcode;

public class HitboxController : NetworkBehaviour
{
    [Header("Hitbox Settings")]
    [SerializeField] private Vector3 hitboxSize =
        new Vector3(1.5f, 1.5f, 1f);

    [SerializeField] private float forwardOffset = 1f;
    [SerializeField] private float hitDuration = 0.15f;

    [Header("Meter Rewards")]
    [SerializeField] private float lightMeterReward = 10f;
    [SerializeField] private float heavyMeterReward = 20f;

    [Header("Knockback")]
    [SerializeField] private float blockingKnockbackMultiplier = 0.35f;
    [SerializeField] private float verticalKnockbackMultiplier = 0.12f;

    private readonly HashSet<ulong> hitPlayers =
        new HashSet<ulong>();

    public void CreateHitbox(float damage, float knockback)
    {
        if (!IsServer || !IsSpawned)
            return;

        StartCoroutine(ActiveHitbox(damage, knockback));
    }

    private IEnumerator ActiveHitbox(float damage, float knockback)
    {
        hitPlayers.Clear();

        float elapsed = 0f;

        while (elapsed < hitDuration)
        {
            CheckForHits(damage, knockback);

            yield return new WaitForFixedUpdate();

            elapsed += Time.fixedDeltaTime;
        }
    }

    private void CheckForHits(float damage, float knockback)
    {
        float direction = 1f;

        FacingController facing =
            GetComponent<FacingController>();

        if (facing != null && facing.opponent != null)
        {
            direction =
                facing.opponent.position.x > transform.position.x
                ? 1f : -1f;
        }

        Vector3 hitboxCenter =
            transform.position +
            new Vector3(direction * forwardOffset, 0.5f, 0f);

        Collider[] hits = Physics.OverlapBox(
            hitboxCenter,
            hitboxSize / 2f,
            Quaternion.identity
        );

        foreach (Collider hit in hits)
        {
            HealthSystem targetHealth =
                hit.GetComponentInParent<HealthSystem>();

            if (targetHealth == null ||
                targetHealth.OwnerClientId == OwnerClientId)
            {
                continue;
            }

            ulong targetId = targetHealth.OwnerClientId;

            if (hitPlayers.Contains(targetId))
                continue;

            hitPlayers.Add(targetId);

            float previousHealth = targetHealth.CurrentHealth;

            targetHealth.ApplyDamage(damage);

            float actualDamage =
                previousHealth - targetHealth.CurrentHealth;

            if (actualDamage <= 0f)
                continue;

            SpecialMeter attackerMeter =
                GetComponent<SpecialMeter>();

            if (attackerMeter != null)
            {
                if (Mathf.Approximately(damage, 10f))
                    attackerMeter.AddMeter(lightMeterReward);

                else if (Mathf.Approximately(damage, 25f))
                    attackerMeter.AddMeter(heavyMeterReward);
            }

            ApplyKnockback(
                targetHealth,
                knockback,
                direction
            );

            Debug.Log(
                "Attack hit player " + targetId +
                " | Damage: " + actualDamage +
                " | Knockback: " + knockback
            );
        }
    }

    private void ApplyKnockback(
        HealthSystem targetHealth,
        float knockback,
        float direction)
    {
        Rigidbody targetRb =
            targetHealth.GetComponent<Rigidbody>();

        if (targetRb == null)
            return;

        float finalKnockback = knockback;

        CombatStateMachine targetState =
            targetHealth.GetComponent<CombatStateMachine>();

        if (targetState != null && targetState.IsBlocking)
        {
            finalKnockback *= blockingKnockbackMultiplier;
        }

        Vector3 impulse = new Vector3(
            direction * finalKnockback,
            finalKnockback * verticalKnockbackMultiplier,
            0f
        );

        targetRb.AddForce(impulse, ForceMode.Impulse);
    }

    private void OnDrawGizmosSelected()
    {
        FacingController facing =
            GetComponent<FacingController>();

        float direction = 1f;

        if (facing != null && facing.opponent != null)
        {
            direction =
                facing.opponent.position.x > transform.position.x
                ? 1f : -1f;
        }

        Vector3 center =
            transform.position +
            new Vector3(direction * forwardOffset, 0.5f, 0f);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, hitboxSize);
    }
}
