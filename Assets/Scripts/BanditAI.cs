using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(Enemy_L2))]   // ensure health exists
public class BanditAI : MonoBehaviour
{
    [Header("Movement")]
    public float patrolSpeed = 2f;

    [Header("Combat")]
    public float attackRange = 1.2f;     // When bandit attacks
    public float attackCooldown = 1.2f;  // Time between attacks
    public int damage = 20;              // how much damage bandit deals

    [Header("Patrol")]
    public float patrolDistance = 3f;    // How far from start position bandit can move

    Transform player;
    Animator animator;
    SpriteRenderer spriteRenderer;
    Enemy_L2 enemyHealth;

    bool isAttacking = false;
    bool isDead = false;
    float lastAttackTime = -Mathf.Infinity;

    Vector3 initialPosition;
    int patrolDirection = 1; // 1 = right, -1 = left

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyHealth = GetComponent<Enemy_L2>();
        initialPosition = transform.position;
    }

    void Update()
    {
        if (isDead) return;
        if (player == null) { Patrol(); return; }

        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Check if player is inside patrol zone
        bool playerInPatrolZone = Mathf.Abs(player.position.x - initialPosition.x) <= patrolDistance;

        if (playerInPatrolZone && distanceToPlayer <= attackRange)
        {
            if (Time.time - lastAttackTime >= attackCooldown && !isAttacking)
            {
                StartCoroutine(AttackRoutine());
            }
        }
        else
        {
            Patrol();
        }
    }

    void Patrol()
    {
        if (isAttacking) return;

        animator.SetBool("isRunning", true);

        transform.position += new Vector3(patrolDirection, 0, 0) * patrolSpeed * Time.deltaTime;

        spriteRenderer.flipX = (patrolDirection > 0);

        if (Mathf.Abs(transform.position.x - initialPosition.x) >= patrolDistance)
        {
            patrolDirection *= -1;
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        animator.SetBool("isRunning", false);

        if (player != null)
        {
            spriteRenderer.flipX = (player.position.x > transform.position.x);
        }

        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }

    // Called via Animation Event at the moment of the attack
    public void DealDamage()
    {
        if (player == null || isDead) return;

        // keep the same patrol-zone rule
        bool playerInPatrolZone = Mathf.Abs(player.position.x - initialPosition.x) <= patrolDistance;

        float dist = Vector2.Distance(transform.position, player.position);
        if (!playerInPatrolZone || dist > attackRange)
            return; // player escaped; do not apply damage

        var hero = player.GetComponent<Health_L2>();
        if (hero != null)
        {
            hero.TakeDamage(damage); // <-- hero takes damage
        }
    }

    public void Hurt()
    {
        if (isDead) return;
        animator.SetTrigger("Hurt");
    }

    public void Die()
    {
        if (isDead) return;

        isDead = true;
        animator.SetTrigger("Die");
        animator.SetBool("isRunning", false);

        GetComponent<Collider2D>().enabled = false;
        this.enabled = false;
        // Enemy_L2 handles final destroy timing.
    }

    // (Optional) gizmos from your original kept as-is
    private void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying) return;

        Gizmos.color = Color.green;
        Vector3 left = initialPosition + Vector3.left * patrolDistance;
        Vector3 right = initialPosition + Vector3.right * patrolDistance;
        Gizmos.DrawLine(left, right);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
