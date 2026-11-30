using System;
using System.Collections;
using UnityEngine;

public class EntityCombat : MonoBehaviour
{
    [SerializeField]
    protected EntityData m_EntityData;

    private float m_CurrentHealth;
    private bool m_HasAwardedReward;
    private bool m_CanAttack = true;
    private Coroutine m_AttackCooldownCoroutine;

    public event Action<float, float> HealthChanged;

    public float CurrentHealth => m_CurrentHealth;

    public float MaxHealth
    {
        get
        {
            if (m_EntityData == null) { return 0f; }

            float maximumHealth = IsPlayer
                ? m_EntityData.m_MaxHealth + GameManager.PlayerHealthBonus
                : m_EntityData.m_MaxHealth * GameManager.EnemyStrengthMultiplier;
            return Mathf.Max(1f, maximumHealth);
        }
    }

    private bool IsPlayer => CompareTag("Player");

    protected virtual void Start()
    {
        if (m_EntityData == null)
        {
            Debug.LogError("EntityData is not assigned in the inspector.", this);
            enabled = false;
            return;
        }

        m_CurrentHealth = MaxHealth;
        HealthChanged?.Invoke(m_CurrentHealth, MaxHealth);
    }

    public virtual void Attack(EntityCombat target)
    {
        if (!enabled || !m_CanAttack || target == null || target == this || target.IsDefeated()) { return; }
        float attackRate = GetAttackRate();
        if (m_EntityData == null || attackRate <= 0f) { return; }

        float attackRange = Mathf.Max(0f, m_EntityData.m_AttackRangeRadius);
        if (Vector2.Distance(transform.position, target.transform.position) > attackRange) { return; }

        target.TakeDamage(GetAttackDamage());
        m_CanAttack = false;
        m_AttackCooldownCoroutine = StartCoroutine(AttackCooldown(1f / attackRate));
    }

    public virtual void TakeDamage(float damage)
    {
        if (IsDefeated() || damage <= 0f) { return; }

        m_CurrentHealth = Mathf.Max(0f, m_CurrentHealth - damage);
        HealthChanged?.Invoke(m_CurrentHealth, MaxHealth);
        if (m_CurrentHealth <= 0f)
        {
            if (!IsPlayer && !m_HasAwardedReward && m_EntityData != null)
            {
                m_HasAwardedReward = true;
                GameManager.AddGems(Mathf.Max(1, Mathf.RoundToInt(m_EntityData.m_Reward)));
            }

            gameObject.SetActive(false);
        }
    }

    public bool IsDefeated()
    {
        return m_CurrentHealth <= 0f;
    }

    protected float GetAttackRange()
    {
        return m_EntityData == null ? 0f : Mathf.Max(0f, m_EntityData.m_AttackRangeRadius);
    }

    protected float GetAttackDamage()
    {
        if (m_EntityData == null) { return 0f; }
        return IsPlayer
            ? m_EntityData.m_AttackDamage + GameManager.PlayerDamageBonus
            : m_EntityData.m_AttackDamage * GameManager.EnemyStrengthMultiplier;
    }

    protected float GetAttackRate()
    {
        if (m_EntityData == null) { return 0f; }
        return IsPlayer
            ? m_EntityData.m_AttackRate + GameManager.PlayerAttackRateBonus
            : m_EntityData.m_AttackRate * GameManager.EnemyStrengthMultiplier;
    }

    private IEnumerator AttackCooldown(float duration)
    {
        yield return new WaitForSeconds(duration);
        m_CanAttack = true;
        m_AttackCooldownCoroutine = null;
    }

    protected virtual void OnDisable()
    {
        if (m_AttackCooldownCoroutine != null)
        {
            StopCoroutine(m_AttackCooldownCoroutine);
            m_AttackCooldownCoroutine = null;
        }

        m_CanAttack = true;
    }
}
