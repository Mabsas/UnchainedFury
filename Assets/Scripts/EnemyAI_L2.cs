using System.Collections;
using System.ComponentModel;
using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(SpriteRenderer))]
public class EnemyAI_L2 : MonoBehaviour
{
    [Header("Movement")]
    public float speed = 2f;
    public float lineOfSight = 8f;     // when enemy starts chasing
    public float attackRange = 1.2f;   // when enemy attacks (must be < lineOfSight)

    [Header("Attack")]
    public float attackCooldown = 1.2f; // seconds between attacks

    [Header("Patrol")]
    public float patrolDistance = 3f;
    public float returnSpeed = 2f;   // speed when going back to start

    private Transform player;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    private bool isAttacking = false;
    private float lastAttackTime = -Mathf.Infinity;

    private Vector2 startPos;
    private int patrolDirection = 1;

    private bool playerWasDetected = false;

    [Header("Damage")]
    public int damage = 20;                    // how much damage this enemy deals
    public Transform attackPoint;              // empty child where the weapon hits
    public float attackRadius = 0.7f;          // hit radius
    public LayerMask playerLayer;              // layer mask for player





    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPos = transform.position;

        if (player == null)
            Debug.LogWarning("EnemyAI: No GameObject with tag 'Player' found. Enemy will just patrol.");
    }

    void Update()
    {
        if (player == null)
        {
            Patrol();
            return;
        }

        float dist = Vector2.Distance(transform.position, player.position);

        if (dist > lineOfSight)
        {
            if (playerWasDetected)
            {
                // go back to start position
                ReturnToStart();
            }
            else
            {
                // patrol normally
                Patrol();
            }
            return;
        }

        // player in sight
        playerWasDetected = true;

        if (dist > attackRange)
        {
            if (!isAttacking)
            {
                MoveTowardsPlayer();
            }
        }
        else // inside attackRange -> attack animation
        {
            if (Time.time - lastAttackTime >= attackCooldown && !isAttacking)
            {
                StartCoroutine(AttackRoutine());
            }
        }

        FacePlayer();
    }


    //idle state walking back & forth
    void Patrol()
    {
        float targetX = startPos.x + patrolDirection * patrolDistance;
        Vector2 target = new Vector2(targetX, transform.position.y);

        transform.position = Vector2.MoveTowards(transform.position, target, speed * Time.deltaTime);
        animator.SetFloat("Speed", speed);

        // reached patrol boundary -> flip direction
        if (Mathf.Abs(transform.position.x - targetX) < 0.05f)
        {
            patrolDirection *= -1;
        }

        spriteRenderer.flipX = (patrolDirection < 0);
    }


    //chase mode
    void MoveTowardsPlayer()
    {
        Vector2 newPos = Vector2.MoveTowards(transform.position, player.position, speed * Time.deltaTime);
        transform.position = newPos;
        animator.SetFloat("Speed", speed);
    }


    //reset position if player runs away
    void ReturnToStart()
    {
        transform.position = Vector2.MoveTowards(transform.position, startPos, returnSpeed * Time.deltaTime);
        animator.SetFloat("Speed", speed);

        if (Vector2.Distance(transform.position, startPos) < 0.05f)
        {
            playerWasDetected = false; // reset back to patrol mode
        }

        spriteRenderer.flipX = (transform.position.x < startPos.x);
    }


    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        lastAttackTime = Time.time;

        // choose animation
        if (Random.value < 0.5f) animator.SetTrigger("Attack1");
        else animator.SetTrigger("Attack2");

        // Wait out the cooldown window
        yield return new WaitForSeconds(attackCooldown);

        isAttacking = false;
    }



    //keeps sprite always facing targetS
    void FacePlayer()
    {
        if (player == null) return;
        spriteRenderer.flipX = (player.position.x < transform.position.x);
    }



    public void DealDamage() // call from Attack1/Attack2 animation at the hit frame
    {
        if (attackPoint == null) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRadius, playerLayer);
        foreach (var h in hits)
        {
            Health_L2 playerHealth = h.GetComponentInParent<Health_L2>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damage);
            }
        }
    }

    // (Optional) help in editor
    private void OnDrawGizmosSelected()
    {
        // existing gizmos...
        Gizmos.color = Color.green;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * patrolDistance);

        // NEW: show the attack radius at the attackPoint
        if (attackPoint != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(attackPoint.position, attackRadius);
        }
    }

}
