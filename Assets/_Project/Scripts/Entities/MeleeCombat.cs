using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeCombat : EntityCombat
{
    [SerializeField]
    private bool m_AutoAttack;

    [SerializeField, Min(0.01f)]
    private float m_HitboxWidth = 0.75f;

    [SerializeField]
    private Sprite m_WeaponSprite;

    [SerializeField, Min(0.01f)]
    private float m_AttackAnimationDuration = 0.2f;

    [SerializeField, Min(0f)]
    private float m_WeaponSwingRadius = 0.45f;

    [SerializeField, Range(0f, 180f)]
    private float m_WeaponSwingAngle = 120f;

    private InputAction m_AttackAction;
    private Rigidbody2D m_Rigidbody;
    private EntityCombat m_PlayerTarget;
    private Vector2 m_FacingDirection = Vector2.right;
    private float m_NextAttackTime;
    private bool m_HasNotifiedGameManager;
    private SpriteRenderer m_WeaponRenderer;
    private Coroutine m_AttackAnimationCoroutine;

    private void Awake()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
        CreateWeaponRenderer();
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
        EntityCombat target = FindClosestEnemy();
        if (target != null)
        {
            Vector2 directionToTarget = (Vector2)target.transform.position - (Vector2)transform.position;
            if (directionToTarget.sqrMagnitude > 0f) { m_FacingDirection = directionToTarget.normalized; }
        }

        TryAttack(target);
    }

    private EntityCombat FindClosestEnemy()
    {
        float attackRange = GetAttackRange();
        if (attackRange <= 0f) { return null; }

        Collider2D[] nearbyColliders = Physics2D.OverlapCircleAll(transform.position, attackRange);
        EntityCombat closestTarget = null;
        float closestDistanceSquared = attackRange * attackRange;

        foreach (Collider2D nearbyCollider in nearbyColliders)
        {
            EntityCombat target = nearbyCollider.GetComponentInParent<EntityCombat>();
            if (target == null || target == this || target.CompareTag("Player") || target.IsDefeated()) { continue; }

            float distanceSquared = ((Vector2)target.transform.position - (Vector2)transform.position).sqrMagnitude;
            if (distanceSquared > closestDistanceSquared) { continue; }

            closestTarget = target;
            closestDistanceSquared = distanceSquared;
        }

        return closestTarget;
    }

    private void CreateWeaponRenderer()
    {
        if (m_WeaponSprite == null)
        {
            Debug.LogError("Weapon sprite is not assigned.", this);
            return;
        }

        GameObject weaponObject = new GameObject("Melee Weapon", typeof(SpriteRenderer));
        weaponObject.transform.SetParent(transform, false);
        m_WeaponRenderer = weaponObject.GetComponent<SpriteRenderer>();
        m_WeaponRenderer.sprite = m_WeaponSprite;
        m_WeaponRenderer.enabled = false;

        SpriteRenderer entityRenderer = GetComponentInChildren<SpriteRenderer>();
        if (entityRenderer != null)
        {
            m_WeaponRenderer.sortingLayerID = entityRenderer.sortingLayerID;
            m_WeaponRenderer.sortingOrder = entityRenderer.sortingOrder + 1;
        }
    }

    private void PlayAttackAnimation()
    {
        if (m_WeaponRenderer == null) { return; }

        if (m_AttackAnimationCoroutine != null) { StopCoroutine(m_AttackAnimationCoroutine); }
        m_AttackAnimationCoroutine = StartCoroutine(AnimateWeaponSwing());
    }

    private System.Collections.IEnumerator AnimateWeaponSwing()
    {
        m_WeaponRenderer.enabled = true;
        float duration = Mathf.Max(0.01f, m_AttackAnimationDuration);
        float facingAngle = Mathf.Atan2(m_FacingDirection.y, m_FacingDirection.x) * Mathf.Rad2Deg;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float swingAngle = facingAngle + Mathf.Lerp(-m_WeaponSwingAngle * 0.5f, m_WeaponSwingAngle * 0.5f, progress);
            float angleRadians = swingAngle * Mathf.Deg2Rad;
            Vector2 swingDirection = new Vector2(Mathf.Cos(angleRadians), Mathf.Sin(angleRadians));
            m_WeaponRenderer.transform.localPosition = swingDirection * m_WeaponSwingRadius;
            m_WeaponRenderer.transform.localRotation = Quaternion.Euler(0f, 0f, swingAngle);
            elapsed += Time.deltaTime;
            yield return null;
        }

        m_WeaponRenderer.enabled = false;
        m_AttackAnimationCoroutine = null;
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

    private void TryAttack(EntityCombat guaranteedTarget = null)
    {
        float attackRate = GetAttackRate();
        if (m_EntityData == null || attackRate <= 0f || Time.time < m_NextAttackTime) { return; }

        float reach = GetAttackRange();
        if (reach <= 0f) { return; }

        m_NextAttackTime = Time.time + 1f / attackRate;
        PlayAttackAnimation();
        Vector2 hitboxSize = new Vector2(reach, Mathf.Max(0.01f, m_HitboxWidth));
        Vector2 hitboxCenter = (Vector2)transform.position + m_FacingDirection * (reach * 0.5f);
        float hitboxAngle = Vector2.SignedAngle(Vector2.right, m_FacingDirection);
        Collider2D[] hitColliders = Physics2D.OverlapBoxAll(hitboxCenter, hitboxSize, hitboxAngle);
        HashSet<EntityCombat> hitTargets = new HashSet<EntityCombat>();

        if (guaranteedTarget != null && !guaranteedTarget.IsDefeated())
        {
            guaranteedTarget.TakeDamage(GetAttackDamage());
            hitTargets.Add(guaranteedTarget);
        }

        foreach (Collider2D hitCollider in hitColliders)
        {
            EntityCombat target = hitCollider.GetComponentInParent<EntityCombat>();
            if (target == null || target == this || target.IsDefeated() || !hitTargets.Add(target)) { continue; }
            if (target.gameObject.CompareTag("Player") != m_AutoAttack) { continue; }

            target.TakeDamage(GetAttackDamage());
        }
    }

    protected override void OnDisable()
    {
        if (m_AttackAction != null) { m_AttackAction.performed -= OnAttackPerformed; }
        if (m_AttackAnimationCoroutine != null)
        {
            StopCoroutine(m_AttackAnimationCoroutine);
            m_AttackAnimationCoroutine = null;
        }
        if (m_WeaponRenderer != null) { m_WeaponRenderer.enabled = false; }
        base.OnDisable();
    }
}
