
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class CombatHUD : MonoBehaviour
{
    [Header("Health Bars")]
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private Slider enemyHealthSlider;

    [Header("Special Meter Bars")]
    [SerializeField] private Slider playerSpecialMeterSlider;
    [SerializeField] private Slider enemySpecialMeterSlider;

    private HealthSystem localHealth;
    private HealthSystem enemyHealth;

    private SpecialMeter localSpecialMeter;
    private SpecialMeter enemySpecialMeter;

    private float nextSearchTime;

    private void Awake()
    {
        PrepareSlider(playerHealthSlider);
        PrepareSlider(enemyHealthSlider);
        PrepareSlider(playerSpecialMeterSlider);
        PrepareSlider(enemySpecialMeterSlider);
    }

    private void Update()
    {
        NetworkManager networkManager =
            NetworkManager.Singleton;

        if (networkManager == null ||
            !networkManager.IsListening)
            return;

        // Find players when they spawn or references become invalid.
        if (Time.unscaledTime >= nextSearchTime &&
            (!IsValid(localHealth) ||
             !IsValid(enemyHealth) ||
             localSpecialMeter == null ||
             enemySpecialMeter == null))
        {
            nextSearchTime = Time.unscaledTime + 0.25f;
            FindPlayers();
        }

        // Update local player's HUD.
        if (IsValid(localHealth))
        {
            UpdateSlider(
                playerHealthSlider,
                localHealth.CurrentHealth,
                localHealth.MaxHealth
            );
        }

        if (localSpecialMeter != null)
        {
            UpdateSlider(
                playerSpecialMeterSlider,
                localSpecialMeter.CurrentMeter,
                localSpecialMeter.MaxMeter
            );
        }

        // Update opponent's HUD.
        if (IsValid(enemyHealth))
        {
            UpdateSlider(
                enemyHealthSlider,
                enemyHealth.CurrentHealth,
                enemyHealth.MaxHealth
            );
        }

        if (enemySpecialMeter != null)
        {
            UpdateSlider(
                enemySpecialMeterSlider,
                enemySpecialMeter.CurrentMeter,
                enemySpecialMeter.MaxMeter
            );
        }
    }

    private void FindPlayers()
    {
        localHealth = null;
        enemyHealth = null;

        localSpecialMeter = null;
        enemySpecialMeter = null;

        ulong localClientId =
            NetworkManager.Singleton.LocalClientId;

        HealthSystem[] players =
            FindObjectsByType<HealthSystem>(
                FindObjectsSortMode.None
            );

        foreach (HealthSystem player in players)
        {
            if (!IsValid(player))
                continue;

            if (player.OwnerClientId == localClientId)
            {
                localHealth = player;

                localSpecialMeter =
                    player.GetComponent<SpecialMeter>();
            }
            else if (enemyHealth == null)
            {
                enemyHealth = player;

                enemySpecialMeter =
                    player.GetComponent<SpecialMeter>();
            }
        }
    }

    private bool IsValid(HealthSystem health)
    {
        return health != null && health.IsSpawned;
    }

    private void PrepareSlider(Slider slider)
    {
        if (slider == null)
            return;

        slider.minValue = 0f;
        slider.interactable = false;
        slider.wholeNumbers = false;
    }

    private void UpdateSlider(
        Slider slider,
        float currentValue,
        float maximumValue)
    {
        if (slider == null || maximumValue <= 0f)
            return;

        slider.maxValue = maximumValue;

        slider.SetValueWithoutNotify(
            Mathf.Clamp(currentValue, 0f, maximumValue)
        );
    }
}
