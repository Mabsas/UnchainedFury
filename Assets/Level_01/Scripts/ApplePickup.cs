using UnityEngine;

public class ApplePickup : MonoBehaviour
{
    [Header("Healing")]
    public int healAmount = 30;          // heals 30, capped at hero max
    public bool consumeWhenFull = false; // if true, apple disappears even at full HP

    [Header("FX (optional)")]
    public GameObject pickupVFX;
    public AudioClip pickupSFX;

    private bool used = false;

    void OnTriggerEnter2D(Collider2D other)
    {
        if (used) return;

        // Hero might have multiple child colliders; search up the hierarchy
        var hero = other.GetComponentInParent<HeroCombat>();
        if (hero == null) return;

        if (!hero.IsFullHealth)
        {
            hero.Heal(healAmount);
            used = true;

            if (pickupVFX) Instantiate(pickupVFX, transform.position, Quaternion.identity);
            if (pickupSFX) AudioSource.PlayClipAtPoint(pickupSFX, transform.position);

            Destroy(gameObject); // consume the apple
        }
        else if (consumeWhenFull)
        {
            used = true;
            Destroy(gameObject);
        }
        // else: leave the apple in the world; player can come back later
    }
}
