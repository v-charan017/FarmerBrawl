
using UnityEngine;
using Unity.Netcode;

public class SpecialMeter : NetworkBehaviour
{
    [Header("Meter Settings")]
    [SerializeField] private float maxMeter = 100f;

    private NetworkVariable<float> currentMeter =
        new NetworkVariable<float>(
            0f,
            NetworkVariableReadPermission.Everyone,
            NetworkVariableWritePermission.Server
        );

    public float CurrentMeter => currentMeter.Value;
    public float MaxMeter => maxMeter;

    public bool IsFull => currentMeter.Value >= maxMeter;

    public override void OnNetworkSpawn()
    {
        if (IsServer)
        {
            currentMeter.Value = 0f;
        }

        currentMeter.OnValueChanged += OnMeterChanged;

        Debug.Log(
            "Player " + OwnerClientId +
            " Special Meter: " + currentMeter.Value
        );
    }

    public override void OnNetworkDespawn()
    {
        currentMeter.OnValueChanged -= OnMeterChanged;
    }

    public void AddMeter(float amount)
    {
        if (!IsServer || !IsSpawned || amount <= 0f)
            return;

        currentMeter.Value = Mathf.Min(
            maxMeter,
            currentMeter.Value + amount
        );
    }

    public bool ConsumeMeter()
    {
        if (!IsServer || !IsSpawned || !IsFull)
            return false;

        currentMeter.Value = 0f;
        return true;
    }

    private void OnMeterChanged(float previous, float current)
    {
        Debug.Log(
            "Player " + OwnerClientId +
            " Special Meter: " +
            previous + " -> " + current
        );
    }
}
