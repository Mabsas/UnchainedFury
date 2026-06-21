using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 50;   // tune for boss
    private int currentHealth;
    //HealthBar 
    public HealthBar healthBar;


    private Animator anim;
    private BossAI ai;

    void Awake()
    {
        anim = GetComponent<Animator>();
        ai = GetComponent<BossAI>();
    }

    void Start()
    {
        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    public void TakeDamage(int dmg)
    {
        if (currentHealth <= 0) return;

        currentHealth -= dmg;
        healthBar.SetHealth(currentHealth);

        // Hurt reaction
        if (ai)
        {
            anim.SetTrigger("Hurt");   // your Animator has "Hurt" trigger
        }
        else if (anim)
        {
            anim.CrossFade("Hurt", 0.03f);
        }

        if (currentHealth <= 0)
        {
            currentHealth = 0;

            // tell Animator to play Death
            if (anim) anim.SetBool("Dead", true);

            // disable AI so it stops updating
            if (ai) ai.enabled = false;

            // (optional) destroy after animation finishes
            Destroy(gameObject, 3f);   // adjust timing to length of Death clip
        }
    }
}
