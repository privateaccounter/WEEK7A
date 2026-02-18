using System;
using UnityEngine;

public class PlayerStatsRuntime : MonoBehaviour
{
    public PlayerStatsData baseStats;

    public float Health { get; private set; }
    public float Mana { get; private set; }
    public float Speed { get; private set; }
    public float AttackPower { get; private set; }

    public static Action OnStatsChanged;

    void Start()
    {
        InitializeStats();
    }

    // roll 4d6
    public void InitializeStats()
    {
        if (baseStats == null)
        {
            Debug.LogError("Base stats not assigned!");
            return;
        }

        Health = baseStats.maxHealth;
        Mana = baseStats.maxMana;
        Speed = baseStats.speed;
        AttackPower = baseStats.attackPower;

        OnStatsChanged?.Invoke();
    }

    // live!
    public void TakeDamage(float amount)
    {
        Health = Mathf.Max(0, Health - amount);
        OnStatsChanged?.Invoke();
    }

    public void Heal(float amount)
    {
        Health = Mathf.Min(baseStats.maxHealth, Health + amount);
        OnStatsChanged?.Invoke();
    }

    // magic!
    public void UseMana(float amount)
    {
        Mana = Mathf.Max(0, Mana - amount);
        OnStatsChanged?.Invoke();
    }

    public void RestoreMana(float amount)
    {
        Mana = Mathf.Min(baseStats.maxMana, Mana + amount);
        OnStatsChanged?.Invoke();
    }

    // i love numbers!!
    public void ModifySpeed(float amount)
    {
        Speed = Mathf.Max(0, Speed + amount);
        OnStatsChanged?.Invoke();
    }

    public void ModifyAttack(float amount)
    {
        AttackPower = Mathf.Max(0, AttackPower + amount);
        OnStatsChanged?.Invoke();
    }
}
