using UnityEngine;

public class Health_L2 : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private int maxHealth = 100;

    [Header("Animator Params")]
    [SerializeField] private string deathTrigger = "Die";
    [SerializeField] private string deadBoolName = "Dead";
    [SerializeField] private string hurtTrigger = "Hurt"; // per-enemy hurt trigger (can be blank)

    [Header("Lifecycle")]
    [SerializeField] private bool destroyOnDeath = false;
    [SerializeField] private float destroyDelay = 0.15f;

    [Header("Death Physics")]
    [Tooltip("Freeze rigidbody so the body stays where it dies (recommended for Player).")]
    [SerializeField] private bool freezeRigidbodyOnDeath = true;
    [Tooltip("Disable collider on death (usually true for enemies, false for Player).")]
    [SerializeField] private bool disableColliderOnDeath = false;
    [Tooltip("Optional: set to a layer name like 'Corpse' that still collides with ground but not gameplay hits.")]
    [SerializeField] private string corpseLayerName = "";


    [SerializeField] private GameOverManager gameOverManager;

    private int currentHealth;
    private Animator animator;
    private bool isDead = false;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public bool IsDead => isDead;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        damage = Mathf.Max(0, damage);
        currentHealth = Mathf.Max(0, currentHealth - damage);

        if (animator != null && damage > 0 && !string.IsNullOrEmpty(hurtTrigger))
            animator.SetTrigger(hurtTrigger);

        if (currentHealth <= 0)
            Die();
    }

    public int Heal(int amount)
    {
        if (isDead || amount <= 0) return 0;
        int old = currentHealth;
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);
        return currentHealth - old;
    }

    public void Kill()
    {
        if (isDead) return;
        currentHealth = 0;
        Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        if (animator != null)
        {
            if (!string.IsNullOrEmpty(hurtTrigger)) animator.ResetTrigger(hurtTrigger);
            if (!string.IsNullOrEmpty(deathTrigger)) animator.SetTrigger(deathTrigger);
            if (!string.IsNullOrEmpty(deadBoolName)) animator.SetBool(deadBoolName, true);
        }

        // Disable all other behaviours (AI, input, etc.), keep this Health active
        foreach (var s in GetComponents<MonoBehaviour>())
            if (s != this) s.enabled = false;

        // Optional: move to a corpse layer
        if (!string.IsNullOrEmpty(corpseLayerName))
        {
            int corpseLayer = LayerMask.NameToLayer(corpseLayerName);
            if (corpseLayer >= 0) gameObject.layer = corpseLayer;
        }

        // Physics handling so the body doesn't fall through
        var rb = GetComponent<Rigidbody2D>();
        if (rb && freezeRigidbodyOnDeath)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            rb.gravityScale = 0f;
            rb.constraints = RigidbodyConstraints2D.FreezeAll; // locks position & rotation
        }

        // Collider handling (keep enabled for Player so it rests on ground)
        var col = GetComponent<Collider2D>();
        if (col && disableColliderOnDeath) col.enabled = false;

        if (destroyOnDeath || animator == null || string.IsNullOrEmpty(deathTrigger))
            Destroy(gameObject, destroyDelay);

        // If this is the Player, show Death Panel
        if (CompareTag("Player"))
        {
            // Replace the obsolete FindObjectOfType with FindFirstObjectByType
            var gameOver = FindFirstObjectByType<GameOverManager>();
            if (gameOver != null)
                gameOver.ShowDeathPanel();
        }
    }

#if UNITY_EDITOR
    [ContextMenu("Kill (Test)")]
    private void EditorKillNow() { Kill(); }
#endif
}
