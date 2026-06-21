using UnityEngine;

public class HeroCombat : MonoBehaviour
{

    //HealthBar 
    public HealthBar healthBar;

    // >>> NEW: LevelFlowManager listens to this to show Retry/Quit
    public static System.Action OnHeroDied;

    [Header("Health")]
    public int maxHealth = 100;
    public int currentHealth;

    [Header("Attack Settings")]
    public Transform attackPoint;     // assign the AttackPoint child on hero
    public float attackRange = 0.6f;
    public LayerMask enemyLayers;     // set to Enemy layer
    public int damagePerHit = 1;      // enemy has 5 HP -> 5 hits to kill

    private Animator anim;

    void Start()
    {
        anim = GetComponent<Animator>();
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    public bool IsFullHealth => currentHealth >= maxHealth;

    public void Heal(int amount)
    {
        if (currentHealth <= 0) return; // dead heroes don't heal
        if (amount <= 0) return;

        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        healthBar.SetHealth(currentHealth);
        // Optional: feedback (particles/sfx)
    }

    public void TakeDamage(int damage)
    {
        if (currentHealth <= 0) return;

        currentHealth -= damage;
        healthBar.SetHealth(currentHealth);

        if (anim) anim.SetTrigger("Hurt");

        if (currentHealth <= 0)
        {
            currentHealth = 0;
            if (anim) anim.SetTrigger("Death");

            // Disable player control
            var hk = GetComponent<L1_HeroKnight>();
            if (hk) hk.enabled = false;
            enabled = false;

            // >>> NEW: notify LevelFlowManager (Retry/Quit UI)
            OnHeroDied?.Invoke();
        }
    }

    // Called from hero Attack1/2/3 animation events
    public void AttackHit()
    {
        if (!attackPoint) return;

        Collider2D[] hits = Physics2D.OverlapCircleAll(attackPoint.position, attackRange, enemyLayers);
        foreach (var h in hits)
        {
            // Enemy (regular mobs or boss using Enemy script)
            var enemy = h.GetComponentInParent<Enemy>();
            if (enemy != null) { enemy.TakeDamage(damagePerHit); break; }

            // BossHealth (if your boss uses a different class)
            var boss = h.GetComponentInParent<BossHealth>();
            if (boss != null) { boss.TakeDamage(damagePerHit); break; }

            // Fallback: try SendMessage so any script with TakeDamage(int) works
            h.gameObject.SendMessage("TakeDamage", damagePerHit, SendMessageOptions.DontRequireReceiver);
        }
    }


    // Alias for Level 2 attack animations
    public void DealDamage()
    {
        AttackHit();
    }

    void OnDrawGizmosSelected()
    {
        if (!attackPoint) return;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
