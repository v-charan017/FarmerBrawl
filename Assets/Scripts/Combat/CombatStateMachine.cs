
using System.Collections;
using UnityEngine;
using Unity.Netcode;

public class CombatStateMachine : NetworkBehaviour
{
    public enum CombatState
    {
        Idle,
        Attacking,
        Blocking,
        Recovering
    }

    private NetworkVariable<CombatState> currentState =
        new NetworkVariable<CombatState>(
            CombatState.Idle,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    private Coroutine recoveryCoroutine;
    private bool blockRequested;

    public CombatState CurrentState => currentState.Value;

    public bool IsBlocking =>
        currentState.Value == CombatState.Blocking;

    public bool CanAttack =>
        currentState.Value == CombatState.Idle;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
            currentState.Value = CombatState.Idle;

        currentState.OnValueChanged += OnStateChanged;
    }

    public override void OnNetworkDespawn()
    {
        currentState.OnValueChanged -= OnStateChanged;

        if (recoveryCoroutine != null)
        {
            StopCoroutine(recoveryCoroutine);
            recoveryCoroutine = null;
        }
    }

    public bool TryStartAttack(float recoveryTime)
    {
        if (!IsServer || !IsSpawned || !CanAttack)
            return false;

        currentState.Value = CombatState.Attacking;

        if (recoveryCoroutine != null)
            StopCoroutine(recoveryCoroutine);

        recoveryCoroutine = StartCoroutine(
            RecoverAfterAttack(recoveryTime)
        );

        return true;
    }

    public void SetBlocking(bool shouldBlock)
    {
        if (!IsServer || !IsSpawned)
            return;

        blockRequested = shouldBlock;

        // Don't interrupt an attack.
        if (currentState.Value == CombatState.Attacking ||
            currentState.Value == CombatState.Recovering)
        {
            return;
        }

        // Allow blocking to be released correctly.
        currentState.Value = shouldBlock
            ? CombatState.Blocking
            : CombatState.Idle;
    }

    private IEnumerator RecoverAfterAttack(float duration)
    {
        yield return new WaitForSeconds(duration);

        if (IsSpawned)
        {
            currentState.Value = blockRequested
                ? CombatState.Blocking
                : CombatState.Idle;
        }

        recoveryCoroutine = null;
    }

    private void OnStateChanged(
        CombatState previous,
        CombatState current)
    {
        Debug.Log(
            "Player " + OwnerClientId +
            " Combat State: " +
            previous + " -> " + current
        );
    }
}
