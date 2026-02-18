using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerStatsUI : MonoBehaviour
{
    public PlayerStatsRuntime player;

    [Header("UI References")]
    public Slider healthSlider;
    public TMP_Text healthText;
    public TMP_Text manaText;
    public TMP_Text speedText;
    public TMP_Text attackText;

    void OnEnable()
    {
        PlayerStatsRuntime.OnStatsChanged += RefreshUI;
    }

    void OnDisable()
    {
        PlayerStatsRuntime.OnStatsChanged -= RefreshUI;
    }

    void Start()
    {
        RefreshUI();
    }

    void RefreshUI()
    {
        if (player == null || player.baseStats == null) return;

        // Slider health bar because I am too impatient to do a fill bar
        healthSlider.maxValue = player.baseStats.maxHealth;
        healthSlider.value = player.Health;

        // Tgive me your player sheet
        healthText.text = $"Health: {player.Health:F0}/{player.baseStats.maxHealth}";
        manaText.text = $"Mana: {player.Mana:F0}/{player.baseStats.maxMana}";
        speedText.text = $"Speed: {player.Speed:F1}";
        attackText.text = $"Attack: {player.AttackPower:F1}";
    }

    // hyper simple buttons because there was no real clarification but water under the bridge
    public void DamageTest() => player.TakeDamage(10);
    public void HealTest() => player.Heal(10);
    public void UseManaTest() => player.UseMana(5);
    public void SpeedBuffTest() => player.ModifySpeed(1);
    public void AttackBuffTest() => player.ModifyAttack(2);
}
