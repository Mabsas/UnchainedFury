using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 5;   // 5 hits to die
    private int currentHealth;

    private Animator anim;
    private EnemyAI ai;

    void Awake()
    {
        anim = GetComponent<Animator>();
        ai = GetComponent<EnemyAI>();
    }

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int dmg)
    {
        if (currentHealth <= 0) return;

        currentHealth -= dmg;

        // Play hurt animation through AI (falls back to Animator if needed)
        if (ai) ai.PlayHurt();
        else if (anim) anim.CrossFade("hit_1", 0.03f);

        if (currentHealth <= 0)
        {
            if (ai) ai.PlayDie();
            else if (anim) anim.CrossFade("death", 0.02f);

            // remove after death animation
            Destroy(gameObject, 1f);
        }
    }
}
