using UnityEngine;

public class Enemy_L2 : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 5;
    public int currentHealth;

    [Header("Death")]
    public float destroyDelay = 0.8f; // let death anim play

    Animator anim;
    Collider2D[] colliders;
    bool dead;

    void Awake()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        colliders = GetComponentsInChildren<Collider2D>(includeInactive: true);
    }

    public void TakeDamage(int amount)
    {
        if (dead) return;
        currentHealth -= Mathf.Max(1, amount);

        if (anim) anim.SetTrigger("Hurt");

        if (currentHealth <= 0) Die();
    }

    void Die()
    {
        if (dead) return;
        dead = true;

        if (anim) anim.SetTrigger("Die");

        // Disable collisions & other scripts so the corpse is inert
        foreach (var c in colliders) c.enabled = false;
        foreach (var mb in GetComponentsInChildren<MonoBehaviour>())
        {
            if (mb == this) continue;
            mb.enabled = false;
        }

        Destroy(gameObject, destroyDelay);
    }
}
