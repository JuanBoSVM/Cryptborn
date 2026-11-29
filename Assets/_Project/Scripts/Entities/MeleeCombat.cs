using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeCombat : EntityCombat
{
    [SerializeField]
    private bool m_AutoAttack;

    [SerializeField, Min(0.01f)]
    private float m_HitboxWidth = 0.75f;

    private InputAction m_AttackAction;
    private Rigidbody2D m_Rigidbody;
    private EntityCombat m_PlayerTarget;
    private Vector2 m_FacingDirection = Vector2.right;
    private float m_NextAttackTime;
    private bool m_HasNotifiedGameManager;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
        if (!m_AutoAttack)
        {
            m_AttackAction = InputSystem.actions.FindAction("Player/Attack");
            if (m_AttackAction == null)
            {
                Debug.LogError("Player/Attack input action was not found.", this);
                enabled = false;
            }
        }
    }

    protected override void Start()
    {
        base.Start();
        if (!enabled || !m_AutoAttack) { return; }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        m_PlayerTarget = player != null ? player.GetComponent<EntityCombat>() : null;
        if (m_PlayerTarget == null)
        {
            Debug.LogError("Player EntityCombat component was not found.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        if (m_AttackAction != null) { m_AttackAction.performed += OnAttackPerformed; }
    }

    private void Update()
    {
        if (m_AutoAttack)
        {
            UpdateAutomaticAttack();
            return;
        }

        if (m_Rigidbody != null && m_Rigidbody.linearVelocity.sqrMagnitude > 0.0001f)
        {
            m_FacingDirection = m_Rigidbody.linearVelocity.normalized;
        }
    }

    private void UpdateAutomaticAttack()
    {
        if (m_PlayerTarget == null || m_PlayerTarget.IsDefeated()) { return; }

        Vector2 directionToPlayer = (Vector2)m_PlayerTarget.transform.position - (Vector2)transform.position;
        if (directionToPlayer.sqrMagnitude > 0f) { m_FacingDirection = directionToPlayer.normalized; }
        if (directionToPlayer.magnitude <= GetAttackRange()) { TryAttack(); }
    }

    private void OnAttackPerformed(InputAction.CallbackContext context)
    {
        TryAttack();
    }

    public override void TakeDamage(float damage)
    {
        if (damage <= 0f || IsDefeated()) { return; }

        base.TakeDamage(damage);
        if (IsDefeated() && CompareTag("Player") && !m_HasNotifiedGameManager)
        {
            m_HasNotifiedGameManager = true;
            GameManager.ReturnToHub();
        }
    }

    private void TryAttack()
    {
        if (m_EntityData == null || m_EntityData.m_AttackRate <= 0f || Time.time < m_NextAttackTime) { return; }

        float reach = GetAttackRange();
        if (reach <= 0f) { return; }

        m_NextAttackTime = Time.time + 1f / m_EntityData.m_AttackRate;
        Vector2 hitboxSize = new Vector2(reach, Mathf.Max(0.01f, m_HitboxWidth));
        Vector2 hitboxCenter = (Vector2)transform.position + m_FacingDirection * (reach * 0.5f);
        float hitboxAngle = Vector2.SignedAngle(Vector2.right, m_FacingDirection);
        Collider2D[] hitColliders = Physics2D.OverlapBoxAll(hitboxCenter, hitboxSize, hitboxAngle);
        HashSet<EntityCombat> hitTargets = new HashSet<EntityCombat>();

        foreach (Collider2D hitCollider in hitColliders)
        {
            EntityCombat target = hitCollider.GetComponentInParent<EntityCombat>();
            if (target == null || target == this || target.IsDefeated() || !hitTargets.Add(target)) { continue; }
            if (target.gameObject.CompareTag("Player") != m_AutoAttack) { continue; }

            target.TakeDamage(m_EntityData.m_AttackDamage);
        }
    }

    protected override void OnDisable()
    {
        if (m_AttackAction != null) { m_AttackAction.performed -= OnAttackPerformed; }
        base.OnDisable();
    }
}
