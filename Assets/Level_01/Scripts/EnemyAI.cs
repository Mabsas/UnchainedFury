using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    [Header("Chase")]
    public float moveSpeed = 2.2f;
    public float stopDistance = 1.2f;
    public bool alwaysChase = true;   // chase from any range
    public float aggroRange = 999f;   // used if alwaysChase = false

    [Header("Attack")]
    public Transform attackPoint;         // child placed in front of weapon (when facing right)
    public float attackRadius = 0.6f;
    public LayerMask playerLayer;         // set to Player layer (or Everything to test)
    public float attackCooldown = 1.0f;
    public int damage = 20;

    // If your attack animation has events (e.g., AttackStart/AttackHit), keep this true.
    // If you do NOT have events, set this to false and the timed fallback will deal damage.
    public bool useAnimationEvents = true;
    public float attackWindup = 0.20f;    // used only when useAnimationEvents = false
    public float attackTotal = 0.60f;    // approx clip length (used for timing)

    [Header("Animator State Names (match your controller)")]
    public string idleState = "idle_2";
    public string runState = "run";
    public string attackState = "skill_1";
    public string hurtState1 = "hit_1";
    public string hurtState2 = "hit_2";
    public string deathState = "death";

    [Header("Facing")]
    [SerializeField] bool facesRightByDefault = true;

    private Transform hero;
    private Rigidbody2D rb;
    private Animator anim;

    private float lastAttackTime = -999f;
    private bool isAttacking = false;
    private bool isDead = false;
    private bool hurtToggle = false;

    private float baseScaleX;
    private bool hasDealtDamageThisAttack = false; // <<< single-hit guard

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        baseScaleX = Mathf.Abs(transform.localScale.x);
    }

    void Start()
    {
        var playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj) hero = playerObj.transform;
    }

    void Update()
    {
        if (isDead || !hero) return;

        FaceHero();

        float dist = Vector2.Distance(transform.position, hero.position);
        bool inAggro = alwaysChase || dist <= aggroRange;

        if (!isAttacking)
        {
            if (inAggro && dist > stopDistance)
            {
                float dir = Mathf.Sign(hero.position.x - transform.position.x);
                rb.linearVelocity = new Vector2(dir * moveSpeed, rb.linearVelocity.y);
                CrossFadeIfNot(runState, 0.05f);
            }
            else
            {
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                CrossFadeIfNot(idleState, 0.05f);

                if (dist <= stopDistance && Time.time - lastAttackTime >= attackCooldown)
                    StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        hasDealtDamageThisAttack = false;   // reset guard at start of each swing
        lastAttackTime = Time.time;

        CrossFadeIfNot(attackState, 0.03f);

        if (useAnimationEvents)
        {
            // Wait roughly for the animation to finish; damage will come from the event(s)
            yield return new WaitForSeconds(attackTotal);
        }
        else
        {
            // Timed fallback: perform one damage after windup, once per swing
            yield return new WaitForSeconds(attackWindup);
            TryDoDamageOnce();
            yield return new WaitForSeconds(Mathf.Max(0f, attackTotal - attackWindup));
        }

        isAttacking = false;
    }

    // === Animation Event receivers ===
    // Your clip may call any of these; they all funnel to the single-hit guard.
    public void AttackStart() { TryDoDamageOnce(); }
    public void AttackHit() { TryDoDamageOnce(); }
    public void Attack() { TryDoDamageOnce(); }
    public void AttackEnd() { /* optional */ }

    // Guarded damage application — will only deal damage ONCE per attack
    void TryDoDamageOnce()
    {
        if (hasDealtDamageThisAttack) return;
        if (!attackPoint) return;

        var hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);
        foreach (var h in hits)
        {
            // If the hero has multiple colliders, this still counts as one hit
            var heroCombat = h.GetComponentInParent<HeroCombat>();
            if (heroCombat != null)
            {
                heroCombat.TakeDamage(damage);
                hasDealtDamageThisAttack = true;  // lock so no double-hit this swing
                break; // stop after first valid hero
            }
        }
    }

    // Called by Enemy.cs
    public void PlayHurt()
    {
        if (isDead || !anim) return;
        CrossFadeIfNot(hurtToggle ? hurtState1 : hurtState2, 0.03f);
        hurtToggle = !hurtToggle;
    }

    public void PlayDie()
    {
        if (isDead || !anim) return;
        isDead = true;
        CrossFadeIfNot(deathState, 0.02f);
    }

    void FaceHero()
    {
        float dir = hero.position.x - transform.position.x; // >0 hero on right
        if (Mathf.Approximately(dir, 0f)) return;

        float sign = (dir > 0f) ? 1f : -1f;
        if (!facesRightByDefault) sign *= -1f;

        var s = transform.localScale;
        s.x = baseScaleX * sign;
        transform.localScale = s;
    }

    void CrossFadeIfNot(string stateName, float t)
    {
        if (!anim) return;
        var s = anim.GetCurrentAnimatorStateInfo(0);
        if (!s.IsName(stateName)) anim.CrossFade(stateName, t);
    }

    void OnDrawGizmosSelected()
    {
        if (attackPoint)
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
    }
}
