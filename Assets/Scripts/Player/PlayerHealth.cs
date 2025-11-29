using UnityEngine;
using System;

/// <summary>
/// Manages player health, damage, and death
/// </summary>
public class PlayerHealth : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    [SerializeField] private float currentHealth;
    [SerializeField] private bool canRegenerate = true;
    [SerializeField] private float regenRate = 5f;
    [SerializeField] private float regenDelay = 3f;
    
    [Header("Shield Settings")]
    [SerializeField] private float maxShield = 50f;
    [SerializeField] private float currentShield;
    [SerializeField] private float shieldRegenRate = 10f;
    [SerializeField] private float shieldRegenDelay = 5f;
    
    [Header("Invincibility")]
    [SerializeField] private float invincibilityDuration = 0.5f;
    
    private float lastDamageTime;
    private bool isInvincible;
    private bool isDead;
    
    // Events
    public event Action<float, float> OnHealthChanged; // current, max
    public event Action<float, float> OnShieldChanged; // current, max
    public event Action<float> OnDamageTaken;
    public event Action OnDeath;
    public event Action OnRevive;
    
    void Start()
    {
        currentHealth = maxHealth;
        currentShield = maxShield;
    }
    
    void Update()
    {
        if (isDead) return;
        
        HandleRegeneration();
        HandleShieldRegeneration();
    }
    
    private void HandleRegeneration()
    {
        if (!canRegenerate) return;
        if (currentHealth >= maxHealth) return;
        if (Time.time - lastDamageTime < regenDelay) return;
        
        currentHealth = Mathf.Min(currentHealth + regenRate * Time.deltaTime, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    private void HandleShieldRegeneration()
    {
        if (currentShield >= maxShield) return;
        if (Time.time - lastDamageTime < shieldRegenDelay) return;
        
        currentShield = Mathf.Min(currentShield + shieldRegenRate * Time.deltaTime, maxShield);
        OnShieldChanged?.Invoke(currentShield, maxShield);
    }
    
    public void TakeDamage(float damage)
    {
        if (isDead || isInvincible) return;
        
        lastDamageTime = Time.time;
        float remainingDamage = damage;
        
        // Shield absorbs damage first
        if (currentShield > 0)
        {
            if (currentShield >= remainingDamage)
            {
                currentShield -= remainingDamage;
                remainingDamage = 0;
            }
            else
            {
                remainingDamage -= currentShield;
                currentShield = 0;
            }
            OnShieldChanged?.Invoke(currentShield, maxShield);
        }
        
        // Apply remaining damage to health
        if (remainingDamage > 0)
        {
            currentHealth -= remainingDamage;
            OnHealthChanged?.Invoke(currentHealth, maxHealth);
        }
        
        OnDamageTaken?.Invoke(damage);
        
        if (currentHealth <= 0)
        {
            Die();
        }
        else
        {
            StartCoroutine(InvincibilityCoroutine());
        }
    }
    
    public void TakeDamage(float damage, Vector3 hitPoint, Vector3 hitDirection)
    {
        TakeDamage(damage);
        // Can be extended to apply knockback or directional damage effects
    }
    
    private System.Collections.IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibilityDuration);
        isInvincible = false;
    }
    
    public void Heal(float amount)
    {
        if (isDead) return;
        
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    public void RestoreShield(float amount)
    {
        if (isDead) return;
        
        currentShield = Mathf.Min(currentShield + amount, maxShield);
        OnShieldChanged?.Invoke(currentShield, maxShield);
    }
    
    public void SetMaxHealth(float newMax)
    {
        maxHealth = newMax;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
    
    private void Die()
    {
        isDead = true;
        currentHealth = 0;
        OnDeath?.Invoke();
        Debug.Log("Player died!");
    }
    
    public void Revive(float healthPercent = 1f)
    {
        isDead = false;
        currentHealth = maxHealth * healthPercent;
        currentShield = maxShield;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnShieldChanged?.Invoke(currentShield, maxShield);
        OnRevive?.Invoke();
    }
    
    // Getters
    public float GetCurrentHealth() => currentHealth;
    public float GetMaxHealth() => maxHealth;
    public float GetHealthPercent() => currentHealth / maxHealth;
    public float GetCurrentShield() => currentShield;
    public float GetMaxShield() => maxShield;
    public float GetShieldPercent() => maxShield > 0 ? currentShield / maxShield : 0;
    public bool IsDead() => isDead;
    public bool IsInvincible() => isInvincible;
}
