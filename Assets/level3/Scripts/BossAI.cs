using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
public class BossAI : MonoBehaviour
{
    [Header("Targeting")]
    public Transform player;
    public LayerMask playerLayer;
    public float lineOfSight = 14f;
    public float engageRange = 6f;

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float accel = 6f;

    [Header("Damage (to player)")]
    public int castDamage = 5;
    public int spellDamage = 12;
    public int attackDamage = 20;

    [Header("Timing")]
    public float globalAttackCooldown = 1.3f;
    public Vector2 randomPause = new Vector2(0.05f, 0.25f);
    public float attackMaxDuration = 1.25f;  // failsafe if AE_UnlockAction is missing

    [Header("Hit Volume (shared)")]
    public Transform hitCenter;          // put this child in FRONT for your default facing
    public float hitRadius = 1.2f;

    [Header("Facing")]
    [Tooltip("TRUE if your idle art faces RIGHT with flipX=false. FALSE if it faces LEFT.")]
    public bool spriteFacesRightByDefault = true;

    [Header("Debug")]
    public bool debugLogs = false;

    // -------- New: Defense / On-Hit behavior --------
    [Header("On-Hit Behavior")]
    [Tooltip("How long the boss hesitates on hit if not countering.")]
    public Vector2 hitStun = new Vector2(0.06f, 0.12f);

    [Tooltip("Chance [0..1] to immediately perform an attack when hit.")]
    [Range(0f, 1f)] public float counterChance = 0.45f;

    [Tooltip("If true, getting hit during an attack doesn't interrupt; still may counter between hits.")]
    public bool superArmorDuringAttack = true;

    [Tooltip("Backstep distance when not countering. Signed automatically (away from attacker).")]
    public float retreatDistance = 1.75f;

    [Tooltip("Time for the backstep dash.")]
    public float retreatDuration = 0.18f;

    [Tooltip("Cooldown after reacting to a hit before we can trigger another on-hit reaction.")]
    public float onHitReactionCooldown = 0.35f;

    // -------------------------------------------------

    Animator anim;
    Rigidbody2D rb;
    SpriteRenderer sr;
    Coroutine attackRoutine;

    // facing state
    bool facingRight;              // current world-facing
    bool isActing;                 // locked during attack
    bool inOnHitRoutine;           // currently reacting to a hit (retreat or counter)
    float lastOnHitTime;           // to prevent spam reactions

    Vector3 baseHitLocal;          // original local pos of hitCenter (x will be mirrored)

    // Animator hashes
    readonly int SpeedH = Animator.StringToHash("Speed");
    readonly int CastH = Animator.StringToHash("Cast");
    readonly int SpellH = Animator.StringToHash("Spell");
    readonly int AttackH = Animator.StringToHash("Attack");
    readonly int DeadH = Animator.StringToHash("Dead");
    readonly int HitH = Animator.StringToHash("Hit"); // optional; safe if not present

    void Awake()
    {
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true;

        sr = GetComponentInChildren<SpriteRenderer>();
        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform;
        }
        if (!hitCenter) hitCenter = transform; // fallback
        baseHitLocal = hitCenter.localPosition;

        // initial facing: if we already have a player, face them
        if (player)
            facingRight = player.position.x >= transform.position.x;
        else
            facingRight = spriteFacesRightByDefault;

        ApplyFacing(true);
    }

    void OnDisable()
    {
        if (attackRoutine != null) StopCoroutine(attackRoutine);
        attackRoutine = null;
        inOnHitRoutine = false;
    }

    void Update()
    {
        if (anim.GetBool(DeadH) || !player)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);
        bool seePlayer = dist <= lineOfSight;

        // decide desired facing (but never flip during an attack/retreat)
        if (seePlayer) Face(player.position.x - transform.position.x);

        // If we're reacting to a hit, let that coroutine drive movement
        if (inOnHitRoutine)
        {
            anim.SetFloat(SpeedH, Mathf.Abs(rb.linearVelocity.x));
            return;
        }

        // CHASE until in range — always move toward the player while out of engage range
        if (dist > engageRange)
        {
            if (attackRoutine != null)
            {
                StopCoroutine(attackRoutine);
                attackRoutine = null;
                isActing = false;
            }

            MoveToward(player.position);
            return;
        }

        // in range: stop & attack loop
        rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, Time.deltaTime * accel), rb.linearVelocity.y);
        anim.SetFloat(SpeedH, Mathf.Abs(rb.linearVelocity.x));

        if (attackRoutine == null) attackRoutine = StartCoroutine(AttackRoutine());
    }

    void MoveToward(Vector3 target)
    {
        float dir = Mathf.Sign(target.x - transform.position.x);
        Face(dir); // keep facing synced while NOT attacking

        float desired = dir * moveSpeed;
        rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, desired, Time.deltaTime * accel), rb.linearVelocity.y);
        anim.SetFloat(SpeedH, Mathf.Abs(rb.linearVelocity.x));
    }

    // ---------- Facing helpers (SpriteRenderer.flipX; mirrors hit point) ----------
    void ApplyFacing(bool force = false)
    {
        if (!sr) return;

        // Map world-facing to flipX by art default
        bool flip = spriteFacesRightByDefault ? !facingRight : facingRight;
        if (force || sr.flipX != flip) sr.flipX = flip;

        // Keep hit sphere in FRONT
        if (hitCenter)
        {
            hitCenter.localPosition = new Vector3(
                baseHitLocal.x * (facingRight ? 1f : -1f),
                baseHitLocal.y,
                baseHitLocal.z
            );
        }
    }

    void Face(float dx)
    {
        if (isActing || inOnHitRoutine) return;    // never flip mid-swing or during retreat
        if (Mathf.Abs(dx) < 0.01f) return;

        bool wantRight = dx > 0f;
        if (wantRight != facingRight) { facingRight = wantRight; ApplyFacing(); }
    }

    IEnumerator AttackRoutine()
    {
        while (enabled)
        {
            int pick = Random.Range(0, 3); // 0=Cast, 1=Spell, 2=Attack
            isActing = true;

            anim.ResetTrigger(CastH); anim.ResetTrigger(SpellH); anim.ResetTrigger(AttackH);
            if (pick == 0) { if (debugLogs) Debug.Log("Boss: Cast"); anim.SetTrigger(CastH); }
            else if (pick == 1) { if (debugLogs) Debug.Log("Boss: Spell"); anim.SetTrigger(SpellH); }
            else { if (debugLogs) Debug.Log("Boss: Attack"); anim.SetTrigger(AttackH); }

            // Wait for AE_UnlockAction, with a timeout as a safety net
            float t = 0f;
            while (isActing && t < attackMaxDuration) { t += Time.deltaTime; yield return null; }
            if (isActing)
            {
                if (debugLogs) Debug.LogWarning("Unlock timed out — add AE_UnlockAction at end of each attack clip.");
                isActing = false;
            }

            yield return new WaitForSeconds(globalAttackCooldown + Random.Range(randomPause.x, randomPause.y));

            if (Vector2.Distance(transform.position, player.position) > engageRange) break;
        }
        attackRoutine = null;
    }

    // ---------- Animation Events (call these from clips) ----------
    public void AE_CastHit() { TryDamageToPlayer(castDamage); }
    public void AE_SpellHit() { TryDamageToPlayer(spellDamage); }
    public void AE_AttackHit() { TryDamageToPlayer(attackDamage); }
    public void AE_UnlockAction() { isActing = false; }
    public void AE_OnDeathStart() { rb.linearVelocity = Vector2.zero; enabled = false; }

    void TryDamageToPlayer(int dmg)
    {
        var col = Physics2D.OverlapCircle(hitCenter.position, hitRadius, playerLayer);
        if (!col) return;

        var hero = col.GetComponentInParent<HeroCombat>();
        if (hero) { hero.TakeDamage(dmg); return; }
        col.gameObject.SendMessage("TakeDamage", dmg, SendMessageOptions.DontRequireReceiver);
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.DrawWireSphere(transform.position, engageRange);
        if (hitCenter) Gizmos.DrawWireSphere(hitCenter.position, hitRadius);
        // facing arrow
        var dir = (facingRight ? 1f : -1f);
        Debug.DrawRay(transform.position + Vector3.up * 0.5f, new Vector3(dir, 0, 0) * 1.5f, Color.green);
    }

    // =======================
    //        ON-HIT AI
    // =======================

    /// <summary>
    /// Called by your damage system via SendMessage("TakeDamage", amount).
    /// Add your HP logic here if needed, then trigger reaction behavior.
    /// </summary>
    public void TakeDamage(int amount)
    {
        // Example: plug in health here if you track it
        // hp -= amount; if (hp <= 0) { anim.SetBool(DeadH, true); return; }

        // Prevent reaction spam
        if (Time.time - lastOnHitTime < onHitReactionCooldown) return;
        lastOnHitTime = Time.time;

        // If we're mid-attack and have super armor, we don't cancel the attack.
        // But we can still try a counter immediately after the tiny hit-stun window.
        if (superArmorDuringAttack && isActing)
        {
            if (!inOnHitRoutine) StartCoroutine(OnHitQuickWindow(canCancel: false));
            return;
        }

        // If not attacking (or no super armor), do full on-hit routine (may counter or retreat).
        if (!inOnHitRoutine) StartCoroutine(OnHitQuickWindow(canCancel: true));
    }

    IEnumerator OnHitQuickWindow(bool canCancel)
    {
        inOnHitRoutine = true;

        // Small hit-stun
        float stun = Random.Range(hitStun.x, hitStun.y);
        if (canCancel)
        {
            // briefly halt horizontal movement
            rb.linearVelocity = new Vector2(Mathf.Lerp(rb.linearVelocity.x, 0, 1f), rb.linearVelocity.y);
        }
        // Optional: fire a "Hit" trigger if your Animator has it
        if (anim) { anim.ResetTrigger(HitH); /* anim.SetTrigger(HitH); */ }

        // Wait a breath
        float t = 0f;
        while (t < stun) { t += Time.deltaTime; yield return null; }

        // Decide: counter or retreat
        bool doCounter = Random.value < counterChance;

        if (doCounter)
        {
            // Snap face toward player before counter
            if (player) Face(player.position.x - transform.position.x);

            // If we're already attacking (super armor path), just let the normal flow continue.
            if (!isActing)
            {
                // Pick a quick counter attack
                int pick = Random.Range(0, 3); // reuse 0/1/2
                isActing = true;
                anim.ResetTrigger(CastH); anim.ResetTrigger(SpellH); anim.ResetTrigger(AttackH);
                if (pick == 0) anim.SetTrigger(CastH);
                else if (pick == 1) anim.SetTrigger(SpellH);
                else anim.SetTrigger(AttackH);

                // Give it a short window to start (don’t block long; AttackRoutine handles the rest)
                float guard = 0.15f;
                float tt = 0f;
                while (isActing && tt < guard) { tt += Time.deltaTime; yield return null; }
            }
        }
        else
        {
            // Short backstep dash away from the player
            if (player)
            {
                float dirFromPlayer = Mathf.Sign(transform.position.x - player.position.x); // +1 if player is left => move right
                // Do not flip during retreat; just dash
                Vector2 start = transform.position;
                Vector2 end = start + new Vector2(dirFromPlayer * retreatDistance, 0f);
                float d = Mathf.Max(0.05f, retreatDuration);
                float elapsed = 0f;

                // Use kinematic-ish lerp for a crisp step; clear current x velocity
                float originalYVel = rb.linearVelocity.y;
                while (elapsed < d)
                {
                    elapsed += Time.deltaTime;
                    float a = Mathf.Clamp01(elapsed / d);
                    Vector2 pos = Vector2.Lerp(start, end, a);
                    rb.MovePosition(pos);
                    // keep vertical velocity intact (gravity etc.)
                    rb.linearVelocity = new Vector2(0f, originalYVel);
                    yield return null;
                }
                // small freeze to sell the step
                yield return new WaitForSeconds(0.05f);
            }
        }

        inOnHitRoutine = false;
    }
}
